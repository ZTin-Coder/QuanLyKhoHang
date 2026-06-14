using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using QLHangTonKho.Models;
using QLHangTonKho.Helpers;

namespace QLHangTonKho.ViewModels
{
    public class ChiTietBaoCaoItem
    {
        public string LoaiPhieu { get; set; }
        public int MaPhieu { get; set; }
        public DateTime NgayThucHien { get; set; }
        public string DoiTac { get; set; }
        public string TenHang { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class BaoCaoViewModel : BaseViewModel
    {
        private readonly QLHangTonKhoEntities _context = new QLHangTonKhoEntities();

        private DateTime? _tuNgay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        public DateTime? TuNgay { get => _tuNgay; set => SetProperty(ref _tuNgay, value); }

        private DateTime? _denNgay = DateTime.Today;
        public DateTime? DenNgay { get => _denNgay; set => SetProperty(ref _denNgay, value); }

        private int _tongHangHoa;
        public int TongHangHoa { get => _tongHangHoa; set => SetProperty(ref _tongHangHoa, value); }

        private decimal _tongNhap;
        public decimal TongNhap { get => _tongNhap; set => SetProperty(ref _tongNhap, value); }

        private decimal _tongXuat;
        public decimal TongXuat { get => _tongXuat; set => SetProperty(ref _tongXuat, value); }

        private int _soHangSapHet;
        public int SoHangSapHet { get => _soHangSapHet; set => SetProperty(ref _soHangSapHet, value); }

        private string _tieuDeBang = "📊 Chọn loại báo cáo để xem kết quả";
        public string TieuDeBang { get => _tieuDeBang; set => SetProperty(ref _tieuDeBang, value); }

        private object _ketQua;
        public object KetQua { get => _ketQua; set => SetProperty(ref _ketQua, value); }

        private ObservableCollection<HangHoa> _danhSachSapHet = new ObservableCollection<HangHoa>();
        public ObservableCollection<HangHoa> DanhSachSapHet { get => _danhSachSapHet; set => SetProperty(ref _danhSachSapHet, value); }

        public ICommand XemBaoCaoCommand { get; }
        public ICommand XemHangSapHetCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand ExportExcelCommand { get; }  // Thêm dòng này

        public BaoCaoViewModel()
        {
            XemBaoCaoCommand = new RelayCommand(_ => XemBaoCao());
            XemHangSapHetCommand = new RelayCommand(_ => XemHangSapHet());
            LoadCommand = new RelayCommand(_ => LoadThongKe());
            ExportExcelCommand = new RelayCommand(_ => ExportExcel(), _ => KetQua != null);  // Thêm dòng này

            LoadThongKe();
        }

        private void LoadThongKe()
        {
            try
            {
                TongHangHoa = _context.HangHoas.Count(h => h.TrangThai == true);
                TongNhap = _context.PhieuNhaps.Sum(x => (decimal?)x.TongTien) ?? 0;
                TongXuat = _context.PhieuXuats.Sum(x => (decimal?)x.TongTien) ?? 0;
                var dsSapHet = _context.HangHoas.Where(x => x.SoLuongTon <= x.MucToiThieu && x.TrangThai == true).ToList();
                SoHangSapHet = dsSapHet.Count;
            }
            catch (Exception ex) { MessageBox.Show($"Lỗi LoadThongKe: {ex.Message}", "Lỗi"); }
        }

        private void XemBaoCao()
        {
            if (TuNgay == null || DenNgay == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ ngày bắt đầu và kết thúc!", "Thông báo");
                return;
            }

            if (TuNgay > DenNgay)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn ngày kết thúc!", "Thông báo");
                return;
            }

            try
            {
                var fromDate = TuNgay.Value.Date;
                var toDate = DenNgay.Value.Date.AddDays(1).AddSeconds(-1);

                var listNhap = (from ct in _context.ChiTietNhaps
                                join p in _context.PhieuNhaps on ct.MaPhieuNhap equals p.MaPhieuNhap
                                join n in _context.NhaCungCaps on p.MaNCC equals n.MaNCC
                                join h in _context.HangHoas on ct.MaHang equals h.MaHang
                                where p.NgayNhap >= fromDate && p.NgayNhap <= toDate
                                select new ChiTietBaoCaoItem
                                {
                                    LoaiPhieu = "Nhập kho",
                                    MaPhieu = p.MaPhieuNhap,
                                    NgayThucHien = p.NgayNhap,
                                    DoiTac = n.TenNCC,
                                    TenHang = h.TenHang,
                                    SoLuong = ct.SoLuong,
                                    DonGia = ct.DonGia,
                                    ThanhTien = ct.ThanhTien ?? 0
                                }).ToList();

                var listXuat = (from ct in _context.ChiTietXuats
                                join p in _context.PhieuXuats on ct.MaPhieuXuat equals p.MaPhieuXuat
                                join h in _context.HangHoas on ct.MaHang equals h.MaHang
                                where p.NgayXuat >= fromDate && p.NgayXuat <= toDate
                                select new ChiTietBaoCaoItem
                                {
                                    LoaiPhieu = "Xuất kho",
                                    MaPhieu = p.MaPhieuXuat,
                                    NgayThucHien = p.NgayXuat,
                                    DoiTac = p.LyDo ?? "Không rõ",
                                    TenHang = h.TenHang,
                                    SoLuong = ct.SoLuong,
                                    DonGia = ct.DonGia,
                                    ThanhTien = ct.ThanhTien ?? 0
                                }).ToList();

                var finalData = listNhap.Concat(listXuat).OrderByDescending(x => x.NgayThucHien).ToList();

                KetQua = finalData;
                TieuDeBang = $"📊 Báo cáo từ {fromDate:dd/MM/yyyy} đến {DenNgay.Value:dd/MM/yyyy} — {finalData.Count} dòng";

                TongNhap = _context.PhieuNhaps.Where(p => p.NgayNhap >= fromDate && p.NgayNhap <= toDate).Sum(p => (decimal?)p.TongTien) ?? 0;
                TongXuat = _context.PhieuXuats.Where(p => p.NgayXuat >= fromDate && p.NgayXuat <= toDate).Sum(p => (decimal?)p.TongTien) ?? 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi XemBaoCao: {ex.Message}", "Lỗi");
            }
        }

        private void XemHangSapHet()
        {
            try
            {
                var listSapHet = _context.HangHoas
                    .Where(x => x.SoLuongTon <= x.MucToiThieu && x.TrangThai == true)
                    .ToList();

                KetQua = listSapHet;
                TieuDeBang = $"⚠️ Hàng hóa sắp hết tồn kho — {listSapHet.Count} mặt hàng";
                SoHangSapHet = listSapHet.Count;
                DanhSachSapHet = new ObservableCollection<HangHoa>(listSapHet);
            }
            catch (Exception ex) { MessageBox.Show($"Lỗi XemHangSapHet: {ex.Message}", "Lỗi"); }
        }

        // Thêm hàm Export Excel
        private void ExportExcel()
        {
            try
            {
                if (KetQua == null)
                {
                    MessageBox.Show("Không có dữ liệu để xuất! Hãy xem báo cáo trước.", "Thông báo",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dataList = KetQua as System.Collections.IEnumerable;
                if (dataList == null)
                {
                    MessageBox.Show("Dữ liệu không hợp lệ!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var dialog = new Microsoft.Win32.SaveFileDialog();
                dialog.Filter = "CSV Files|*.csv|Excel Files|*.xlsx";
                dialog.DefaultExt = ".csv";
                dialog.FileName = $"BaoCao_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (dialog.ShowDialog() == true)
                {
                    // Tạo tiêu đề cho báo cáo
                    string title = $"BÁO CÁO NHẬP XUẤT KHO\n{TieuDeBang}";
                    ExcelHelper.ExportToExcel(dataList, dialog.FileName, "BaoCao", title);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất báo cáo: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}