using QLHangTonKho.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace QLHangTonKho.ViewModels
{
    // Class wrapper cho Chi tiết xuất - có thêm TenHang
    public class ChiTietXuatDisplay
    {
        public int MaCTXuat { get; set; }
        public int MaPhieuXuat { get; set; }
        public int MaHang { get; set; }
        public string TenHang { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal? ThanhTien { get; set; }
    }

    public class PhieuXuatViewModel : BaseViewModel
    {
        private readonly QLHangTonKhoEntities _context = new QLHangTonKhoEntities();

        private ObservableCollection<PhieuXuat> _danhSachPhieu;
        public ObservableCollection<PhieuXuat> DanhSachPhieu
        {
            get => _danhSachPhieu;
            set => SetProperty(ref _danhSachPhieu, value);
        }

        private PhieuXuat _selectedPhieu;
        public PhieuXuat SelectedPhieu
        {
            get => _selectedPhieu;
            set
            {
                SetProperty(ref _selectedPhieu, value);
                LoadChiTiet(value?.MaPhieuXuat);
            }
        }

        private ObservableCollection<ChiTietXuatDisplay> _chiTietPhieu;
        public ObservableCollection<ChiTietXuatDisplay> ChiTietPhieu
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

        public PhieuXuatViewModel()
        {
            DanhSachPhieu = new ObservableCollection<PhieuXuat>();
            ChiTietPhieu = new ObservableCollection<ChiTietXuatDisplay>();

            LoadCommand = new RelayCommand(_ => LoadDanhSach());
            TaoPhieuCommand = new RelayCommand(_ => TaoPhieu());

            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                var list = _context.PhieuXuats.OrderByDescending(p => p.NgayXuat).ToList();
                DanhSachPhieu = new ObservableCollection<PhieuXuat>(list);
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
                var listChiTiet = (from ct in _context.ChiTietXuats
                                   join h in _context.HangHoas on ct.MaHang equals h.MaHang
                                   where ct.MaPhieuXuat == maPhieu.Value
                                   select new ChiTietXuatDisplay  // Dùng class wrapper
                                   {
                                       MaCTXuat = ct.MaCTXuat,
                                       MaPhieuXuat = ct.MaPhieuXuat,
                                       MaHang = ct.MaHang,
                                       TenHang = h.TenHang,
                                       SoLuong = ct.SoLuong,
                                       DonGia = ct.DonGia,
                                       ThanhTien = ct.ThanhTien
                                   }).ToList();

                ChiTietPhieu = new ObservableCollection<ChiTietXuatDisplay>(listChiTiet);
                TongTienPhieu = SelectedPhieu?.TongTien ?? 0;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void TaoPhieu()
        {
            var dialog = new Views.PhieuXuatDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    // Chuyển đổi từ ChiTietXuatDisplay sang ChiTietXuat
                    var chiTietGoc = dialog.DanhSachChiTiet.Select(ct => new ChiTietXuat
                    {
                        MaHang = ct.MaHang,
                        SoLuong = ct.SoLuong,
                        DonGia = ct.DonGia,
                        ThanhTien = ct.ThanhTien
                    }).ToList();

                    // ✅ KIỂM TRA TỒN KHO TRƯỚC KHI LƯU
                    var errors = new List<string>();
                    foreach (var item in chiTietGoc)
                    {
                        var hang = _context.HangHoas.FirstOrDefault(h => h.MaHang == item.MaHang);
                        if (hang == null)
                        {
                            errors.Add($"Mặt hàng mã {item.MaHang} không tồn tại");
                        }
                        else if (hang.SoLuongTon < item.SoLuong)
                        {
                            errors.Add($"{hang.TenHang}: Tồn kho {hang.SoLuongTon}, yêu cầu xuất {item.SoLuong}");
                        }
                        else if (hang.TrangThai == false)
                        {
                            errors.Add($"{hang.TenHang}: Đã ngừng kinh doanh");
                        }
                    }

                    // Nếu có lỗi, hiển thị và không cho tạo phiếu
                    if (errors.Any())
                    {
                        MessageBox.Show($"Không thể tạo phiếu xuất:\n{string.Join("\n", errors)}",
                            "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Tạo phiếu xuất mới
                    var phieuMoi = new PhieuXuat
                    {
                        NgayXuat = DateTime.Now,
                        LyDo = dialog.LyDo,
                        GhiChu = dialog.GhiChu,
                        TongTien = chiTietGoc.Sum(x => x.ThanhTien) ?? 0
                    };
                    _context.PhieuXuats.Add(phieuMoi);

                    // Thêm chi tiết và cập nhật tồn kho
                    foreach (var item in chiTietGoc)
                    {
                        _context.ChiTietXuats.Add(new ChiTietXuat
                        {
                            PhieuXuat = phieuMoi,
                            MaHang = item.MaHang,
                            SoLuong = item.SoLuong,
                            DonGia = item.DonGia,
                            ThanhTien = item.SoLuong * item.DonGia
                        });

                        // ✅ TRỪ TỒN KHO
                        var hangHoa = _context.HangHoas.Find(item.MaHang);
                        if (hangHoa != null)
                        {
                            hangHoa.SoLuongTon -= item.SoLuong;
                        }
                    }

                    _context.SaveChanges();
                    MessageBox.Show("Tạo phiếu xuất thành công!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadDanhSach();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi tạo phiếu xuất: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Thêm class ChiTietXuatDisplay trong cùng file (đầu file, sau using)
        public class ChiTietXuatDisplay : ChiTietXuat
        {
            public string TenHang { get; set; }
        }

        private List<string> KiemTraTonKhoTruocXuat(List<ChiTietXuat> danhSachXuat)
        {
            var errors = new List<string>();
            foreach (var item in danhSachXuat)
            {
                var hang = _context.HangHoas.FirstOrDefault(h => h.MaHang == item.MaHang);
                if (hang == null)
                    errors.Add($"Mặt hàng mã {item.MaHang} không tồn tại");
                else if (hang.SoLuongTon < item.SoLuong)
                    errors.Add($"{hang.TenHang}: Tồn kho {hang.SoLuongTon}, yêu cầu xuất {item.SoLuong}");
                else if (hang.TrangThai == false)
                    errors.Add($"{hang.TenHang}: Đã ngừng kinh doanh");
            }
            return errors;
        }

        private bool CapNhatTonKhoXuat(int maHang, int soLuong)
        {
            var hang = _context.HangHoas.Find(maHang);
            if (hang == null) return false;
            if (hang.SoLuongTon < soLuong) return false;
            if (hang.TrangThai == false) return false;

            hang.SoLuongTon -= soLuong;
            return true;
        }
    }
}