using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using QLHangTonKho.Models;
using QLHangTonKho.Helpers;

namespace QLHangTonKho.ViewModels
{
    // Wrapper class để hiển thị thêm các trường từ bảng liên quan
    public class HangHoaDisplay
    {
        public int MaHang { get; set; }
        public string TenHang { get; set; }
        public string TenLoai { get; set; }
        public string TenDVT { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public int MucToiThieu { get; set; }
        public string MoTa { get; set; }
        public bool TrangThai { get; set; }

        // Sửa property này
        public string TrangThaiTon
        {
            get
            {
                if (SoLuongTon == 0)
                    return "🔥 Hết hàng";
                else if (SoLuongTon <= MucToiThieu)
                    return "⚠️ Sắp hết";
                else
                    return "✅ Bình thường";
            }
        }
    }

    public class HangHoaViewModel : BaseViewModel
    {
        private readonly QLHangTonKhoEntities _context = new QLHangTonKhoEntities();

        // Kiểm tra quyền sửa/xóa/thêm hàng hóa
        public bool CoQuyenSua => UserSession.Current.Quyen_SuaHangHoa;

        private ObservableCollection<HangHoaDisplay> _danhSach;
        public ObservableCollection<HangHoaDisplay> DanhSach
        {
            get => _danhSach;
            set => SetProperty(ref _danhSach, value);
        }

        private HangHoaDisplay _selected;
        public HangHoaDisplay Selected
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
        public ICommand ExportExcelCommand { get; }

