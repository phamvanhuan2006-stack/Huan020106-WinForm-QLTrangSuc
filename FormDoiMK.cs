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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DoAn1
{
    public partial class FormDoiMK : Form
    {
        string connectionString = @"Data Source=HUANPV\SQLEXPRESS01;Initial Catalog=JewelryManagement;Integrated Security=True";
        string currentUser;
        public FormDoiMK(string username)
        {
            InitializeComponent();
            this.currentUser = username;

            // Tự động điền tài khoản và KHÓA ô này lại
            txtTaiKhoan.Text = username;
            txtTaiKhoan.ReadOnly = true; // Người dùng không thể sửa tên tài khoản
            txtTaiKhoan.BackColor = Color.LightGray; // Đổi màu để báo hiệu bị khóa

            CàiĐặtGiaoDiện();
        }

        private void CàiĐặtGiaoDiện()
        {
            txtMKCu.PasswordChar = '*';
            txtMKMoi.PasswordChar = '*';
            txtXacNhan.PasswordChar = '*';
        }

        private void FormDoiMK_Load(object sender, EventArgs e)
        {
           
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu và làm sạch khoảng trắng
            string currentUser = Session.Username;
            string oldPass = txtMKCu.Text.Trim();
            string newPass = txtMKMoi.Text.Trim();
            string confirm = txtXacNhan.Text.Trim();

            // 2. KIỂM TRA SESSION
            if (string.IsNullOrEmpty(currentUser))
            {
                MessageBox.Show("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!");
                return;
            }

            // 3. VALIDATE
            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu!");
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("Xác nhận mật khẩu mới không khớp!");
                return;
            }

            if (newPass.Length < 3)
            {
                MessageBox.Show("Mật khẩu mới phải bằng 3 ký tự!");
                return;
            }

            if (newPass.Length > 3)
            {
                MessageBox.Show("Mật khẩu mới phải bằng 3 ký tự!");
                return;
            }

            if (oldPass == newPass)
            {
                MessageBox.Show("Mật khẩu mới không được trùng mật khẩu cũ!");
                return;
            }

            // 4. SQL (DÙNG CHUNG CHO ADMIN + KHÁCH)
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE TaiKhoan 
                     SET MatKhau = @new 
                     WHERE TenDangNhap = @user AND MatKhau = @old";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@user", currentUser); // 🔥 CHỐT
                cmd.Parameters.AddWithValue("@old", oldPass);
                cmd.Parameters.AddWithValue("@new", newPass);

                try
                {
                    conn.Open();
                    int kq = cmd.ExecuteNonQuery();

                    if (kq > 0)
                    {
                        MessageBox.Show("Đổi mật khẩu thành công!",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                        // 🔥 XÓA SESSION
                        Session.Username = null;
                        Session.Role = null;

                        // 🔥 TÌM FORM ĐĂNG NHẬP
                        DangNhap fLogin = null;

                        foreach (Form frm in Application.OpenForms)
                        {
                            if (frm is DangNhap)
                            {
                                fLogin = (DangNhap)frm;
                                break;
                            }
                        }

                        // 🔥 NẾU CHƯA MỞ LOGIN
                        if (fLogin == null)
                        {
                            fLogin = new DangNhap();
                        }

                        // 🔥 XÓA TEXTBOX
                        fLogin.ResetTextBox();

                        // 🔥 HIỆN FORM LOGIN
                        fLogin.Show();
                        fLogin.BringToFront();

                        // Đóng tất cả form khác
                        foreach (Form frm in Application.OpenForms.Cast<Form>().ToList())
                        {
                            if (!(frm is DangNhap))
                                frm.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Mật khẩu cũ không chính xác!",
                            "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        txtMKCu.Focus();
                        txtMKCu.SelectAll();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
                }
            }
        }

        private void cbrHienMK_CheckedChanged(object sender, EventArgs e)
        {
            char mask = cbrHienMK.Checked ? '\0' : '*';
            txtMKCu.PasswordChar = mask;
            txtMKMoi.PasswordChar = mask;
            txtXacNhan.PasswordChar = mask;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
