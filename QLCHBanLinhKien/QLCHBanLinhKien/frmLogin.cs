using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QLCHBanLinhKien.Class;

namespace QLCHBanLinhKien
{
    /// Form đăng nhập hệ thống
    /// Xác thực người dùng trước khi vào ứng dụng
    public partial class frmLogin : Form
    {
        // Static property để truy cập từ các form khác
        public static int MaNguoiDung { get; set; }

        /// Constructor khởi tạo form đăng nhập
        public frmLogin()
        {
            InitializeComponent();
        }
        /// Sự kiện load form
        /// Kết nối database và thiết lập PasswordChar
        private void frmLogin_Load(object sender, EventArgs e)
        {
            Functions.ConnectSilent(); // Kết nối database im lặng
            txtMatKhau.PasswordChar = '*'; // Ẩn ký tự mật khẩu
        }
        /// Sự kiện click nút Đăng nhập
        /// Kiểm tra và xác thực thông tin người dùng
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            // Su dung parameterized query de tranh SQL Injection
            string sql = "SELECT MaNguoiDung, HoTen, VaiTro, TrangThai FROM NguoiDung WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
            SqlParameter[] parameters = {
                new SqlParameter("@TenDangNhap", txtTenDangNhap.Text),
                new SqlParameter("@MatKhau", txtMatKhau.Text)
            };

            DataTable dt = Functions.GetDataTable(sql, parameters);

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["TrangThai"].ToString() == "False")
                {
                    MessageBox.Show("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Functions.currentUserId = Convert.ToInt32(dt.Rows[0]["MaNguoiDung"]);
                Functions.currentUser = dt.Rows[0]["HoTen"].ToString();
                Functions.currentUserRole = dt.Rows[0]["VaiTro"].ToString();
                MaNguoiDung = Functions.currentUserId;

                MessageBox.Show($"Đăng nhập thành công!\nXin chào {Functions.currentUser}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                frmMains frmMain = new frmMains();
                frmMain.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtTenDangNhap.Focus();
            }
        }

        /// Sự kiện click nút Thoát
        /// Đóng ứng dụng hoàn toàn
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
