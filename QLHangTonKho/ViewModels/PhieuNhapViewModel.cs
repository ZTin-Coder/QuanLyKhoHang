using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using QLHangTonKho.Models;

namespace QLHangTonKho.ViewModels
{
    public class ChiTietNhapDisplay
    {
        public int MaCTNhap { get; set; }
        public int MaPhieuNhap { get; set; }
        public int MaHang { get; set; }
        public string TenHang { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal? ThanhTien { get; set; }
    }

    // Class wrapper cho Phiếu nhập
    public class PhieuNhapDisplay
    {
        public int MaPhieuNhap { get; set; }
        public string TenNCC { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; }
    }

    public class PhieuNhapViewModel : BaseViewModel
    {
        private readonly QLHangTonKhoEntities _context = new QLHangTonKhoEntities();

        private ObservableCollection<PhieuNhapDisplay> _danhSachPhieu;
        public ObservableCollection<PhieuNhapDisplay> DanhSachPhieu
        {
            get => _danhSachPhieu;
            set => SetProperty(ref _danhSachPhieu, value);
        }

        private PhieuNhapDisplay _selectedPhieu;
        public PhieuNhapDisplay SelectedPhieu
        {
            get => _selectedPhieu;
            set
            {
                SetProperty(ref _selectedPhieu, value);
                LoadChiTiet(value?.MaPhieuNhap);
            }
        }

        private ObservableCollection<ChiTietNhapDisplay> _chiTietPhieu;
        public ObservableCollection<ChiTietNhapDisplay> ChiTietPhieu
        {
            get => _chiTietPhieu;
            set => SetProperty(ref _chiTietPhieu, value);
        }

        private decimal _tongTienPhieu;
        public decimal TongTienPhieu
        {
            get => _tongTienPhieu;
            set => SetProperty(ref _tongTienPhieu, value);
        }

        public ICommand LoadCommand { get; }
        public ICommand TaoPhieuCommand { get; }

        public PhieuNhapViewModel()
        {
            DanhSachPhieu = new ObservableCollection<PhieuNhapDisplay>();
            ChiTietPhieu = new ObservableCollection<ChiTietNhapDisplay>();

            LoadCommand = new RelayCommand(_ => LoadDanhSach());
            TaoPhieuCommand = new RelayCommand(_ => TaoPhieu());

            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                var list = (from p in _context.PhieuNhaps
                            join n in _context.NhaCungCaps on p.MaNCC equals n.MaNCC
                            orderby p.NgayNhap descending
                            select new PhieuNhapDisplay
                            {
                                MaPhieuNhap = p.MaPhieuNhap,
                                TenNCC = n.TenNCC,
                                NgayNhap = p.NgayNhap,
                                TongTien = p.TongTien,
                                GhiChu = p.GhiChu
                            }).ToList();

                DanhSachPhieu = new ObservableCollection<PhieuNhapDisplay>(list);
                ChiTietPhieu.Clear();
                TongTienPhieu = 0;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void LoadChiTiet(int? maPhieu)
        {
            ChiTietPhieu.Clear();
            TongTienPhieu = 0;
            if (maPhieu == null) return;

            try
            {
                var listChiTiet = (from ct in _context.ChiTietNhaps
                                   join h in _context.HangHoas on ct.MaHang equals h.MaHang
                                   where ct.MaPhieuNhap == maPhieu.Value
                                   select new ChiTietNhapDisplay
                                   {
                                       MaCTNhap = ct.MaCTNhap,
                                       MaPhieuNhap = ct.MaPhieuNhap,
                                       MaHang = ct.MaHang,
                                       TenHang = h.TenHang,
                                       SoLuong = ct.SoLuong,
                                       DonGia = ct.DonGia,
                                       ThanhTien = ct.ThanhTien
                                   }).ToList();

                ChiTietPhieu = new ObservableCollection<ChiTietNhapDisplay>(listChiTiet);
                var phieu = DanhSachPhieu?.FirstOrDefault(p => p.MaPhieuNhap == maPhieu.Value);
                TongTienPhieu = phieu?.TongTien ?? 0;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void TaoPhieu()
        {
            var dialog = new Views.PhieuNhapDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    // Lấy danh sách chi tiết từ dialog
                    var chiTietGoc = dialog.DanhSachChiTiet.Select(ct => new ChiTietNhap
                    {
                        MaHang = ct.MaHang,
                        SoLuong = ct.SoLuong,
                        DonGia = ct.DonGia,
                        ThanhTien = ct.ThanhTien
                    }).ToList();

                    var phieuMoi = new PhieuNhap
                    {
                        MaNCC = dialog.MaNCC,
                        NgayNhap = DateTime.Now,
                        GhiChu = dialog.GhiChu,
                        TongTien = chiTietGoc.Sum(x => x.ThanhTien) ?? 0
                    };
                    _context.PhieuNhaps.Add(phieuMoi);

                    foreach (var item in chiTietGoc)
                    {
                        // Thêm chi tiết phiếu nhập
                        _context.ChiTietNhaps.Add(new ChiTietNhap
                        {
                            PhieuNhap = phieuMoi,
                            MaHang = item.MaHang,
                            SoLuong = item.SoLuong,
                            DonGia = item.DonGia,
                            ThanhTien = item.SoLuong * item.DonGia
                        });

                        // ⚠️ QUAN TRỌNG: Cập nhật tồn kho
                        var hangHoa = _context.HangHoas.Find(item.MaHang);
                        if (hangHoa != null)
                        {
                            hangHoa.SoLuongTon += item.SoLuong;  // Tăng tồn kho
                        }
                    }

                    _context.SaveChanges();
                    MessageBox.Show("Tạo phiếu nhập thành công!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadDanhSach();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}