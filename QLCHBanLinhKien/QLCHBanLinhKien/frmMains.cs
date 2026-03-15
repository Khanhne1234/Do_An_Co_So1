using System;
using System.Windows.Forms;
using QLCHBanLinhKien.Class;

namespace QLCHBanLinhKien
{
    /// Form chính của ứng dụng - MDI Container
    /// Chứa menu điều hướng và hiển thị các form con bên trong
    /// Phân quyền hiển thị menu theo vai trò người dùng
    public partial class frmMains : Form
    {
        /// Constructor khởi tạo form chính
        public frmMains()
        {
            InitializeComponent();
        }

        /// Sự kiện load form chính
        /// Kết nối database, hiển thị thông tin người dùng
        /// Phân quyền menu theo vai trò và mở form mặc định
        private void frmMains_Load(object sender, EventArgs e)
        {
            Functions.Connect(); // Kết nối database
            
            // Hiển thị thông tin người dùng đang đăng nhập
            lblUser.Text = "Người dùng: " + Functions.currentUser;
            lblRole.Text = "Vai trò: " + Functions.currentUserRole;
            
            // Phân quyền: ẩn các menu dành cho quản trị nếu là nhân viên
            if (Functions.currentUserRole != "Quản trị")
            {
                this.mnuBaoCaoDoanhThu.Visible = false;
                this.mnuThongKeNhanVien.Visible = false;
                this.mnuNguoiDung.Visible = false;
                this.mnuCauHinh.Visible = false;
                OpenChildForm(new frmPOS()); // Nhân viên vào thẳng màn hình bán hàng
                return;
            }
            OpenChildForm(new frmDashboard()); // Quản trị vào Dashboard
        }

        /// Mở form con trong vùng hiển thị chính
        /// Đóng form con hiện tại trước khi mở form mới
        /// <param name="childForm">Form con cần mở</param>
        private void OpenChildForm(Form childForm)
        {
            // Dong form con hien tai neu co
            foreach (Control control in panelDesktopPane.Controls)
            {
                if (control is Form)
                {
                    control.Dispose();
                    panelDesktopPane.Controls.Remove(control);
                    break;
                }
            }

            // Mo form con moi
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktopPane.Controls.Add(childForm);
            panelDesktopPane.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        /// Sự kiện click menu Thoát
        /// Hỏi xác nhận và thoát ứng dụng
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Functions.Disconnect(); // Ngắt kết nối database
                Application.Exit();
            }
        }
        /// Sự kiện click menu Đăng xuất
        /// Quay về màn hình đăng nhập
        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Functions.Disconnect();
                this.Hide();
                frmLogin frm = new frmLogin();
                frm.ShowDialog();
                this.Close();
            }
        }
        /// Mở form Dashboard - Tổng quan hệ thống
        private void mnuDashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDashboard());
        }

        // ===================== MENU DANH MỤC =====================
        
        /// Mở form Quản lý sản phẩm
        private void mnuSanPham_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLySanPham());
        }
        /// Mở form Quản lý danh mục sản phẩm
        private void mnuDanhMuc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyDanhMuc());
        }

        /// Mở form Quản lý khách hàng
        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyKhachHang());
        }

        /// Mở form Quản lý nhà cung cấp
        private void mnuNhaCungCap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyNhaCungCap());
        }
        /// Mở form Quản lý người dùng (chỉ dành cho quản trị)
        private void mnuNguoiDung_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyNguoiDung());
        }

        // ===================== MENU HÓA ĐƠN =====================
        
        /// Mở form POS - Màn hình bán hàng
        private void mnuBanHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmPOS());
        }
        /// Mở form Tìm kiếm hóa đơn
        private void mnuTimHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTimHoaDon());
        }

        // ===================== MENU BÁO CÁO =====================
        /// Mở form Thống kê doanh thu
        private void mnuBaoCaoDoanhThu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKeDoanhThu());
        }
        /// Mở form Cảnh báo hàng tồn kho
        private void mnuBaoCaoHangTon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmCanhBaoHangTon());
        }
        /// Mở form Thống kê nhân viên
        private void mnuThongKeNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKeNhanVien());
        }
        /// Mở form Top sản phẩm bán chạy
        private void mnuTopSanPham_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTopSanPham());
        }
        /// Mở form Top khách hàng
        private void mnuTopKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTopKhachHang());
        }
        /// Mở form Lịch sử mua hàng
        private void mnuLichSuMuaHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLichSuMuaHang());
        }

        // ===================== MENU TÌM KIẾM =====================
        /// Mở form Tìm kiếm sản phẩm
        private void mnuTimSanPham_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTimSanPham());
        }
        /// Mở form Tìm kiếm khách hàng
        private void mnuTimKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTimKhachHang());
        }

        // ===================== MENU KHO HÀNG =====================
        /// Mở form Nhập hàng
        private void mnuNhapHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhapHang());
        }
        /// Mở form Cập nhật sản phẩm (Dialog)
        private void mnuCapNhatSanPham_Click(object sender, EventArgs e)
        {
            frmCapNhatSanPham frm = new frmCapNhatSanPham();
            frm.ShowDialog();
        }

        // ===================== MENU HỆ THỐNG =====================
        /// Mở form Thông tin cá nhân
        private void mnuThongTinCaNhan_Click(object sender, EventArgs e)
        {
            frmThongTinCaNhan frm = new frmThongTinCaNhan(Functions.currentUserId);
            frm.ShowDialog();
        }

        /// Mở form Cấu hình hệ thống
        private void mnuCauHinh_Click(object sender, EventArgs e)
        {
            frmCauHinh frm = new frmCauHinh();
            frm.ShowDialog();
        }

        // ===================== MENU TRỢ GIÚP =====================
        
        private void mnuGioiThieu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chương trình quản lý cửa hàng linh kiện điện tử\nPhiên bản: 1.0.0\nTác giả: MSSV_236768",
                "Giới thiệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        /// Hiển thị thông tin hướng dẫn sử dụng
        private void mnuHuongDan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Liên hệ: support@linhkien.vn", "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuDanhMucMenu_Click(object sender, EventArgs e)
        {
            // Menu cha - không xử lý
        }

        private void mnuKho_Click(object sender, EventArgs e)
        {
            // Menu cha - không xử lý
        }
    }
}
