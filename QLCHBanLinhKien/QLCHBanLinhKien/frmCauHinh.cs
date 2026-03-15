using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QLCHBanLinhKien.Class;

namespace QLCHBanLinhKien
{
    /// Form cấu hình hệ thống
    /// Cho phép thiết lập kết nối database và xem thông tin hệ thống
    /// Chỉ dành cho quản trị viên
    public partial class frmCauHinh : Form
    {

        /// Constructor khởi tạo form
        public frmCauHinh()
        {
            InitializeComponent();
        }

        /// Sự kiện load form
        /// Load cấu hình database và thông tin hệ thống
        private void frmCauHinh_Load(object sender, EventArgs e)
        {
            LoadCauHinh();         // Load thông tin kết nối database
            LoadThongTinHeThong(); // Load thông tin hệ thống
        }
        /// Load cấu hình kết nối database từ Settings
        private void LoadCauHinh()
        {
            // Load connection string từ Settings
            string connStr = Properties.Settings.Default.QuanLyBanHangConnectionString;
            if (!string.IsNullOrEmpty(connStr))
            {
                try
                {
                    SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connStr);
                    txtServer.Text = builder.DataSource;// Phân tích connection string để điền vào các ô nhập liệu
                    txtDatabase.Text = builder.InitialCatalog;// Kiểm tra nếu sử dụng Windows Authentication hay SQL Server Authentication
                    chkWindowsAuth.Checked = builder.IntegratedSecurity;// Nếu không dùng Windows Authentication thì điền username và password
                    txtUsername.Text = builder.UserID;// Lưu ý: Password thường không được lưu trong connection string khi dùng Integrated Security, nên có thể để trống hoặc hiển thị thông báo nếu cần
                    txtPassword.Text = builder.Password;// Nếu password có trong connection string (không khuyến khích), thì hiển thị nó, ngược lại để trống
                }
                catch
                {
                    // Default values nếu không parse được
                    txtServer.Text = @"DESKTOP-EBPD2D3\SQLEXPRESS";
                    txtDatabase.Text = "QLCHLinhKienDienTu";
                    chkWindowsAuth.Checked = true;
                }
            }

            txtUsername.Enabled = !chkWindowsAuth.Checked;
            txtPassword.Enabled = !chkWindowsAuth.Checked;
        }
        /// Load và hiển thị thông tin hệ thống
        /// Gồm: phiên bản, .NET, OS, tên máy, trạng thái kết nối
        private void LoadThongTinHeThong()
        {
            try
            {
                // Hiển thị thông tin hệ thống
                lblPhienBan.Text = "Phiên bản: 1.0.0";
                lblDotNet.Text = ".NET Framework: " + Environment.Version.ToString();
                lblOS.Text = "Hệ điều hành: " + Environment.OSVersion.ToString();
                lblMachineName.Text = "Tên máy: " + Environment.MachineName;

                // Kiểm tra kết nối database
                if (Functions.conn != null && Functions.conn.State == System.Data.ConnectionState.Open)
                {
                    lblKetNoi.Text = "Trạng thái: Đã kết nối";
                    lblKetNoi.ForeColor = Color.Green;
                }
                else
                {
                    lblKetNoi.Text = "Trạng thái: Chưa kết nối";
                    lblKetNoi.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblKetNoi.Text = "Lỗi: " + ex.Message;
                lblKetNoi.ForeColor = Color.Red;
            }
        }

        /// Sự kiện thay đổi checkbox Windows Authentication
        /// Bật/tắt các ô nhập Username và Password
        private void chkWindowsAuth_CheckedChanged(object sender, EventArgs e)
        {
            txtUsername.Enabled = !chkWindowsAuth.Checked;
            txtPassword.Enabled = !chkWindowsAuth.Checked;
        }

        /// Sự kiện click nút Test kết nối
        /// Kiểm tra kết nối đến SQL Server
        private void btnTestKetNoi_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString;
                if (chkWindowsAuth.Checked)
                {
                    connectionString = $"Data Source={txtServer.Text};Initial Catalog={txtDatabase.Text};Integrated Security=True";
                }
                else
                {
                    connectionString = $"Data Source={txtServer.Text};Initial Catalog={txtDatabase.Text};User ID={txtUsername.Text};Password={txtPassword.Text}";
                }

                using (SqlConnection testConn = new SqlConnection(connectionString))
                {
                    testConn.Open();
                    MessageBox.Show("Kết nối thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    testConn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối thất bại!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// Sự kiện click nút Lưu Database
        /// Lưu cấu hình kết nối vào file config riêng và thông báo khởi động lại ứng dụng
        private void btnLuuDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo connection string mới
                string connectionString;
                if (chkWindowsAuth.Checked)
                {
                    connectionString = $"Data Source={txtServer.Text};Initial Catalog={txtDatabase.Text};Integrated Security=True";
                }
                else
                {
                    connectionString = $"Data Source={txtServer.Text};Initial Catalog={txtDatabase.Text};User ID={txtUsername.Text};Password={txtPassword.Text}";
                }

                // Test trước khi lưu
                using (SqlConnection testConn = new SqlConnection(connectionString))
                {
                    testConn.Open();
                    testConn.Close();
                }

                // Lưu connection string vào file config riêng
                string dbConfigPath = Path.Combine(Application.StartupPath, "database.config");
                string[] dbLines = new string[]
                {
                    "Server=" + txtServer.Text,
                    "Database=" + txtDatabase.Text,
                    "WindowsAuth=" + chkWindowsAuth.Checked.ToString(),
                    "Username=" + txtUsername.Text,
                    "Password=" + txtPassword.Text,
                    "ConnectionString=" + connectionString
                };
                File.WriteAllLines(dbConfigPath, dbLines);

                MessageBox.Show("Đã lưu thông tin kết nối!\nKhởi động lại ứng dụng để áp dụng thay đổi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// Đóng form cấu hình
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblOS_Click(object sender, EventArgs e)
        {

        }
    }
}
