using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QLCHBanLinhKien.Class;

namespace QLCHBanLinhKien
{
    /// Form xem và cập nhật thông tin cá nhân của người dùng đang đăng nhập

    public partial class frmThongTinCaNhan : Form
    {
        // Mã người dùng đang xem thông tin
        private int maNguoiDung;

        /// Constructor - nhận mã người dùng cần hiển thị
    
        /// <param name="maNguoiDung">Mã người dùng trong database</param>
        public frmThongTinCaNhan(int maNguoiDung)
        {
            InitializeComponent();
            this.maNguoiDung = maNguoiDung;
        }

        /// Sự kiện load form
        /// Load thông tin người dùng từ database
 
        private void frmThongTinCaNhan_Load(object sender, EventArgs e)
        {
            LoadThongTin();
        }

        /// Load thông tin người dùng từ database lên form
       
        private void LoadThongTin()
        {
            try
            {
                string query = @"SELECT TenDangNhap, HoTen, Email, SoDienThoai, VaiTro, TrangThai 
                                 FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNguoiDung", maNguoiDung)
                };

                DataTable dt = Functions.GetDataTable(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtTenDangNhap.Text = row["TenDangNhap"].ToString();
                    txtHoTen.Text = row["HoTen"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtSoDienThoai.Text = row["SoDienThoai"].ToString();
                    lblVaiTro.Text = row["VaiTro"].ToString();
                    lblTrangThai.Text = Convert.ToBoolean(row["TrangThai"]) ? "Đang hoạt động" : "Ngưng hoạt động";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// Sự kiện click nút Lưu
        /// Cập nhật thông tin cá nhân vào database
     
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                string query = @"UPDATE NguoiDung 
                                 SET HoTen = @HoTen, Email = @Email, SoDienThoai = @SoDienThoai 
                                 WHERE MaNguoiDung = @MaNguoiDung";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@HoTen", txtHoTen.Text.Trim()),
                    new SqlParameter("@Email", txtEmail.Text.Trim()),
                    new SqlParameter("@SoDienThoai", txtSoDienThoai.Text.Trim()),
                    new SqlParameter("@MaNguoiDung", maNguoiDung)
                };

                bool result = Functions.RunSQL(query, parameters);
                if (result)
                {
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Cập nhật thông tin thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// Kiểm tra tính hợp lệ của dữ liệu nhập
       
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Email không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            return true;
        }
        /// Kiểm tra định dạng email hợp lệ
        /// <param name="email">Địa chỉ email cần kiểm tra</param>
        /// <returns>True nếu hợp lệ</returns>
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// Sự kiện click nút Đổi mật khẩu
        /// Mở form đổi mật khẩu
        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau frm = new frmDoiMatKhau(maNguoiDung, txtTenDangNhap.Text);
            frm.ShowDialog();
        }

        /// <summary>
        /// Đóng form
        /// </summary>
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
