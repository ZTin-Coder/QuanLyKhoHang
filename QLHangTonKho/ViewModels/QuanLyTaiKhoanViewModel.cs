using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using QLHangTonKho.Models;

namespace QLHangTonKho.ViewModels
{
    public class TaiKhoanItem
    {
        public int MaTK { get; set; }
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string TenNhom { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayDangNhapCuoi { get; set; }
    }

    public class QuanLyTaiKhoanViewModel : BaseViewModel
    {
        private readonly QLHangTonKhoEntities _context = new QLHangTonKhoEntities();

        private ObservableCollection<TaiKhoanItem> _danhSach;
        public ObservableCollection<TaiKhoanItem> DanhSach
        {
            get => _danhSach;
            set => SetProperty(ref _danhSach, value);
        }

        private TaiKhoanItem _selected;
        public TaiKhoanItem Selected
        {
            get => _selected;
            set => SetProperty(ref _selected, value);
        }

        public ICommand LoadCommand { get; }
        public ICommand KhoaCommand { get; }
        public ICommand MoKhoaCommand { get; }
        public ICommand DoiAdminCommand { get; }
        public ICommand DoiNhanVienCommand { get; }

        public QuanLyTaiKhoanViewModel()
        {
            DanhSach = new ObservableCollection<TaiKhoanItem>();
            LoadCommand = new RelayCommand(_ => Load());
            KhoaCommand = new RelayCommand(_ => DoiTrangThai(false), _ => Selected != null && Selected.TrangThai);
            MoKhoaCommand = new RelayCommand(_ => DoiTrangThai(true), _ => Selected != null && !Selected.TrangThai);
            DoiAdminCommand = new RelayCommand(_ => DoiNhom(1), _ => Selected != null);
            DoiNhanVienCommand = new RelayCommand(_ => DoiNhom(2), _ => Selected != null);

            Load();
        }

        private void Load()
        {
            try
            {
                var list = _context.TaiKhoans.Select(tk => new TaiKhoanItem
                {
                    MaTK = tk.MaTK,
                    TenDangNhap = tk.TenDangNhap,
                    HoTen = tk.HoTen,
                    Email = tk.Email,
                    TenNhom = tk.NhomQuyen.TenNhom,
                    TrangThai = tk.TrangThai,
                    NgayTao = tk.NgayTao,
                    NgayDangNhapCuoi = tk.NgayDangNhapCuoi
                }).ToList();
                DanhSach = new ObservableCollection<TaiKhoanItem>(list);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void DoiTrangThai(bool trangThai)
        {
            MessageBoxResult result = MessageBox.Show($"Bạn có chắc muốn {(trangThai ? "mở khóa" : "khóa")} tài khoản '{Selected.TenDangNhap}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (Selected == null) return;
                var tk = _context.TaiKhoans.Find(Selected.MaTK);
                if (tk != null)
                {
                    tk.TrangThai = trangThai;
                    _context.SaveChanges();
                    Load();
                }
            }    
        }

        private void DoiNhom(int maNhom)
        {
            MessageBoxResult result = MessageBox.Show($"Bạn có chắc muốn đổi nhóm cho tài khoản '{Selected.TenDangNhap}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (Selected == null) return;
                var tk = _context.TaiKhoans.Find(Selected.MaTK);
                if (tk != null)
                {
                    tk.MaNhom = maNhom;
                    _context.SaveChanges();
                    Load();
                }
            }
        }
    }
}