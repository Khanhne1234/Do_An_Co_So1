using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QLCHBanLinhKien.Class;

namespace QLCHBanLinhKien
{
    /// Form cảnh báo hàng tồn kho thấp
    /// Hiển thị danh sách sản phẩm có số lượng tồn kho dưới ngưỡng cảnh báo
    public partial class frmCanhBaoHangTon : Form
    {
        // DataTable lưu dữ liệu hàng tồn kho
        private DataTable dtHangTon;
        /// Constructor khởi tạo form
        public frmCanhBaoHangTon()
        {
            InitializeComponent();// Thiết lập các thuộc tính cho DataGridView
        }
        /// Sự kiện load form
        /// Thiết lập mức cảnh báo mặc định và load dữ liệu
        private void frmCanhBaoHangTon_Load(object sender, EventArgs e)
        {
            nudMucCanhBao.Value = 10; // Mặc định cảnh báo khi tồn < 10
            LoadData();
        }
        /// Load danh sách sản phẩm có tồn kho thấp
        /// Highlight màu theo mức độ: đỏ (0), vàng (< 5)
        private void LoadData()
        {
            try
            {
                Functions.Connect();
                // Lấy dữ liệu sản phẩm có tồn kho thấp hơn hoặc bằng mức cảnh báo
                string sql = @"SELECT sp.MaSanPham AS MaSP, sp.TenSanPham AS TenSP, dm.TenDanhMuc, ncc.TenNCC, sp.SoLuongTon, sp.GiaBan AS DonGiaBan
                               FROM SanPham sp
                               LEFT JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
                               LEFT JOIN NhaCungCap ncc ON sp.MaNCC = ncc.MaNCC
                               WHERE sp.SoLuongTon <= @MucCanhBao
                               ORDER BY sp.SoLuongTon ASC";

                SqlCommand cmd = new SqlCommand(sql, Functions.conn);
                cmd.Parameters.AddWithValue("@MucCanhBao", (int)nudMucCanhBao.Value);// Sử dụng SqlDataAdapter để điền dữ liệu vào DataTable

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                dtHangTon = new DataTable();
                da.Fill(dtHangTon);

                dgvHangTon.DataSource = dtHangTon;

                // Format columns
                if (dgvHangTon.Columns["MaSP"] != null)
                    dgvHangTon.Columns["MaSP"].HeaderText = "Ma SP";
                if (dgvHangTon.Columns["TenSP"] != null)
                    dgvHangTon.Columns["TenSP"].HeaderText = "Ten san pham";
                if (dgvHangTon.Columns["TenDanhMuc"] != null)
                    dgvHangTon.Columns["TenDanhMuc"].HeaderText = "Danh muc";
                if (dgvHangTon.Columns["TenNCC"] != null)
                    dgvHangTon.Columns["TenNCC"].HeaderText = "Nha cung cap";
                if (dgvHangTon.Columns["SoLuongTon"] != null)
                {
                    dgvHangTon.Columns["SoLuongTon"].HeaderText = "So luong ton";
                    dgvHangTon.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvHangTon.Columns["DonGiaBan"] != null)
                {
                    dgvHangTon.Columns["DonGiaBan"].HeaderText = "Don gia";
                    dgvHangTon.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
                }

                // Highlight rows with 0 stock
                foreach (DataGridViewRow row in dgvHangTon.Rows)
                {
                    if (row.Cells["SoLuongTon"].Value != null)
                    {
                        int soLuong = Convert.ToInt32(row.Cells["SoLuongTon"].Value);// Màu đỏ nếu số lượng = 0, vàng nếu số lượng <= 5
                        if (soLuong == 0)
                        {
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                            row.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                        }
                        else if (soLuong <= 5)
                        {
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                        }
                    }
                }

                lblTongSP.Text = "Tong san pham can nhap: " + dtHangTon.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai du lieu: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Functions.Disconnect();// Đảm bảo đóng kết nối sau khi hoàn thành
            }
        }
        /// Sự kiện click nút Tìm kiếm
        /// Load lại dữ liệu theo mức cảnh báo mới
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        /// Xuất báo cáo hàng tồn kho
        private void btnReport_Click(object sender, EventArgs e)
        {
            if (dtHangTon == null || dtHangTon.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmReportViewer.ShowCanhBaoHangTon(dtHangTon, (int)nudMucCanhBao.Value);// Truyền DataTable và mức cảnh báo để hiển thị báo cáo
        }

        /// Đóng form
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
