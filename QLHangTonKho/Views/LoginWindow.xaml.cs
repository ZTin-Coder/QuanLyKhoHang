using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QLHangTonKho.Helpers;
using QLHangTonKho.Models;

namespace QLHangTonKho.Views
{
    public partial class LoginWindow : Window
    {
        // Khởi tạo DbContext của Entity Framework
        private readonly QLHangTonKhoEntities _context = new QLHangTonKhoEntities();
        private bool _isProcessing = false;

        public LoginWindow()
        {
            InitializeComponent();

            txtUsername.Focus();

            panelLogin.PreviewKeyDown += (s, e) => {
                if (e.Key == Key.Enter && !_isProcessing && btnDangNhap.IsEnabled)
                    btnDangNhap_Click(null, null);
            };

            panelRegister.PreviewKeyDown += (s, e) => {
                if (e.Key == Key.Enter && !_isProcessing && btnDangKy.IsEnabled)
                    btnDangKy_Click(null, null);
            };

            this.MouseLeftButtonDown += (s, e) => {
                if (e.ButtonState == MouseButtonState.Pressed && e.ClickCount == 1)
                    this.DragMove();
            };
        }

        private void TabLogin_Click(object sender, RoutedEventArgs e)
        {
            btnTabLogin.IsChecked = true;
            btnTabRegister.IsChecked = false;

            panelLogin.Visibility = Visibility.Visible;
            panelRegister.Visibility = Visibility.Collapsed;
            lblSubtitle.Text = "Chào mừng đến Hệ thống Quản lý Kho";

            txtUsername.Focus();
            txtPassword.Clear();
            lblLoginError.Visibility = Visibility.Collapsed;
        }

        private void TabRegister_Click(object sender, RoutedEventArgs e)
        {
            btnTabLogin.IsChecked = false;
            btnTabRegister.IsChecked = true;

            panelLogin.Visibility = Visibility.Collapsed;
            panelRegister.Visibility = Visibility.Visible;
            lblSubtitle.Text = "Tạo tài khoản nhân viên mới";

            txtRegUsername.Focus();
            txtRegPassword.Clear();
            lblRegError.Visibility = Visibility.Collapsed;
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            bool hasText = txtPassword.SecurePassword.Length > 0;
            pwdPlaceholder.Visibility = hasText ? Visibility.Collapsed : Visibility.Visible;
        }
        private async void btnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing) return;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowLoginError("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                return;
            }

            _isProcessing = true;
            btnDangNhap.IsEnabled = false;
            btnDangNhap.Content = "⏳ Đang xử lý...";
            lblLoginError.Visibility = Visibility.Collapsed;

