using QLHangTonKho.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace QLHangTonKho.Views
{
    public class ChiTietXuatDisplay : ChiTietXuat
    {
        public string TenHang { get; set; }
        public int TonKho { get; set; }
    }

    public partial class PhieuXuatDialog : Window
    {
        // ── Output cho ViewModel ──────────────────────────────────────
        public string LyDo { get; private set; }
        public string GhiChu { get; private set; }

        // Dùng ChiTietXuatDisplay thay vì ChiTietXuat
        public ObservableCollection<ChiTietXuatDisplay> DanhSachChiTiet { get; }
            = new ObservableCollection<ChiTietXuatDisplay>();

        private List<HangHoa> _danhSachHang;

        public PhieuXuatDialog()
        {
            InitializeComponent();
            dgChiTiet.ItemsSource = DanhSachChiTiet;
            NapComboBox();
        }

        private void NapComboBox()
        {
            try
            {
                using (var db = new QLHangTonKhoEntities())
                {
                    // Chỉ hiện những mặt hàng đang còn tồn kho (>0) và đang kinh doanh
                    _danhSachHang = db.HangHoas.Where(h => h.SoLuongTon > 0 && h.TrangThai == true).ToList();
                    cboHang.ItemsSource = _danhSachHang;
                    cboHang.DisplayMemberPath = "TenHang";
                    cboHang.SelectedValuePath = "MaHang";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh mục:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnThemDong_Click(object sender, RoutedEventArgs e)
        {
            if (cboHang.SelectedItem == null)
            { MessageBox.Show("Vui lòng chọn hàng hóa!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            { MessageBox.Show("Số lượng phải lớn hơn 0!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!decimal.TryParse(txtDonGia.Text, out decimal dg) || dg < 0)
            { MessageBox.Show("Đơn giá không hợp lệ!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            var hang = (HangHoa)cboHang.SelectedItem;

            // ✅ KIỂM TRA TỒN KHO NGAY KHI THÊM DÒNG
            if (sl > hang.SoLuongTon)
            {
                MessageBox.Show($"Số lượng xuất ({sl}) vượt quá tồn kho ({hang.SoLuongTon})!",
                    "Không đủ hàng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra xem mặt hàng đã có trong danh sách chưa (nếu muốn gộp)
            var existing = DanhSachChiTiet.FirstOrDefault(x => x.MaHang == hang.MaHang);
            if (existing != null)
            {
                int tongMoi = existing.SoLuong + sl;
                if (tongMoi > hang.SoLuongTon)
                {
                    MessageBox.Show($"Tổng số lượng xuất ({tongMoi}) vượt quá tồn kho ({hang.SoLuongTon})!",
                        "Không đủ hàng", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                existing.SoLuong = tongMoi;
                existing.ThanhTien = tongMoi * existing.DonGia;
            }
            else
            {
                DanhSachChiTiet.Add(new ChiTietXuatDisplay
                {
                    MaHang = hang.MaHang,
                    TenHang = hang.TenHang,
                    TonKho = hang.SoLuongTon,
                    SoLuong = sl,
                    DonGia = dg,
                    ThanhTien = sl * dg
                });
            }

            CapNhatTong();
            dgChiTiet.Items.Refresh();

            cboHang.SelectedIndex = -1;
            txtSoLuong.Text = "1";
            txtDonGia.Text = "0";
        }

        private void btnXoaDong_Click(object sender, RoutedEventArgs e)
        {
            if (dgChiTiet.SelectedItem is ChiTietXuatDisplay row)
            {
                DanhSachChiTiet.Remove(row);
                CapNhatTong();
            }
        }

        private void CapNhatTong()
        {
            decimal tong = DanhSachChiTiet.Sum(x => x.ThanhTien ?? 0);
            lblTong.Text = $"Tổng: {tong:N0} ₫";
        }

        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLyDo.Text))
            { MessageBox.Show("Vui lòng nhập lý do xuất!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (DanhSachChiTiet.Count == 0)
            { MessageBox.Show("Vui lòng thêm ít nhất 1 mặt hàng!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            LyDo = txtLyDo.Text.Trim();
            GhiChu = txtGhiChu.Text.Trim();
            DialogResult = true;
        }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}