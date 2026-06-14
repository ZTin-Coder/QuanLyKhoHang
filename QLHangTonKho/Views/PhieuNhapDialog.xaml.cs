using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using QLHangTonKho.Models;

namespace QLHangTonKho.Views
{
    // Tạo class wrapper có thêm TenHang
    public class ChiTietNhapDisplay : ChiTietNhap
    {
        public string TenHang { get; set; }
    }

    public partial class PhieuNhapDialog : Window
    {
        // ── Output cho ViewModel ──────────────────────────────────────
        public int MaNCC { get; private set; }
        public string GhiChu { get; private set; }

        // SỬA: Dùng ChiTietNhapDisplay thay vì ChiTietNhap
        public ObservableCollection<ChiTietNhapDisplay> DanhSachChiTiet { get; }
            = new ObservableCollection<ChiTietNhapDisplay>();

        public PhieuNhapDialog()
        {
            InitializeComponent();
            dgChiTiet.ItemsSource = DanhSachChiTiet;
            NapComboBox();
        }

        // ── Nạp ComboBox ─────────────────────────────────────────────
        private void NapComboBox()
        {
            try
            {
                using (var db = new QLHangTonKhoEntities())
                {
                    cboNCC.ItemsSource = db.NhaCungCaps.Where(n => n.TrangThai == true).ToList();
                    cboNCC.DisplayMemberPath = "TenNCC";
                    cboNCC.SelectedValuePath = "MaNCC";

                    cboHang.ItemsSource = db.HangHoas.Where(h => h.TrangThai == true).ToList();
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

        // ── Thêm dòng chi tiết ───────────────────────────────────────
        private void btnThemDong_Click(object sender, RoutedEventArgs e)
        {
            if (cboHang.SelectedItem == null)
            { MessageBox.Show("Vui lòng chọn hàng hóa!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            { MessageBox.Show("Số lượng phải lớn hơn 0!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!decimal.TryParse(txtDonGia.Text, out decimal dg) || dg < 0)
            { MessageBox.Show("Đơn giá không hợp lệ!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            var hang = (HangHoa)cboHang.SelectedItem;

            // SỬA: Dùng ChiTietNhapDisplay và gán TenHang
            DanhSachChiTiet.Add(new ChiTietNhapDisplay
            {
                MaHang = hang.MaHang,
                TenHang = hang.TenHang,  // Quan trọng: Gán tên hàng
                SoLuong = sl,
                DonGia = dg,
                ThanhTien = sl * dg
            });
            CapNhatTong();

            // Reset fields
            cboHang.SelectedIndex = -1;
            txtSoLuong.Text = "1";
            txtDonGia.Text = "0";
        }

        // ── Xóa dòng đã chọn ─────────────────────────────────────────
        private void btnXoaDong_Click(object sender, RoutedEventArgs e)
        {
            // SỬA: Dùng ChiTietNhapDisplay
            if (dgChiTiet.SelectedItem is ChiTietNhapDisplay ct)
            {
                DanhSachChiTiet.Remove(ct);
                CapNhatTong();
            }
        }

        // ── Cập nhật label tổng tiền ──────────────────────────────────
        private void CapNhatTong()
        {
            decimal tong = DanhSachChiTiet.Sum(x => x.ThanhTien ?? 0);
            lblTong.Text = $"Tổng: {tong:N0} ₫";
        }

        // ── Lưu ───────────────────────────────────────────────────────
        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (cboNCC.SelectedValue == null)
            { MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (DanhSachChiTiet.Count == 0)
            { MessageBox.Show("Vui lòng thêm ít nhất 1 mặt hàng!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            MaNCC = Convert.ToInt32(cboNCC.SelectedValue);
            GhiChu = txtGhiChu.Text.Trim();
            DialogResult = true;
        }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}