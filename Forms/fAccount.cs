using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhuKienDT.DB;
using QuanLyPhuKienDT.Models;

namespace QuanLyPhuKienDT.Forms
{
    public class fAccount : Form
    {
        private TextBox txtOldPass        = new TextBox();
        private TextBox txtNewPass        = new TextBox();
        private TextBox txtConfirmNewPass = new TextBox();

        public fAccount()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Thông tin tài khoản";
            this.Size = new Size(430, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            int y = 20, lx = 20, cx = 190, w = 200;

            AddReadonlyField("Số điện thoại", AppState.LoggedInPhone ?? "", y, lx, cx, w); y += 55;
            AddTxtField("Mật khẩu hiện tại", txtOldPass, y, lx, cx, w); y += 55;
            AddTxtField("Mật khẩu mới", txtNewPass, y, lx, cx, w); y += 55;
            AddTxtField("Nhập lại mật khẩu mới", txtConfirmNewPass, y, lx, cx, w); y += 30;

            txtOldPass.PasswordChar        = '●';
            txtNewPass.PasswordChar        = '●';
            txtConfirmNewPass.PasswordChar = '●';

            Label hint = new Label();
            hint.Text = "* Mật khẩu từ 6 đến 8 ký tự";
            hint.ForeColor = Color.Red;
            hint.Font = new Font("Arial", 8);
            hint.Location = new Point(cx, y);
            hint.AutoSize = true;
            this.Controls.Add(hint); y += 25;

            Button btnCapNhat = new Button();
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.Size = new Size(95, 30);
            btnCapNhat.Location = new Point(220, y);
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Click += BtnCapNhat_Click;
            this.Controls.Add(btnCapNhat);

            Button btnThoat = new Button();
            btnThoat.Text = "Thoát";
            btnThoat.Size = new Size(80, 30);
            btnThoat.Location = new Point(325, y);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Click += (s, e) => this.Close();
            this.Controls.Add(btnThoat);
        }

        private void AddReadonlyField(string label, string value, int y, int lx, int cx, int w)
        {
            Panel pnl = MakePanel(y, lx);
            Label lbl = new Label { Text = label, Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(10, 12), AutoSize = true };
            TextBox txt = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Arial", 10), Location = new Point(cx - lx + 10, 12), Size = new Size(w, 22), Text = value, ReadOnly = true };
            pnl.Controls.Add(lbl); pnl.Controls.Add(txt);
            this.Controls.Add(pnl);
        }

        private void AddTxtField(string label, TextBox txt, int y, int lx, int cx, int w)
        {
            Panel pnl = MakePanel(y, lx);
            Label lbl = new Label { Text = label, Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(10, 12), AutoSize = true };
            txt.BorderStyle = BorderStyle.None;
            txt.Font = new Font("Arial", 10);
            txt.Location = new Point(cx - lx + 10, 12);
            txt.Size = new Size(w, 22);
            pnl.Controls.Add(lbl); pnl.Controls.Add(txt);
            this.Controls.Add(pnl);
        }

        private Panel MakePanel(int y, int lx)
        {
            return new Panel { BorderStyle = BorderStyle.FixedSingle, Size = new Size(385, 42), Location = new Point(lx, y), BackColor = Color.WhiteSmoke };
        }

        private void BtnCapNhat_Click(object? sender, EventArgs e)
        {
            string oldPass = txtOldPass.Text;
            string newPass = txtNewPass.Text;

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Vui lòng điền đầy đủ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Xác minh mật khẩu cũ
                var res = Database.Scalar(
                    "SELECT COUNT(1) FROM Users WHERE U_Phone=@p AND U_Password=@pw",
                    cmd => { cmd.Parameters.AddWithValue("@p", AppState.LoggedInPhone!); cmd.Parameters.AddWithValue("@pw", oldPass); });
                if ((int)(res ?? 0) == 0)
                {
                    MessageBox.Show("Mật khẩu hiện tại không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (newPass.Length < 6 || newPass.Length > 8)
                {
                    MessageBox.Show("Mật khẩu mới phải từ 6 đến 8 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (newPass != txtConfirmNewPass.Text)
                {
                    MessageBox.Show("Mật khẩu mới nhập lại không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Database.Execute(
                    "UPDATE Users SET U_Password=@pw WHERE U_Phone=@p",
                    cmd => { cmd.Parameters.AddWithValue("@pw", newPass); cmd.Parameters.AddWithValue("@p", AppState.LoggedInPhone!); });

                MessageBox.Show("Cập nhật mật khẩu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
