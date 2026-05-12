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
    public partial class FormQLKH : Form
    {
        string user;

        public FormQLKH()
        {
            InitializeComponent();
        }

        SqlConnection cnn;
        string connectionString = @"Data Source=HUANPV\SQLEXPRESS01;Initial Catalog=JewelryManagement;Integrated Security=True";

        private void LoadData()
        {
            try
            {
                if (cnn == null) cnn = new SqlConnection(connectionString);

                string query = "SELECT * FROM KhachHang";

                SqlDataAdapter da = new SqlDataAdapter(query, cnn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvQLKH.DataSource = dt; // bạn có thể đổi tên dgv nếu muốn

                // Đổi tên cột
                if (dgvQLKH.Columns.Count > 0)
                {
                    dgvQLKH.Columns[0].HeaderText = "Mã KH";
                    dgvQLKH.Columns[1].HeaderText = "Tên Khách Hàng";
                    dgvQLKH.Columns[2].HeaderText = "Số Điện Thoại";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cnn.State == ConnectionState.Closed) cnn.Open();

                string query = @"INSERT INTO KhachHang 
                     (TenKH, SoDienThoai) 
                     VALUES (@ten, @sdt)";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ten", txtTenKH.Text);
                cmd.Parameters.AddWithValue("@sdt", txtSDT.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm khách hàng thành công!");
                LoadData(); // nhớ sửa LoadData cho KhachHang nếu cần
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

        private void dgvQLKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvQLKH.Rows[e.RowIndex];

                txtMaKH.Text = row.Cells[0].Value.ToString();
                txtTenKH.Text = row.Cells[1].Value.ToString();
                txtSDT.Text = row.Cells[2].Value.ToString();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (cnn == null)
                    cnn = new SqlConnection(connectionString);

                if (cnn.State == ConnectionState.Closed)
                    cnn.Open();

                string query = @"UPDATE KhachHang 
                         SET TenKH=@ten, SoDienThoai=@sdt
                         WHERE MaKH=@ma";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaKH.Text));
                cmd.Parameters.AddWithValue("@ten", txtTenKH.Text);
                cmd.Parameters.AddWithValue("@sdt", txtSDT.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Sửa khách hàng thành công!");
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
                if (cnn == null)
                    cnn = new SqlConnection(connectionString);

                if (cnn.State == ConnectionState.Closed)
                    cnn.Open();

                DialogResult rs = MessageBox.Show("Bạn có chắc muốn xóa khách hàng?",
                                                 "Xác nhận",
                                                 MessageBoxButtons.YesNo);

                if (rs == DialogResult.Yes)
                {
                    string query = "DELETE FROM KhachHang WHERE MaKH=@ma";

                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@ma", int.Parse(txtMaKH.Text));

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

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn có muốn đăng xuất không?",
                                     "Xác nhận",
                                     MessageBoxButtons.YesNo);

            if (rs == DialogResult.Yes)
            {
                this.Close(); // chỉ đóng FormAdmin
            }
        }

        private void FormQLKH_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cnn == null) cnn = new SqlConnection(connectionString);

                string keyword = textBox1.Text.Trim();

                string query = @"
                SELECT 
                    MaKH,
                    TenKH,
                    SoDienThoai
                FROM KhachHang
                WHERE TenKH LIKE @kw 
                OR SoDienThoai LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(query, cnn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvQLKH.DataSource = dt; // ⚠️ đổi đúng DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            LoadData();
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

        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is FormAdmin)
                {
                    f.BringToFront(); // đưa form lên trước
                    this.Hide();      // ẩn form hiện tại
                    return;
                }
            }
        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?",
                "Xác nhận",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DangNhap f = new DangNhap();
                f.Show();   // mở form đăng nhập

                this.Close(); // đóng form khách hàng (QUAN TRỌNG)
            }
        }

        private void trợGiúpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form admin

            FormDoiMK fDoiMK = new FormDoiMK(this.user);
            fDoiMK.ShowDialog();

            this.Show();
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            FormQLKH fQLKH = new FormQLKH();
            fQLKH.ShowDialog(); 
            
            this.Show();
        }
    }
}
