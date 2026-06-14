using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using QLHangTonKho.Models;

namespace QLHangTonKho.ViewModels
{
    public class HangHoaTonKhoDisplay
    {
        public int MaHang { get; set; }
        public string TenHang { get; set; }
        public string TenLoai { get; set; }
        public string TenDVT { get; set; }
        public int SoLuongTon { get; set; }
        public int MucToiThieu { get; set; }
    }

    public class TongQuanViewModel : BaseViewModel
    {
        private readonly QLHangTonKhoEntities _context = new QLHangTonKhoEntities();

        private int _tongHangHoa;
        public int TongHangHoa
        {
            get => _tongHangHoa;
            set => SetProperty(ref _tongHangHoa, value);
        }

        private decimal _tongNhap;
        public decimal TongNhap
        {
            get => _tongNhap;
            set => SetProperty(ref _tongNhap, value);
        }

        private decimal _tongXuat;
        public decimal TongXuat
        {
            get => _tongXuat;
            set => SetProperty(ref _tongXuat, value);
        }

        private int _soHangSapHet;
        public int SoHangSapHet
        {
            get => _soHangSapHet;
            set => SetProperty(ref _soHangSapHet, value);
        }

        private int _tongTonKho;
        public int TongTonKho
        {
            get => _tongTonKho;
            set => SetProperty(ref _tongTonKho, value);
        }

        private int _hangDangKinhDoanh;
        public int HangDangKinhDoanh
        {
            get => _hangDangKinhDoanh;
            set => SetProperty(ref _hangDangKinhDoanh, value);
        }

        private int _soPhieuNhapThang;
        public int SoPhieuNhapThang
        {
            get => _soPhieuNhapThang;
            set => SetProperty(ref _soPhieuNhapThang, value);
        }

        private int _soPhieuXuatThang;
        public int SoPhieuXuatThang
        {
            get => _soPhieuXuatThang;
            set => SetProperty(ref _soPhieuXuatThang, value);
        }

        private int _tongSoLuongNhapXuat;
        public int TongSoLuongNhapXuat
        {
            get => _tongSoLuongNhapXuat;
            set => SetProperty(ref _tongSoLuongNhapXuat, value);
        }

        private ObservableCollection<HangHoaTonKhoDisplay> _danhSachSapHet;
        public ObservableCollection<HangHoaTonKhoDisplay> DanhSachSapHet
        {
            get => _danhSachSapHet;
            set => SetProperty(ref _danhSachSapHet, value);
        }

        private ObservableCollection<dynamic> _topBanChay;
        public ObservableCollection<dynamic> TopBanChay
        {
            get => _topBanChay;
            set => SetProperty(ref _topBanChay, value);
        }

        public ICommand LoadCommand { get; }
        public ICommand RefreshCommand { get; }

        public TongQuanViewModel()
        {
            DanhSachSapHet = new ObservableCollection<HangHoaTonKhoDisplay>();
            TopBanChay = new ObservableCollection<dynamic>();

            LoadCommand = new RelayCommand(_ => LoadData());
            RefreshCommand = new RelayCommand(_ => LoadData());

            LoadData();
        }

        public void LoadData()
        {
            try
            {
                var now = DateTime.Now;
                var startOfMonth = new DateTime(now.Year, now.Month, 1);

                TongHangHoa = _context.HangHoas.Count(h => h.TrangThai == true);
                HangDangKinhDoanh = TongHangHoa;

                TongNhap = _context.PhieuNhaps.Sum(p => (decimal?)p.TongTien) ?? 0;
                TongXuat = _context.PhieuXuats.Sum(p => (decimal?)p.TongTien) ?? 0;

                TongTonKho = _context.HangHoas.Where(h => h.TrangThai == true).Sum(h => (int?)h.SoLuongTon) ?? 0;

                SoPhieuNhapThang = _context.PhieuNhaps.Count(p => p.NgayNhap >= startOfMonth);
                SoPhieuXuatThang = _context.PhieuXuats.Count(p => p.NgayXuat >= startOfMonth);

                int slNhap = _context.ChiTietNhaps
                    .Where(ct => ct.PhieuNhap.NgayNhap >= startOfMonth)
                    .Sum(ct => (int?)ct.SoLuong) ?? 0;
                int slXuat = _context.ChiTietXuats
                    .Where(ct => ct.PhieuXuat.NgayXuat >= startOfMonth)
                    .Sum(ct => (int?)ct.SoLuong) ?? 0;
                TongSoLuongNhapXuat = slNhap + slXuat;

                var sapHet = (from h in _context.HangHoas
                              join l in _context.LoaiHangs on h.MaLoai equals l.MaLoai
                              join d in _context.DonViTinhs on h.MaDVT equals d.MaDVT
                              where h.TrangThai == true && h.SoLuongTon <= h.MucToiThieu
                              select new HangHoaTonKhoDisplay
                              {
                                  MaHang = h.MaHang,
                                  TenHang = h.TenHang,
                                  TenLoai = l.TenLoai,
                                  TenDVT = d.TenDVT,
                                  SoLuongTon = h.SoLuongTon,
                                  MucToiThieu = h.MucToiThieu
                              }).ToList();
                DanhSachSapHet = new ObservableCollection<HangHoaTonKhoDisplay>(sapHet);
                SoHangSapHet = sapHet.Count;

                var top = _context.ChiTietXuats
                    .Where(ct => ct.PhieuXuat.NgayXuat >= startOfMonth)
                    .GroupBy(ct => new { ct.MaHang, ct.HangHoa.TenHang })
                    .Select(g => new { TenHang = g.Key.TenHang, SoLuong = g.Sum(x => x.SoLuong) })
                    .OrderByDescending(x => x.SoLuong)
                    .Take(5)
                    .ToList();

                TopBanChay.Clear();
                foreach (var item in top)
                {
                    TopBanChay.Add(new { item.TenHang, item.SoLuong });
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}