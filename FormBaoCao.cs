using DoAn1.Reports;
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
    public partial class FormBaoCao : Form
    {
        string connectionString = @"Data Source=.;Initial Catalog=JewelryManagement;Integrated Security=True";
        public FormBaoCao()
        {
            InitializeComponent();
        }

        void LoadBaoCao()
        {
            using (SqlConnection cnn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM HoaDon";

                SqlDataAdapter da = new SqlDataAdapter(sql, cnn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBaoCao.DataSource = dt;

                // 🔥 tính tổng
                decimal tong = 0;
                foreach (DataRow r in dt.Rows)
                {
                    tong += Convert.ToDecimal(r["TongTien"]);
                }

                lblTongDoanhThu.Text = tong.ToString("N0") + " VNĐ";
            }
        }
        private void FormBaoCao_Load(object sender, EventArgs e)
        {

            LoadBaoCao();
            HienThiTongDoanhThu();

            dgvBaoCao.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
            dgvBaoCao.Columns["NgayLap"].HeaderText = "Ngày lập";
            dgvBaoCao.Columns["TongTien"].HeaderText = "Tổng tiền";

            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.ReadOnly = true;
        }
        public void HienThiTongDoanhThu()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT SUM(TongTien) FROM HoaDon";

                SqlCommand cmd = new SqlCommand(sql, conn);

                object kq = cmd.ExecuteScalar();

                decimal tong = 0;

                if (kq != DBNull.Value)
                {
                    tong = Convert.ToDecimal(kq);
                }

                lblTongDoanhThu.Text = tong.ToString("N0") + " VNĐ";
            }
        }
        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            this.Hide();

            FormReport f = new FormReport();

            f.FormClosed += (s, args) => this.Show();

            f.Show();
        }

        private void btnTruoc_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
