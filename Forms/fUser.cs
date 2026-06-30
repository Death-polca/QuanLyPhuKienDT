using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhuKienDT.DB;

namespace QuanLyPhuKienDT.Forms
{
    public class fUser : Form
    {
        private TextBox       txtPhone       = new TextBox();
        private TextBox       txtPassword    = new TextBox();
        private TextBox       txtConfirmPass = new TextBox();
        private TextBox       txtName        = new TextBox();
        private ComboBox      cboPosition    = new ComboBox();
        private DateTimePicker dtpBirth      = new DateTimePicker();
        private ComboBox      cboGender      = new ComboBox();
        private TextBox       txtAddress     = new TextBox();
        private Button        btnDangKy      = new Button();

        public fUser()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Đăng ký tài khoản - Phụ kiện Điện thoại";
            this.Size = new Size(430, 530);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "Đăng ký tài khoản";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(100, 15);
            this.Controls.Add(lblTitle);

            int y = 65, lx = 20, cx = 165, cw = 220;

            AddField("Số điện thoại", txtPhone, lx, cx, y, cw); y += 40;

            AddField("Mật khẩu", txtPassword, lx, cx, y, cw);
            txtPassword.PasswordChar = '●'; y += 20;

            Label hint = new Label();
            hint.Text = "* Mật khẩu từ 6 đến 8 ký tự";
            hint.ForeColor = Color.Red;
            hint.Font = new Font("Arial", 8);
            hint.Location = new Point(cx, y);
            hint.AutoSize = true;
            this.Controls.Add(hint); y += 22;

            AddField("Nhập lại mật khẩu", txtConfirmPass, lx, cx, y, cw);
            txtConfirmPass.PasswordChar = '●'; y += 40;

            AddField("Họ và tên", txtName, lx, cx, y, cw); y += 40;

            AddLabel("Chức vụ", lx, y);
            cboPosition.Location = new Point(cx, y - 3);
            cboPosition.Size = new Size(cw, 25);
            cboPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPosition.Items.AddRange(new object[] { "Manager", "Staff" });
            this.Controls.Add(cboPosition); y += 40;

            AddLabel("Ngày sinh", lx, y);
            dtpBirth.Location = new Point(cx, y - 3);
            dtpBirth.Size = new Size(cw, 25);
            dtpBirth.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpBirth); y += 40;

            AddLabel("Giới tính", lx, y);
            cboGender.Location = new Point(cx, y - 3);
            cboGender.Size = new Size(cw, 25);
            cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGender.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            this.Controls.Add(cboGender); y += 40;

            AddField("Địa chỉ", txtAddress, lx, cx, y, cw); y += 50;

            btnDangKy.Text = "Đăng ký";
            btnDangKy.Size = new Size(110, 32);
            btnDangKy.Location = new Point(cx + cw - 110, y);
            btnDangKy.BackColor = Color.SteelBlue;
            btnDangKy.ForeColor = Color.White;
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Click += BtnDangKy_Click;
            this.Controls.Add(btnDangKy);
        }

        private void AddLabel(string text, int x, int y)
        {
            var lbl = new Label { Text = text, Font = new Font("Arial", 10), Location = new Point(x, y), AutoSize = true };
            this.Controls.Add(lbl);
        }

        private void AddField(string labelText, TextBox txt, int lx, int cx, int y, int w)
        {
            AddLabel(labelText, lx, y);
            txt.Location = new Point(cx, y - 3);
            txt.Size = new Size(w, 25);
            txt.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txt);
        }

        private void BtnDangKy_Click(object? sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            string pass  = txtPassword.Text;
            string name  = txtName.Text.Trim();
            string pos   = cboPosition.SelectedItem?.ToString() ?? "Staff";
            string gen   = cboGender.SelectedItem?.ToString()  ?? "Nam";
            string addr  = txtAddress.Text.Trim();

            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pass.Length < 6 || pass.Length > 8)
            {
                MessageBox.Show("Mật khẩu phải từ 6 đến 8 ký tự!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pass != txtConfirmPass.Text)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Database.Execute(
                    @"INSERT INTO Users (U_Phone,U_Password,U_Name,Position,Birthdate,Gender,Address)
                      VALUES (@ph,@pw,@nm,@ps,@bd,@gn,@ad)",
                    cmd => {
                        cmd.Parameters.AddWithValue("@ph", phone);
                        cmd.Parameters.AddWithValue("@pw", pass);
                        cmd.Parameters.AddWithValue("@nm", name);
                        cmd.Parameters.AddWithValue("@ps", pos);
                        cmd.Parameters.AddWithValue("@bd", dtpBirth.Value.Date);
                        cmd.Parameters.AddWithValue("@gn", gen);
                        cmd.Parameters.AddWithValue("@ad", addr);
                    });

                MessageBox.Show("Đăng ký thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
