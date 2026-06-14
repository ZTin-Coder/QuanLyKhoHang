using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using QLHangTonKho.Models;

namespace QLHangTonKho.ViewModels
{
    public class NhaCungCapViewModel : BaseViewModel
    {
        private readonly QLHangTonKhoEntities _context = new QLHangTonKhoEntities();

        // Kiểm tra quyền sửa/xóa/thêm nhà cung cấp
        public bool CoQuyenSua => UserSession.Current.Quyen_SuaNCC;

        private ObservableCollection<NhaCungCap> _danhSach;
        public ObservableCollection<NhaCungCap> DanhSach
        {
            get => _danhSach;
            set => SetProperty(ref _danhSach, value);
        }

        private NhaCungCap _selected;
        public NhaCungCap Selected
        {
            get => _selected;
            set => SetProperty(ref _selected, value);
        }

        private string _tuKhoa = "";
        public string TuKhoa
        {
            get => _tuKhoa;
            set => SetProperty(ref _tuKhoa, value);
        }

        public ICommand LoadCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }

        public NhaCungCapViewModel()
        {
            DanhSach = new ObservableCollection<NhaCungCap>();
            LoadCommand = new RelayCommand(_ => LoadData());
            SearchCommand = new RelayCommand(_ => Search());

            // Chỉ cho phép thêm khi có quyền
            AddCommand = new RelayCommand(_ => Add(), _ => CoQuyenSua);
            // Chỉ cho phép sửa khi có quyền VÀ có chọn
            UpdateCommand = new RelayCommand(_ => Update(), _ => CoQuyenSua && Selected != null);
            // Chỉ cho phép xóa khi có quyền VÀ có chọn
            DeleteCommand = new RelayCommand(_ => Delete(), _ => CoQuyenSua && Selected != null);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var list = _context.NhaCungCaps.OrderBy(x => x.MaNCC).ToList();
                DanhSach = new ObservableCollection<NhaCungCap>(list);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void Search()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TuKhoa)) { LoadData(); return; }
                var list = _context.NhaCungCaps
                    .Where(x => x.TenNCC.Contains(TuKhoa) || x.DienThoai.Contains(TuKhoa) || x.Email.Contains(TuKhoa))
                    .ToList();
                DanhSach = new ObservableCollection<NhaCungCap>(list);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void Add()
        {
            // Kiểm tra quyền lần nữa trước khi thực hiện
            if (!CoQuyenSua)
            {
                MessageBox.Show("Bạn không có quyền thêm nhà cung cấp!", "Cảnh báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new Views.NhaCungCapDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var n = dialog.KetQua;
                    n.TrangThai = true;
                    _context.NhaCungCaps.Add(n);
                    _context.SaveChanges();
                    MessageBox.Show("Thêm thành công!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

        private void Update()
        {
            // Kiểm tra quyền lần nữa trước khi thực hiện
            if (!CoQuyenSua)
            {
                MessageBox.Show("Bạn không có quyền sửa nhà cung cấp!", "Cảnh báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Selected == null) return;
            var dialog = new Views.NhaCungCapDialog(Selected);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var n = dialog.KetQua;
                    var local = _context.NhaCungCaps.Local.FirstOrDefault(x => x.MaNCC == n.MaNCC);
                    if (local != null) _context.Entry(local).State = System.Data.Entity.EntityState.Detached;

                    _context.Entry(n).State = System.Data.Entity.EntityState.Modified;
                    _context.SaveChanges();
                    MessageBox.Show("Cập nhật thành công!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

        private void Delete()
        {
            // Kiểm tra quyền lần nữa trước khi thực hiện
            if (!CoQuyenSua)
            {
                MessageBox.Show("Bạn không có quyền xóa nhà cung cấp!", "Cảnh báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Selected == null) return;
            var cf = MessageBox.Show($"Xóa/Ngừng hợp tác '{Selected.TenNCC}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (cf != MessageBoxResult.Yes) return;

            try
            {
                int count = _context.PhieuNhaps.Count(x => x.MaNCC == Selected.MaNCC);
                if (count > 0)
                {
                    MessageBox.Show($"Nhà cung cấp đã có {count} phiếu nhập. Chỉ ngừng hợp tác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                var ncc = _context.NhaCungCaps.Find(Selected.MaNCC);
                if (ncc != null)
                {
                    ncc.TrangThai = false;
                    _context.SaveChanges();
                    MessageBox.Show("Đã ngừng hợp tác!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        public bool KiemTraEmailTonTai(string email, int? maNCCHienTai = null)
        {
            var query = _context.NhaCungCaps.Where(n => n.Email == email && n.TrangThai == true);
            if (maNCCHienTai.HasValue)
                query = query.Where(n => n.MaNCC != maNCCHienTai.Value);
            return query.Any();
        }
    }
}