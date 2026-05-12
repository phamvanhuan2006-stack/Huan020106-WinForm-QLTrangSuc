using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace DoAn1
{
    public partial class FormKhachHang : Form
    {
        DataTable gioHang = new DataTable();
        SqlConnection cnn;
        string connectionString = @"Data Source=HUANPV\SQLEXPRESS01;Initial Catalog=JewelryManagement;Integrated Security=True";
        public FormKhachHang()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                if (cnn == null) cnn = new SqlConnection(connectionString);

                string query = "SELECT * FROM TrangSuc ";
                SqlDataAdapter da = new SqlDataAdapter(query, cnn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSanPham.DataSource = dt;

                // Đổi tên cột cho đẹp
                if (dgvSanPham.Columns.Count > 0)
                {
                    dgvSanPham.Columns[0].HeaderText = "Mã Sản Phẩm";
                    dgvSanPham.Columns[1].HeaderText = "Tên Sản Phẩm";
                    dgvSanPham.Columns[2].HeaderText = "Giá";
                    dgvSanPham.Columns[3].HeaderText = "Số Lượng";
                    dgvSanPham.Columns[4].HeaderText = "Danh Mục";
                    dgvSanPham.Columns[5].HeaderText = "Phân Loại";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Thông báo");
            }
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

        private void đToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "Bạn đang đăng nhập vào tài khoản rồi, xin vui lòng thử lại sau",
            "Thông báo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            FormDoiMK f = new FormDoiMK(Session.Username);

            f.FormClosed += (s, args) => this.Show();

            f.ShowDialog();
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

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cnn == null) cnn = new SqlConnection(connectionString);

                string keyword = txtTimKiem.Text.Trim();

                string query = @"
                SELECT 
                    ts.MaTrangSuc,
                    ts.TenTrangSuc,
                    ts.Gia,
                    ts.SoLuong,
                    dm.TenDanhMuc,
                    cl.TenChatLieu
                FROM TrangSuc ts
                LEFT JOIN DanhMuc dm ON ts.MaDanhMuc = dm.MaDanhMuc
                LEFT JOIN ChatLieu cl ON ts.MaChatLieu = cl.MaChatLieu
                WHERE ts.TenTrangSuc LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(query, cnn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSanPham.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

                txtMaSP.Text = row.Cells[0].Value.ToString();
                txtTenSP.Text = row.Cells[1].Value.ToString();
                txtGia.Text = row.Cells[2].Value.ToString();
                txtSL.Text = row.Cells[3].Value.ToString();
                txtDanhMuc.Text = row.Cells[4].Value.ToString();
                txtPhanLoai.Text = row.Cells[5].Value.ToString();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadData();
        }

        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThemGH_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            string maSP = dgvSanPham.CurrentRow.Cells[0].Value.ToString();
            string tenSP = dgvSanPham.CurrentRow.Cells[1].Value.ToString();
            float gia = Convert.ToSingle(dgvSanPham.CurrentRow.Cells[2].Value);

            int soLuong = 1;
            if (!string.IsNullOrEmpty(txtSL.Text))
            {
                int.TryParse(txtSL.Text, out soLuong);
                if (soLuong <= 0) soLuong = 1;
            }

            // 🔥 kiểm tra trùng
            foreach (DataRow r in Cart.gioHang.Rows)
            {
                if (r["MaSP"].ToString() == maSP)
                {
                    r["SoLuongMua"] = Convert.ToInt32(r["SoLuongMua"]) + soLuong;

                    MessageBox.Show("Đã cập nhật số lượng!");

                    return;
                }
            }

            // thêm mới
            Cart.gioHang.Rows.Add(maSP, tenSP, gia, soLuong);

            MessageBox.Show("Đã thêm vào giỏ!");

        }

        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại (ví dụ hóa đơn)

            FormKhachHang fKH = new FormKhachHang();

            // Khi đóng FormAdmin → hiện lại form cũ
            fKH.FormClosed += (s, args) => this.Show();

            fKH.Show(); // Mở form admin
        }

        private void giỏHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            FormGioHang fGH = new FormGioHang();

            fGH.FormClosed += (s, args) => this.Show();

            fGH.Show();

        }
    }
}
