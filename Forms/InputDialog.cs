using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyPhuKienDT.Forms
{
    public class InputDialog : Form
    {
        private TextBox txtInput = new TextBox();
        public string InputValue => txtInput.Text.Trim();

        public InputDialog(string prompt, string title)
        {
            this.Text = title;
            this.Size = new Size(360, 155);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            Label lbl = new Label();
            lbl.Text = prompt;
            lbl.Location = new Point(12, 16);
            lbl.Size = new Size(325, 20);
            this.Controls.Add(lbl);

            txtInput.Location = new Point(12, 42);
            txtInput.Size = new Size(325, 25);
            this.Controls.Add(txtInput);

            Button btnOK = new Button();
            btnOK.Text = "OK";
            btnOK.Location = new Point(165, 78);
            btnOK.Size = new Size(80, 28);
            btnOK.DialogResult = DialogResult.OK;
            btnOK.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnOK);

            Button btnCancel = new Button();
            btnCancel.Text = "Hủy";
            btnCancel.Location = new Point(255, 78);
            btnCancel.Size = new Size(80, 28);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}
