using QLHangTonKho.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace QLHangTonKho.Views
{
    public partial class NhaCungCapDialog : Window
    {
        public NhaCungCap KetQua { get; private set; }
        private readonly NhaCungCap _editItem;

        public NhaCungCapDialog()
        {
            InitializeComponent();
        }

        public NhaCungCapDialog(NhaCungCap ncc) : this()
        {
            _editItem = ncc;
            lblTitle.Text = "✏️ Cập nhật nhà cung cấp";
            txtTenNCC.Text = ncc.TenNCC;
            txtDiaChi.Text = ncc.DiaChi;
            txtDienThoai.Text = ncc.DienThoai;
            txtEmail.Text = ncc.Email;
            chkTrangThai.IsChecked = ncc.TrangThai;
        }

        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            // 1. Kiểm tra tên
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Validate số điện thoại
            string phone = txtDienThoai.Text.Trim();
            if (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, @"^0[0-9]{9,10}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! (VD: 0912345678)", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Validate email (định dạng)
            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email))
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                    // Kiểm tra thêm: phải có dấu chấm sau @ và không có khoảng trắng
                    if (addr.Address != email || !email.Contains(".") || email.Contains(" "))
                        throw new Exception();
                }
                catch
                {
                    MessageBox.Show("Email không hợp lệ! (VD: ten@domain.com)", "Thiếu thông tin",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // 4. Kiểm tra email trùng
            if (!string.IsNullOrEmpty(email))
            {
                using (var db = new QLHangTonKhoEntities())
                {
                    int currentId = _editItem?.MaNCC ?? 0;
                    bool emailExists = db.NhaCungCaps.Any(n => n.Email == email && n.MaNCC != currentId);

                    if (emailExists)
                    {
                        MessageBox.Show($"Email '{email}' đã được sử dụng!", "Thiếu thông tin",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
            }

            // 5. Tạo kết quả
            KetQua = new NhaCungCap
            {
                MaNCC = _editItem?.MaNCC ?? 0,
                TenNCC = txtTenNCC.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                DienThoai = phone,
                Email = string.IsNullOrEmpty(email) ? null : email,
                TrangThai = chkTrangThai.IsChecked == true
            };

            DialogResult = true;
        }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}