            try
            {
                await Task.Run(() => {
                    string hash = AuthHelper.HashPassword(password);
                    var taiKhoan = _context.TaiKhoans
                        .FirstOrDefault(tk => tk.TenDangNhap == username && tk.MatKhau == hash);

                    Dispatcher.Invoke(() => {
                        if (taiKhoan == null)
                        {
                            ShowLoginError("Tên đăng nhập hoặc mật khẩu không đúng.");
                            return;
                        }

                        if (taiKhoan.TrangThai == false)
                        {
                            ShowLoginError("Tài khoản của bạn đã bị khóa.");
                            return;
                        }

                        // Cập nhật thời gian đăng nhập cuối
                        taiKhoan.NgayDangNhapCuoi = DateTime.Now;
                        _context.SaveChanges();

                        // Lưu thông tin vào Session hệ thống
                        var s = UserSession.Current;
                        s.MaTK = taiKhoan.MaTK;
                        s.TenDangNhap = taiKhoan.TenDangNhap;
                        s.HoTen = taiKhoan.HoTen;
                        s.Email = taiKhoan.Email ?? "";
                        s.TenNhom = taiKhoan.NhomQuyen.TenNhom;
                        s.IsLoggedIn = true;

                        // Lấy các quyền hạn trực tiếp từ quan hệ bảng NhomQuyen trong EF
                        s.Quyen_XemHangHoa = taiKhoan.NhomQuyen.Quyen_XemHangHoa;
                        s.Quyen_SuaHangHoa = taiKhoan.NhomQuyen.Quyen_SuaHangHoa;
                        s.Quyen_XemNCC = taiKhoan.NhomQuyen.Quyen_XemNCC;
                        s.Quyen_SuaNCC = taiKhoan.NhomQuyen.Quyen_SuaNCC;
                        s.Quyen_XemPhieuNhap = taiKhoan.NhomQuyen.Quyen_XemPhieuNhap;
                        s.Quyen_TaoPhieuNhap = taiKhoan.NhomQuyen.Quyen_TaoPhieuNhap;
                        s.Quyen_XemPhieuXuat = taiKhoan.NhomQuyen.Quyen_XemPhieuXuat;
                        s.Quyen_TaoPhieuXuat = taiKhoan.NhomQuyen.Quyen_TaoPhieuXuat;
                        s.Quyen_XemBaoCao = taiKhoan.NhomQuyen.Quyen_XemBaoCao;
                        s.Quyen_QuanLyTaiKhoan = taiKhoan.NhomQuyen.Quyen_QuanLyTaiKhoan;

                        // Mở MainWindow
                        var main = new MainWindow();
                        main.Show();
                        this.Close();
                    });
                });
            }
            catch (Exception ex)
            {
                ShowLoginError($"Lỗi kết nối CSDL:\n{ex.Message}");
            }
            finally
            {
                _isProcessing = false;
                btnDangNhap.IsEnabled = true;
                btnDangNhap.Content = "Đăng nhập";
            }
        }

        // ── Đăng ký tài khoản mới bằng EF ────────────────────────────
        private async void btnDangKy_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing) return;

            string hoTen = txtRegHoTen.Text.Trim();
            string email = txtRegEmail.Text.Trim();
            string username = txtRegUsername.Text.Trim();
            string password = txtRegPassword.Password;

            // 1. Kiểm tra Họ tên
            if (string.IsNullOrWhiteSpace(hoTen))
            { ShowRegError("Vui lòng nhập họ tên."); return; }

            //Họ tên không chứa số
            if (hoTen.Any(char.IsDigit))
            { ShowRegError("Họ tên không được chứa số!"); return; }

            // Họ tên không chứa ký tự đặc biệt
            if (!IsValidName(hoTen))
            { ShowRegError("Họ tên không được chứa ký tự đặc biệt!"); return; }

            // 2. Kiểm tra Email
            if (string.IsNullOrWhiteSpace(email))
            {
                ShowRegError("Vui lòng nhập email!");
                return;
            }
            if (!string.IsNullOrEmpty(email))
            {
                string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                if (!System.Text.RegularExpressions.Regex.IsMatch(email, emailPattern))
                {
                    ShowRegError("Email không hợp lệ! (VD: ten@domain.com)");
                    return;
                }
            }
            // 3. Kiểm tra username
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowRegError("Vui lòng nhập tên đăng nhập!");
                return;
            }
            if (username.Length < 4)
            {
                ShowRegError("Tên đăng nhập tối thiểu 4 ký tự!");
                return;
            }
            if (username.Contains(" "))
            {
                ShowRegError("Tên đăng nhập không được chứa khoảng trắng!");
                return;
            }
            // Chỉ cho phép chữ cái, số, dấu gạch dưới
            if (!System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
            {
                ShowRegError("Tên đăng nhập chỉ được chứa chữ cái, số và dấu gạch dưới (_)!");
                return;
            }

            //4. Kiểm tra password
            if (string.IsNullOrWhiteSpace(password))
            { ShowRegError("Vui lòng nhập mật khẩu."); return; }
            if (password.Length < 6)
            { ShowRegError("Mật khẩu tối thiểu 6 ký tự."); return; }
            if (password.Contains(" "))
            { ShowRegError("Mật khẩu không được chứa khoảng trắng!"); return; }

            _isProcessing = true;
            btnDangKy.IsEnabled = false;
            btnDangKy.Content = "⏳ Đang xử lý...";
            lblRegError.Visibility = Visibility.Collapsed;

            try
            {
                await Task.Run(() => {
                    using (var db = new QLHangTonKhoEntities())
                    {
                        try
                        {
                            var nhomQuyen = db.NhomQuyens.FirstOrDefault(n => n.MaNhom == 2);
                            if (nhomQuyen == null)
                            {
                                Dispatcher.Invoke(() => ShowRegError("Lỗi: Chưa có nhóm quyền Nhân viên!"));
                                return;
                            }

                            bool isExist = db.TaiKhoans.Any(tk => tk.TenDangNhap == username);

                            Dispatcher.Invoke(() => {
                                if (isExist)
                                {
                                    ShowRegError("Tên đăng nhập này đã tồn tại trên hệ thống.");
                                    return;
                                }

                                string hash = AuthHelper.HashPassword(password);

                                var taiKhoanMoi = new TaiKhoan
                                {
                                    TenDangNhap = username,
                                    MatKhau = hash,
                                    HoTen = hoTen,
                                    Email = string.IsNullOrWhiteSpace(email) ? null : email,
                                    MaNhom = 2,
                                    TrangThai = true,
                                    NgayTao = DateTime.Now
                                };

                                db.TaiKhoans.Add(taiKhoanMoi);
                                db.SaveChanges();

                                MessageBox.Show($"✅ Đăng ký tài khoản '{username}' thành công!\nBạn có thể đăng nhập bằng tài khoản vừa tạo.",
                                    "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                                txtUsername.Text = username;
                                TabLogin_Click(null, null);
                            });
                        }
                        catch (Exception ex)
                        {
                            Dispatcher.Invoke(() => ShowRegError($"Lỗi: {ex.Message}"));
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                ShowRegError($"Lỗi hệ thống:\n{ex.Message}");
            }
            finally
            {
                _isProcessing = false;
                btnDangKy.IsEnabled = true;
                btnDangKy.Content = "Tạo tài khoản";
            }
        }

        private void ShowLoginError(string msg)
        {
            lblLoginError.Text = msg;
            lblLoginError.Visibility = Visibility.Visible;
            txtUsername.Focus();
        }

        private void ShowRegError(string msg)
        {
            lblRegError.Text = msg;
            lblRegError.Visibility = Visibility.Visible;
        }

        private void btnThoat_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
                Application.Current.Shutdown();
        }

        private bool IsValidName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            // Duyệt từng ký tự
            foreach (char c in input)
            {
                // Nếu không phải chữ cái, không phải khoảng trắng, không phải dấu gạch ngang
                if (!char.IsLetter(c) && c != ' ' && c != '-')
                    return false;
            }
            return true;
        }
    }
}