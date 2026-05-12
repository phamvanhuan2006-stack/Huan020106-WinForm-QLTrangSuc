using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn1
{
    public partial class FormGioHang : Form
    {
        DataTable gioHang;
        SqlConnection cnn;
        string connectionString = @"Data Source=HUANPV\SQLEXPRESS01;Initial Catalog=JewelryManagement;Integrated Security=True";

        public FormGioHang()
        {
            InitializeComponent();
        }

        private void FormGioHang_Load(object sender, EventArgs e)
        {
            dgvGioHang.DataSource = Cart.gioHang;

            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.RowHeadersVisible = false;

            // ẩn MaSP
            if (dgvGioHang.Columns.Contains("MaSP"))
                dgvGioHang.Columns["MaSP"].Visible = false;

            // thêm STT
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = "STT";
            col.HeaderText = "STT";

            dgvGioHang.Columns.Insert(0, col);

            CapNhatSTT();
            HienThiTongTien();

            Cart.gioHang.RowChanged += (s, ev) => HienThiTongTien();
            Cart.gioHang.RowDeleted += (s, ev) => HienThiTongTien();
        }

   

        void CapNhatSTT()
        {
            for (int i = 0; i < dgvGioHang.Rows.Count; i++)
            {
                dgvGioHang.Rows[i].Cells["STT"].Value = i + 1;
            }
        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "Bạn đang đăng nhập vào tài khoản rồi, xin vui lòng thử lại sau",
            "Thông báo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn có muốn đăng xuất không?",
                             "Xác nhận",
                             MessageBoxButtons.YesNo);

            if (rs == DialogResult.Yes)
            {
                this.Hide(); // ẩn admin

                DangNhap f = new DangNhap();
                f.Show(); // mở lại login
            }
        }

        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            FormKhachHang fKH = new FormKhachHang();

            fKH.FormClosed += (s, args) => this.Show();

            fKH.Show();
        }

        private void hướngDẫnSửDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string huongDan =
            "📌 HƯỚNG DẪN SỬ DỤNG PHẦN MỀM QUẢN LÝ TRANG SỨC\n\n" +

            "🔐 1. Đăng nhập:\n" +
            "- Nhập tài khoản và mật khẩu\n" +
            "- Nhấn 'Đăng nhập' để vào hệ thống\n\n" +

            "💎 2. Quản lý sản phẩm:\n" +
            "- Xem danh sách sản phẩm\n" +
            "- Thêm / Xóa sản phẩm trong giỏ hàng\n" +
            "- Tìm kiếm sản phẩm theo tên\n\n" +
            "- Thanh toán sản phẩm trong giỏ hàng\n\n" +

            "⚙️ 3. Chức năng khác:\n" +
            "- Làm mới dữ liệu\n" +
            "- Đăng xuất khỏi hệ thống\n\n" +

            "👉 Lưu ý:\n" +
            "- Nhập đúng định dạng số\n" +
            "- Không để trống thông tin quan trọng";

            MessageBox.Show(huongDan, "Hướng dẫn sử dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow != null)
            {
                dgvGioHang.Rows.RemoveAt(dgvGioHang.CurrentRow.Index);
                MessageBox.Show("🗑️ Đã xóa sản phẩm khỏi giỏ hàng!");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
            }
            HienThiTongTien();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (Cart.gioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            decimal tongTien = 0;

            foreach (DataRow r in Cart.gioHang.Rows)
            {
                tongTien += Convert.ToDecimal(r["Gia"]) *
                            Convert.ToInt32(r["SoLuong"]);
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 🔥 LƯU HÓA ĐƠN
                    string sqlHD = @"INSERT INTO HoaDon(NgayLap, TongTien)
                             OUTPUT INSERTED.MaHoaDon
                             VALUES(GETDATE(), @tong)";

                    SqlCommand cmdHD = new SqlCommand(sqlHD, conn);
                    cmdHD.Parameters.AddWithValue("@tong", tongTien);

                    int maHD = (int)cmdHD.ExecuteScalar();

                    // 🔥 LƯU CHI TIẾT HÓA ĐƠN
                    foreach (DataRow r in Cart.gioHang.Rows)
                    {
                        decimal gia = Convert.ToDecimal(r["Gia"]);
                        int sl = Convert.ToInt32(r["SoLuong"]);
                        decimal thanhTien = gia * sl;

                        string sqlCT = @"INSERT INTO ChiTietHoaDon
                        (MaHoaDon, MaTrangSuc, SoLuong, DonGia)
                        VALUES
                        (@mahd, @masp, @sl, @gia)";

                        SqlCommand cmdCT = new SqlCommand(sqlCT, conn);

                        cmdCT.Parameters.AddWithValue("@mahd", maHD);
                        cmdCT.Parameters.AddWithValue("@masp", r["MaSP"]);
                        cmdCT.Parameters.AddWithValue("@tensp", r["TenSP"]);
                        cmdCT.Parameters.AddWithValue("@gia", gia);
                        cmdCT.Parameters.AddWithValue("@sl", sl);
                        cmdCT.Parameters.AddWithValue("@tt", thanhTien);

                        cmdCT.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thanh toán thành công!");

                // 🔥 XÓA GIỎ HÀNG
                Cart.gioHang.Clear();
                HienThiTongTien();

                // 🔥 UPDATE FORM BÁO CÁO
                FormBaoCao fBC = Application.OpenForms["FormBaoCao"] as FormBaoCao;
                if (fBC != null)
                {
                    fBC.HienThiTongDoanhThu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void HienThiTongTien()
        {
            decimal tong = 0;

            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (row.IsNewRow) continue;

                // kiểm tra null
                if (row.Cells["Gia"].Value != DBNull.Value &&
                    row.Cells["SoLuong"].Value != DBNull.Value)
                {
                    decimal gia = Convert.ToDecimal(row.Cells["Gia"].Value);

                    int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);

                    tong += gia * soLuong;
                }
            }

            lblTongTien.Text = tong.ToString("N0") + " VNĐ";
        }
        private void lblTongTien_Click(object sender, EventArgs e)
        {
            
        }
    }
}
