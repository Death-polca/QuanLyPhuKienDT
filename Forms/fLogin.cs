using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhuKienDT.DB;
using QuanLyPhuKienDT.Models;
using Microsoft.Data.SqlClient;

namespace QuanLyPhuKienDT.Forms
{
    public class fLogin : Form
    {
        private TextBox txtPhone    = new TextBox();
        private TextBox txtPassword = new TextBox();
        private Button  btnDangKy   = new Button();
        private Button  btnDangNhap = new Button();
        private Label   lblTitle    = new Label();
        private Panel   pnlPhone    = new Panel();
        private Panel   pnlPass     = new Panel();

        public fLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Đăng Nhập - Quản lý Phụ kiện Điện thoại";
            this.Size = new Size(480, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            lblTitle.Text = "Đăng Nhập";
            lblTitle.Font = new Font("Arial", 22, FontStyle.Bold);
            lblTitle.ForeColor = Color.DodgerBlue;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(155, 20);
            this.Controls.Add(lblTitle);

            // Phone panel
            pnlPhone.BorderStyle = BorderStyle.FixedSingle;
            pnlPhone.Size = new Size(390, 45);
            pnlPhone.Location = new Point(40, 80);
            pnlPhone.BackColor = Color.White;
            this.Controls.Add(pnlPhone);

            Label lblPhone = new Label();
            lblPhone.Text = "Số điện thoại";
            lblPhone.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPhone.Location = new Point(10, 12);
            lblPhone.AutoSize = true;
            pnlPhone.Controls.Add(lblPhone);

            txtPhone.BorderStyle = BorderStyle.None;
            txtPhone.Font = new Font("Arial", 10);
            txtPhone.Location = new Point(160, 13);
            txtPhone.Size = new Size(215, 22);
            txtPhone.ForeColor = Color.Blue;
            pnlPhone.Controls.Add(txtPhone);

            // Password panel
            pnlPass.BorderStyle = BorderStyle.FixedSingle;
            pnlPass.Size = new Size(390, 45);
            pnlPass.Location = new Point(40, 145);
            pnlPass.BackColor = Color.White;
            this.Controls.Add(pnlPass);

            Label lblPass = new Label();
            lblPass.Text = "Mật khẩu";
            lblPass.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPass.Location = new Point(10, 12);
            lblPass.AutoSize = true;
            pnlPass.Controls.Add(lblPass);

            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Arial", 10);
            txtPassword.Location = new Point(160, 13);
            txtPassword.Size = new Size(215, 22);
            txtPassword.PasswordChar = '●';
            pnlPass.Controls.Add(txtPassword);

            // Buttons
            btnDangKy.Text = "Đăng ký";
            btnDangKy.Size = new Size(120, 38);
            btnDangKy.Location = new Point(60, 220);
            btnDangKy.Font = new Font("Arial", 11);
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.FlatAppearance.BorderColor = Color.DodgerBlue;
            btnDangKy.BackColor = Color.White;
            btnDangKy.Click += BtnDangKy_Click;
            this.Controls.Add(btnDangKy);

            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.Size = new Size(120, 38);
            btnDangNhap.Location = new Point(260, 220);
            btnDangNhap.Font = new Font("Arial", 11);
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.FlatAppearance.BorderColor = Color.Gray;
            btnDangNhap.BackColor = Color.White;
            btnDangNhap.Click += BtnDangNhap_Click;
            this.Controls.Add(btnDangNhap);

            this.AcceptButton = btnDangNhap;
        }

        private void BtnDangKy_Click(object? sender, EventArgs e)
        {
            new fUser().ShowDialog();
        }

        private void BtnDangNhap_Click(object? sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            string pass  = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var users = Database.Query(
                    "SELECT U_Phone, Position FROM Users WHERE U_Phone=@p AND U_Password=@pw",
                    r => new { Phone = r.GetString(0), Position = r.GetString(1) },
                    cmd => {
                        cmd.Parameters.AddWithValue("@p",  phone);
                        cmd.Parameters.AddWithValue("@pw", pass);
                    });

                if (users.Count > 0)
                {
                    AppState.LoggedInPhone    = users[0].Phone;
                    AppState.LoggedInPosition = users[0].Position;
                    fMain main = new fMain();
                    main.Show();
                    this.Hide();
                    main.FormClosed += (s, args) => this.Close();
                }
                else
                {
                    MessageBox.Show("Sai số điện thoại hoặc mật khẩu!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