        public HangHoaViewModel()
        {
            DanhSach = new ObservableCollection<HangHoaDisplay>();
            LoadCommand = new RelayCommand(_ => LoadData());
            SearchCommand = new RelayCommand(_ => Search());

            // Chỉ cho phép thêm khi có quyền
            AddCommand = new RelayCommand(_ => Add(), _ => CoQuyenSua);
            // Chỉ cho phép sửa khi có quyền VÀ có chọn
            UpdateCommand = new RelayCommand(_ => Update(), _ => CoQuyenSua && Selected != null);
            // Chỉ cho phép xóa khi có quyền VÀ có chọn
            DeleteCommand = new RelayCommand(_ => Delete(), _ => CoQuyenSua && Selected != null);
            ExportExcelCommand = new RelayCommand(_ => ExportExcel());

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var list = (from h in _context.HangHoas
                            join l in _context.LoaiHangs on h.MaLoai equals l.MaLoai
                            join d in _context.DonViTinhs on h.MaDVT equals d.MaDVT
                            where h.TrangThai == true
                            select new HangHoaDisplay
                            {
                                MaHang = h.MaHang,
                                TenHang = h.TenHang,
                                TenLoai = l.TenLoai,
                                TenDVT = d.TenDVT,
                                GiaNhap = h.GiaNhap,
                                GiaBan = h.GiaBan,
                                SoLuongTon = h.SoLuongTon,
                                MucToiThieu = h.MucToiThieu,
                                MoTa = h.MoTa,
                                TrangThai = h.TrangThai
                            }).ToList();
                DanhSach = new ObservableCollection<HangHoaDisplay>(list);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void Search()
        {
            try
            {
                var query = from h in _context.HangHoas
                            join l in _context.LoaiHangs on h.MaLoai equals l.MaLoai
                            join d in _context.DonViTinhs on h.MaDVT equals d.MaDVT
                            where h.TrangThai == true
                            select new HangHoaDisplay
                            {
                                MaHang = h.MaHang,
                                TenHang = h.TenHang,
                                TenLoai = l.TenLoai,
                                TenDVT = d.TenDVT,
                                GiaNhap = h.GiaNhap,
                                GiaBan = h.GiaBan,
                                SoLuongTon = h.SoLuongTon,
                                MucToiThieu = h.MucToiThieu,
                                MoTa = h.MoTa,
                                TrangThai = h.TrangThai
                            };

                if (!string.IsNullOrWhiteSpace(TuKhoa))
                {
                    query = query.Where(x => x.TenHang.Contains(TuKhoa));
                }

                DanhSach = new ObservableCollection<HangHoaDisplay>(query.ToList());
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void Add()
        {
            // Kiểm tra quyền lần nữa trước khi thực hiện
            if (!CoQuyenSua)
            {
                MessageBox.Show("Bạn không có quyền thêm hàng hóa!", "Cảnh báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new Views.HangHoaDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    // Kiểm tra tên hàng trùng
                    if (KiemTraTenHangTonTai(dialog.KetQua.TenHang))
                    {
                        MessageBox.Show($"Tên hàng '{dialog.KetQua.TenHang}' đã tồn tại!", "Cảnh báo",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Validate giá
                    if (dialog.KetQua.GiaNhap > dialog.KetQua.GiaBan)
                    {
                        MessageBox.Show("Giá nhập không thể lớn hơn giá bán!", "Cảnh báo",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var newHang = dialog.KetQua;
                    newHang.TrangThai = true;
                    newHang.NgayTao = DateTime.Now;
                    newHang.SoLuongTon = 0;

                    _context.HangHoas.Add(newHang);
                    _context.SaveChanges();

                    MessageBox.Show("Thêm thành công!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    string error = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                    MessageBox.Show($"Lỗi thêm dữ liệu:\n{error}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Update()
        {
            // Kiểm tra quyền lần nữa trước khi thực hiện
            if (!CoQuyenSua)
            {
                MessageBox.Show("Bạn không có quyền sửa hàng hóa!", "Cảnh báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Selected == null) return;
            var hangGoc = _context.HangHoas.Find(Selected.MaHang);
            if (hangGoc == null) return;

            var dialog = new Views.HangHoaDialog(hangGoc);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    // Kiểm tra tên hàng trùng (trừ chính nó)
                    if (KiemTraTenHangTonTai(dialog.KetQua.TenHang, Selected.MaHang))
                    {
                        MessageBox.Show($"Tên hàng '{dialog.KetQua.TenHang}' đã tồn tại!", "Cảnh báo",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Validate giá
                    if (dialog.KetQua.GiaNhap > dialog.KetQua.GiaBan)
                    {
                        MessageBox.Show("Giá nhập không thể lớn hơn giá bán!", "Cảnh báo",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var hangInDb = _context.HangHoas.Find(Selected.MaHang);
                    if (hangInDb != null)
                    {
                        hangInDb.TenHang = dialog.KetQua.TenHang;
                        hangInDb.MaLoai = dialog.KetQua.MaLoai;
                        hangInDb.MaDVT = dialog.KetQua.MaDVT;
                        hangInDb.GiaNhap = dialog.KetQua.GiaNhap;
                        hangInDb.GiaBan = dialog.KetQua.GiaBan;
                        hangInDb.MucToiThieu = dialog.KetQua.MucToiThieu;
                        hangInDb.MoTa = dialog.KetQua.MoTa;

                        _context.SaveChanges();
                        MessageBox.Show("Cập nhật thành công!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    string error = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                    MessageBox.Show($"Lỗi cập nhật:\n{error}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Delete()
        {
            // Kiểm tra quyền lần nữa trước khi thực hiện
            if (!CoQuyenSua)
            {
                MessageBox.Show("Bạn không có quyền xóa hàng hóa!", "Cảnh báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Selected == null) return;

            // Kiểm tra xem hàng đã có trong phiếu nhập/xuất chưa
            bool hasPhieuNhap = _context.ChiTietNhaps.Any(ct => ct.MaHang == Selected.MaHang);
            bool hasPhieuXuat = _context.ChiTietXuats.Any(ct => ct.MaHang == Selected.MaHang);

            string message = $"Xóa/Ngừng kinh doanh '{Selected.TenHang}'?";
            if (hasPhieuNhap || hasPhieuXuat)
            {
                message = $"Hàng đã có dữ liệu nhập/xuất. Chỉ có thể ngừng kinh doanh (không xóa).\n\n{message}";
            }

            if (MessageBox.Show(message, "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                var hang = _context.HangHoas.Find(Selected.MaHang);
                if (hang != null)
                {
                    hang.TrangThai = false;
                    _context.SaveChanges();
                    MessageBox.Show("Đã ngừng kinh doanh thành công!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                string error = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Lỗi xóa dữ liệu:\n{error}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportExcel()
        {
            try
            {
                if (DanhSach == null || DanhSach.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new Microsoft.Win32.SaveFileDialog();
                dialog.Filter = "CSV Files|*.csv|Excel Files|*.xlsx";
                dialog.DefaultExt = ".csv";
                dialog.FileName = $"DanhSachHangHoa_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (dialog.ShowDialog() == true)
                {
                    ExcelHelper.ExportToExcel(DanhSach, dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất file: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Kiểm tra tên hàng đã tồn tại
        /// </summary>
        public bool KiemTraTenHangTonTai(string tenHang, int? maHangHienTai = null)
        {
            var query = _context.HangHoas.Where(h => h.TenHang == tenHang && h.TrangThai == true);
            if (maHangHienTai.HasValue)
                query = query.Where(h => h.MaHang != maHangHienTai.Value);
            return query.Any();
        }

        /// <summary>
        /// Lấy danh sách hàng sắp hết
        /// </summary>
        public ObservableCollection<HangHoaDisplay> GetDanhSachHangSapHet()
        {
            var list = (from h in _context.HangHoas
                        join l in _context.LoaiHangs on h.MaLoai equals l.MaLoai
                        join d in _context.DonViTinhs on h.MaDVT equals d.MaDVT
                        where h.TrangThai == true && h.SoLuongTon <= h.MucToiThieu
                        select new HangHoaDisplay
                        {
                            MaHang = h.MaHang,
                            TenHang = h.TenHang,
                            TenLoai = l.TenLoai,
                            TenDVT = d.TenDVT,
                            SoLuongTon = h.SoLuongTon,
                            MucToiThieu = h.MucToiThieu
                        }).ToList();
            return new ObservableCollection<HangHoaDisplay>(list);
        }

    }
}