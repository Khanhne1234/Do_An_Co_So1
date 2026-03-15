using System;
using System.Data;
using System.Windows.Forms;
using QLCHBanLinhKien.Class;

namespace QLCHBanLinhKien
{
    /// Form Dashboard - Tổng quan hệ thống
    /// Hiển thị các thống kê: tổng sản phẩm, khách hàng, doanh thu,...
    public partial class frmDashboard : Form
    {
        /// Constructor khởi tạo form
        public frmDashboard()
        {
            InitializeComponent();
        }
        /// Sự kiện load form
        /// Load các thống kê tổng quan
        private void frmDashboard_Load(object sender, EventArgs e)
        {
            LoadThongKe();
        }
        /// Load và hiển thị các thông số thống kê
        /// Bao gồm: tổng SP, tổng KH, hóa đơn hôm nay, doanh thu,...
        private void LoadThongKe()
        {
            // Tổng số sản phẩm trong hệ thống
            string sqlSP = "SELECT COUNT(*) FROM SanPham";
            object resultSP = Functions.GetFieldValues(sqlSP);
            lblTongSanPham.Text = resultSP != null ? resultSP.ToString() : "0";

            // Tổng số khách hàng
            string sqlKH = "SELECT COUNT(*) FROM KhachHang";
            object resultKH = Functions.GetFieldValues(sqlKH);
            lblTongKhachHang.Text = resultKH != null ? resultKH.ToString() : "0";

            // Số hóa đơn phát sinh trong ngày hôm nay
            string sqlHD = "SELECT COUNT(*) FROM HoaDon WHERE CAST(NgayBan AS DATE) = CAST(GETDATE() AS DATE)";
            object resultHD = Functions.GetFieldValues(sqlHD);
            lblHoaDonHomNay.Text = resultHD != null ? resultHD.ToString() : "0";

            // Tổng doanh thu hôm nay
            string sqlDT = "SELECT ISNULL(SUM(ThanhTien), 0) FROM HoaDon WHERE CAST(NgayBan AS DATE) = CAST(GETDATE() AS DATE)";
            object resultDT = Functions.GetFieldValues(sqlDT);
            decimal doanhThuHomNay = resultDT != null && resultDT != DBNull.Value ? Convert.ToDecimal(resultDT) : 0;
            lblDoanhThuHomNay.Text = doanhThuHomNay.ToString("N0") + " VND";

            // Tổng doanh thu tháng này
            string sqlDTThang = "SELECT ISNULL(SUM(ThanhTien), 0) FROM HoaDon WHERE MONTH(NgayBan) = MONTH(GETDATE()) AND YEAR(NgayBan) = YEAR(GETDATE())";
            object resultDTThang = Functions.GetFieldValues(sqlDTThang);
            decimal doanhThuThang = resultDTThang != null && resultDTThang != DBNull.Value ? Convert.ToDecimal(resultDTThang) : 0;
            lblDoanhThuThang.Text = doanhThuThang.ToString("N0") + " VND";

            // Số sản phẩm sắp hết hàng (tồn kho < 10)
            string sqlCanhBao = "SELECT COUNT(*) FROM SanPham WHERE SoLuongTon < 10";
            object resultCB = Functions.GetFieldValues(sqlCanhBao);
            lblCanhBao.Text = resultCB != null ? resultCB.ToString() : "0";

            // Load danh sách hóa đơn gần đây
            LoadHoaDonGanDay();
            
            // Load top sản phẩm bán chạy
            LoadTopSanPham();
        }

        /// Load 10 hóa đơn gần đây nhất
        private void LoadHoaDonGanDay()
        {
            string sql = @"SELECT TOP 10 h.SoHoaDon AS 'Ma HD', h.NgayBan AS 'Ngay', 
                          ISNULL(k.HoTen, 'Khach le') AS 'Khach hang', 
                          h.ThanhTien AS 'Thanh toan'
                          FROM HoaDon h
                          LEFT JOIN KhachHang k ON h.MaKhachHang = k.MaKhachHang
                          ORDER BY h.NgayBan DESC";
            
            DataTable dt = Functions.GetDataToTable(sql);
            dgvHoaDonGanDay.DataSource = dt;
            
            if (dgvHoaDonGanDay.Columns.Count > 0)
            {
                dgvHoaDonGanDay.Columns["Thanh toan"].DefaultCellStyle.Format = "N0";
            }
        }
        /// Load top 10 sản phẩm bán chạy nhất
        private void LoadTopSanPham()
        {
            string sql = @"SELECT TOP 10 sp.TenSanPham AS 'San pham', 
                          SUM(ct.SoLuong) AS 'SL ban',
                          SUM(ct.ThanhTien) AS 'Doanh thu'
                          FROM ChiTietHoaDon ct
                          INNER JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                          GROUP BY sp.TenSanPham
                          ORDER BY SUM(ct.SoLuong) DESC";
            
            DataTable dt = Functions.GetDataToTable(sql);
            dgvTopSanPham.DataSource = dt;
            
            if (dgvTopSanPham.Columns.Count > 0)
            {
                dgvTopSanPham.Columns["Doanh thu"].DefaultCellStyle.Format = "N0";
            }
        }

        /// Sự kiện click nút Làm mới
        /// Tải lại toàn bộ thống kê
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }
    }
}
