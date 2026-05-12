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

namespace DoAn1
{
    public partial class FormAdmin : Form
    {
        string user;

        public FormAdmin(string username)
        {
            InitializeComponent();
            this.user = username;
        }

        // Khai báo biến toàn cục
        SqlConnection cnn;
        string connectionString = @"Data Source=HUANPV\SQLEXPRESS01;Initial Catalog=JewelryManagement;Integrated Security=True";

        public FormAdmin()
        {
            InitializeComponent();
        }

        // Hàm tải dữ liệu - Sửa lỗi khởi tạo cnn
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


        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void danhMụcSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cnn.State == ConnectionState.Closed) cnn.Open();

                string query = @"INSERT INTO TrangSuc 
                (TenTrangSuc, Gia, SoLuong, MaDanhMuc, MaChatLieu) 
                VALUES (@ten, @gia, @sl, @madm, @macl)";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ten", txtTenSP.Text);
                cmd.Parameters.AddWithValue("@gia", decimal.Parse(txtGia.Text));
                cmd.Parameters.AddWithValue("@sl", int.Parse(txtSL.Text));
                cmd.Parameters.AddWithValue("@madm", int.Parse(txtDanhMuc.Text));
                cmd.Parameters.AddWithValue("@macl", int.Parse(txtPhanLoai.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
            finally
            {
                cnn.Close();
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

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (cnn.State == ConnectionState.Closed) cnn.Open();

                string query = @"UPDATE TrangSuc 
                SET TenTrangSuc=@ten, Gia=@gia, SoLuong=@sl, 
                    MaDanhMuc=@madm, MaChatLieu=@macl
                WHERE MaTrangSuc=@ma";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaSP.Text));
                cmd.Parameters.AddWithValue("@ten", txtTenSP.Text);
                cmd.Parameters.AddWithValue("@gia", decimal.Parse(txtGia.Text));
                cmd.Parameters.AddWithValue("@sl", int.Parse(txtSL.Text));
                cmd.Parameters.AddWithValue("@madm", int.Parse(txtDanhMuc.Text));
                cmd.Parameters.AddWithValue("@macl", int.Parse(txtPhanLoai.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Sửa thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
            finally
            {
                cnn.Close();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (cnn.State == ConnectionState.Closed) cnn.Open();

                DialogResult rs = MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo);

                if (rs == DialogResult.Yes)
                {
                    string query = "DELETE FROM TrangSuc WHERE MaTrangSuc=@ma";

                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaSP.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
            finally
            {
                cnn.Close();
            }
        }

        private void thoátToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn có muốn đăng xuất không?",
                                     "Xác nhận",
                                     MessageBoxButtons.YesNo);

            if (rs == DialogResult.Yes)
            {
                this.Close(); // chỉ đóng FormAdmin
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

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadData();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void sảnPhẩmToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại (ví dụ hóa đơn)

            FormAdmin fAdmin = new FormAdmin();

            // Khi đóng FormAdmin → hiện lại form cũ
            fAdmin.FormClosed += (s, args) => this.Show();

            fAdmin.Show(); // Mở form admin
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form admin

            FormQLKH fKH = new FormQLKH();
            fKH.ShowDialog(); // mở form khách hàng

            this.Show(); // hiện lại admin khi form KH đóng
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
            "- Thêm / Sửa / Xóa sản phẩm\n" +
            "- Tìm kiếm sản phẩm theo tên\n\n" +

            "👤 3. Quản lý khách hàng:\n" +
            "- Thêm khách hàng mới\n" +
            "- Cập nhật thông tin khách hàng\n\n" +

            "🧾 4. Tạo hóa đơn:\n" +
            "- Chọn khách hàng\n" +
            "- Chọn sản phẩm và nhập số lượng\n" +
            "- Nhấn 'Thêm' để thêm vào hóa đơn\n" +
            "- Nhấn 'Thanh toán' để lưu hóa đơn\n\n" +

            "⚙️ 5. Chức năng khác:\n" +
            "- Làm mới dữ liệu\n" +
            "- Đăng xuất khỏi hệ thống\n\n" +

            "👉 Lưu ý:\n" +
            "- Nhập đúng định dạng số\n" +
            "- Không để trống thông tin quan trọng";

            MessageBox.Show(huongDan, "Hướng dẫn sử dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        

        private void thoátToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            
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

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "Bạn đang đăng nhập vào tài khoản rồi, xin vui lòng thử lại sau",
            "Thông báo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information );
        }

        private void trợGíupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            FormDoiMK f = new FormDoiMK(Session.Username);

            f.FormClosed += (s, args) => this.Show();

            f.ShowDialog();
        }

        private void doanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // 🔥 Ẩn form admin

            FormBaoCao f = new FormBaoCao();

            // 🔥 Khi đóng FormBaoCao → hiện lại Admin
            f.FormClosed += (s, args) => this.Show();

            f.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
    }
}
