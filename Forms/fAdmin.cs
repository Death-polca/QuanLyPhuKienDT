using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhuKienDT.DB;
using QuanLyPhuKienDT.Models;
using Microsoft.Data.SqlClient;

namespace QuanLyPhuKienDT.Forms
{
    public class fAdmin : Form
    {
        private TabControl tabAdmin = new TabControl();
        private string currentPosition;
        public fAdmin(string position)
        {
            currentPosition = position;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin - Quản lý Phụ kiện Điện thoại";
            this.Size = new Size(960, 570);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            MenuStrip menu = new MenuStrip();
            menu.BackColor = Color.WhiteSmoke;

            tabAdmin.Location = new Point(0, 28);
            tabAdmin.Size = new Size(950, 505);
            tabAdmin.Appearance = TabAppearance.FlatButtons;
            tabAdmin.ItemSize = new Size(0, 1);
            this.Controls.Add(tabAdmin);

            // 3 tab Staff được xem
            ToolStripMenuItem mnuKH = new ToolStripMenuItem("Quản lý khách hàng");
            ToolStripMenuItem mnuSP = new ToolStripMenuItem("Quản lý sản phẩm");
            ToolStripMenuItem mnuLoai = new ToolStripMenuItem("Quản lý loại sản phẩm");

            tabAdmin.TabPages.Add(BuildKhachHangTab());   // index 0
            tabAdmin.TabPages.Add(BuildSanPhamTab());      // index 1
            tabAdmin.TabPages.Add(BuildLoaiSanPhamTab());  // index 2

            mnuKH.Click += (s, e) => tabAdmin.SelectedIndex = 0;
            mnuSP.Click += (s, e) => tabAdmin.SelectedIndex = 1;
            mnuLoai.Click += (s, e) => tabAdmin.SelectedIndex = 2;

            menu.Items.AddRange(new ToolStripItem[] { mnuKH, mnuSP, mnuLoai });

            // Chỉ Manager mới thấy thêm 2 tab
            if (currentPosition == "Manager")
            {
                ToolStripMenuItem mnuNV = new ToolStripMenuItem("Quản lý nhân viên");
                ToolStripMenuItem mnuDT = new ToolStripMenuItem("Doanh Thu");

                tabAdmin.TabPages.Add(BuildNhanVienTab());  // index 3
                tabAdmin.TabPages.Add(BuildDoanhThuTab());  // index 4

                mnuNV.Click += (s, e) => tabAdmin.SelectedIndex = 3;
                mnuDT.Click += (s, e) => tabAdmin.SelectedIndex = 4;

                menu.Items.AddRange(new ToolStripItem[] { mnuNV, mnuDT });
            }

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);
        }

        // ================================================================
        // TAB NHÂN VIÊN
        // ================================================================
        private TabPage BuildNhanVienTab()
        {
            TabPage page = new TabPage("Nhân viên");
            page.BackColor = Color.White;

            AddTitle(page, "Quản lý nhân viên", 270, 10);

            DataGridView dgv = MakeDgv(page, 10, 45, 580, 390);
            dgv.Columns.Add("Phone", "Số ĐT");
            dgv.Columns.Add("Name",  "Họ và tên");
            dgv.Columns.Add("Pos",   "Chức vụ");
            dgv.Columns.Add("Birth", "Ngày sinh");
            dgv.Columns.Add("Gen",   "Giới tính");
            dgv.Columns.Add("Addr",  "Địa chỉ");

            // Form bên phải
            int rx = 610, ry = 45, rw = 300;
            TextBox txtSDT   = new TextBox(); txtSDT.ReadOnly = true;
            TextBox txtTen   = new TextBox();
            TextBox txtMK    = new TextBox();
            ComboBox cboCV   = new ComboBox(); cboCV.Items.AddRange(new object[] { "Manager", "Staff" }); cboCV.DropDownStyle = ComboBoxStyle.DropDownList;
            DateTimePicker dtp = new DateTimePicker(); dtp.Format = DateTimePickerFormat.Short;
            ComboBox cboGen  = new ComboBox(); cboGen.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" }); cboGen.DropDownStyle = ComboBoxStyle.DropDownList;
            TextBox txtAddr  = new TextBox();

            AddRL(page, "Số ĐT",       rx, ry); AddRT(page, txtSDT,  rx + 100, ry, rw - 100); ry += 38;
            AddRL(page, "Họ và tên",   rx, ry); AddRT(page, txtTen,  rx + 100, ry, rw - 100); ry += 38;
            AddRL(page, "Mật khẩu",    rx, ry); AddRT(page, txtMK,   rx + 100, ry, rw - 100); txtMK.PasswordChar = '●'; ry += 38;
            AddRL(page, "Chức vụ",     rx, ry); cboCV.Location = new Point(rx + 100, ry - 3); cboCV.Size = new Size(rw - 100, 25); page.Controls.Add(cboCV); ry += 38;
            AddRL(page, "Ngày sinh",   rx, ry); dtp.Location = new Point(rx + 100, ry - 3); dtp.Size = new Size(rw - 100, 25); page.Controls.Add(dtp); ry += 38;
            AddRL(page, "Giới tính",   rx, ry); cboGen.Location = new Point(rx + 100, ry - 3); cboGen.Size = new Size(rw - 100, 25); page.Controls.Add(cboGen); ry += 38;
            AddRL(page, "Địa chỉ",     rx, ry); AddRT(page, txtAddr, rx + 100, ry, rw - 100); ry += 50;

            var btnThem = MakeBtn("Thêm",  Color.SeaGreen,  new Point(rx, ry));
            var btnXoa  = MakeBtn("Xóa",   Color.Crimson,   new Point(rx + 85, ry));
            var btnSua  = MakeBtn("Sửa",   Color.SteelBlue, new Point(rx + 165, ry));
            page.Controls.AddRange(new Control[] { btnThem, btnXoa, btnSua });

            Action load = () => {
                dgv.Rows.Clear();
                try
                {
                    var users = Database.Query(
                        "SELECT U_Phone, U_Name, Position, Birthdate, Gender, Address FROM Users ORDER BY U_Name",
                        r => new {
                            Ph = r.GetString(0), Nm = r.GetString(1), Pos = r.GetString(2),
                            Bd = r.GetDateTime(3), Gn = r.GetString(4), Ad = r.GetString(5) });
                    foreach (var u in users)
                        dgv.Rows.Add(u.Ph, u.Nm, u.Pos, u.Bd.ToString("dd/MM/yyyy"), u.Gn, u.Ad);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi tải nhân viên:\n" + ex.Message); }
            };
            load();

            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count == 0) return;
                var row = dgv.SelectedRows[0];
                txtSDT.Text  = row.Cells[0].Value?.ToString();
                txtTen.Text  = row.Cells[1].Value?.ToString();
                txtMK.Text   = "";   // không hiển thị mật khẩu
                cboCV.SelectedItem = row.Cells[2].Value?.ToString();
                if (DateTime.TryParse(row.Cells[3].Value?.ToString(), out DateTime bd)) dtp.Value = bd;
                cboGen.SelectedItem = row.Cells[4].Value?.ToString();
                txtAddr.Text = row.Cells[5].Value?.ToString();
            };

            btnThem.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSDT.Text) || string.IsNullOrWhiteSpace(txtMK.Text)) {
                    MessageBox.Show("Cần nhập số ĐT và mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                try {
                    Database.Execute(
                        @"INSERT INTO Users (U_Phone,U_Password,U_Name,Position,Birthdate,Gender,Address)
                          VALUES (@ph,@pw,@nm,@ps,@bd,@gn,@ad)",
                        cmd => {
                            cmd.Parameters.AddWithValue("@ph", txtSDT.Text.Trim());
                            cmd.Parameters.AddWithValue("@pw", txtMK.Text);
                            cmd.Parameters.AddWithValue("@nm", txtTen.Text.Trim());
                            cmd.Parameters.AddWithValue("@ps", cboCV.SelectedItem?.ToString() ?? "Staff");
                            cmd.Parameters.AddWithValue("@bd", dtp.Value.Date);
                            cmd.Parameters.AddWithValue("@gn", cboGen.SelectedItem?.ToString() ?? "Nam");
                            cmd.Parameters.AddWithValue("@ad", txtAddr.Text.Trim());
                        });
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            btnXoa.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtSDT.Text)) return;
                if (txtSDT.Text == AppState.LoggedInPhone) {
                    MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (MessageBox.Show("Xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                try {
                    Database.Execute("EXEC PROC_DeleteUser @p",
                        cmd => cmd.Parameters.AddWithValue("@p", txtSDT.Text));
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            btnSua.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtSDT.Text)) return;
                try {
                    string sql = @"UPDATE Users SET U_Name=@nm, Position=@ps, Birthdate=@bd, Gender=@gn, Address=@ad" +
                                 (string.IsNullOrEmpty(txtMK.Text) ? "" : ", U_Password=@pw") +
                                 " WHERE U_Phone=@ph";
                    Database.Execute(sql, cmd => {
                        cmd.Parameters.AddWithValue("@nm", txtTen.Text.Trim());
                        cmd.Parameters.AddWithValue("@ps", cboCV.SelectedItem?.ToString() ?? "Staff");
                        cmd.Parameters.AddWithValue("@bd", dtp.Value.Date);
                        cmd.Parameters.AddWithValue("@gn", cboGen.SelectedItem?.ToString() ?? "Nam");
                        cmd.Parameters.AddWithValue("@ad", txtAddr.Text.Trim());
                        cmd.Parameters.AddWithValue("@ph", txtSDT.Text.Trim());
                        if (!string.IsNullOrEmpty(txtMK.Text)) cmd.Parameters.AddWithValue("@pw", txtMK.Text);
                    });
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            if (AppState.LoggedInPosition != "Manager")
            {
                btnThem.Enabled = false;
                btnXoa.Enabled = false;
                btnSua.Enabled = false;
            }

            return page;
        }

        // ================================================================
        // TAB KHÁCH HÀNG
        // ================================================================
        private TabPage BuildKhachHangTab()
        {
            TabPage page = new TabPage("Khách hàng");
            page.BackColor = Color.White;

            AddTitle(page, "Quản lý khách hàng", 280, 10);

            DataGridView dgv = MakeDgv(page, 10, 45, 540, 390);
            dgv.Columns.Add("Phone", "Số ĐT");
            dgv.Columns.Add("Name",  "Họ và tên");
            dgv.Columns.Add("Point", "Điểm tích lũy");

            int rx = 580, ry = 50, rw = 320;
            TextBox txtSDT  = new TextBox();
            TextBox txtTen  = new TextBox();
            TextBox txtDiem = new TextBox();

            AddRL(page, "Số ĐT",      rx, ry); AddRT(page, txtSDT,  rx + 80, ry, rw - 80); ry += 42;
            AddRL(page, "Họ và tên",  rx, ry); AddRT(page, txtTen,  rx + 80, ry, rw - 80); ry += 42;
            AddRL(page, "Điểm",       rx, ry); AddRT(page, txtDiem, rx + 80, ry, rw - 80); ry += 60;

            var btnThem = MakeBtn("Thêm",  Color.SeaGreen,  new Point(rx, ry));
            var btnXoa  = MakeBtn("Xóa",   Color.Crimson,   new Point(rx + 85, ry));
            var btnSua  = MakeBtn("Sửa",   Color.SteelBlue, new Point(rx + 165, ry));
            page.Controls.AddRange(new Control[] { btnThem, btnXoa, btnSua });

            Action load = () => {
                dgv.Rows.Clear();
                try {
                    var list = Database.Query("SELECT Cu_Phone, Cu_Name, Point FROM Customer ORDER BY Cu_Name",
                        r => new { Ph = r.GetString(0), Nm = r.GetString(1), Pt = r.GetInt32(2) });
                    foreach (var c in list) dgv.Rows.Add(c.Ph, c.Nm, c.Pt.ToString("N0"));
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };
            load();

            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count == 0) return;
                var row = dgv.SelectedRows[0];
                txtSDT.Text  = row.Cells[0].Value?.ToString();
                txtTen.Text  = row.Cells[1].Value?.ToString();
                txtDiem.Text = row.Cells[2].Value?.ToString()?.Replace(",", "");
            };

            btnThem.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSDT.Text)) return;
                try {
                    Database.Execute("INSERT INTO Customer (Cu_Phone,Cu_Name,Point) VALUES (@p,@n,@pt)",
                        cmd => {
                            cmd.Parameters.AddWithValue("@p",  txtSDT.Text.Trim());
                            cmd.Parameters.AddWithValue("@n",  txtTen.Text.Trim());
                            cmd.Parameters.AddWithValue("@pt", int.TryParse(txtDiem.Text, out int pt) ? pt : 0);
                        });
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            btnXoa.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtSDT.Text)) return;
                if (MessageBox.Show("Xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                try {
                    Database.Execute("DELETE FROM Customer WHERE Cu_Phone=@p",
                        cmd => cmd.Parameters.AddWithValue("@p", txtSDT.Text));
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            btnSua.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtSDT.Text)) return;
                try {
                    Database.Execute("UPDATE Customer SET Cu_Name=@n, Point=@pt WHERE Cu_Phone=@p",
                        cmd => {
                            cmd.Parameters.AddWithValue("@n",  txtTen.Text.Trim());
                            cmd.Parameters.AddWithValue("@pt", int.TryParse(txtDiem.Text, out int pt) ? pt : 0);
                            cmd.Parameters.AddWithValue("@p",  txtSDT.Text);
                        });
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            return page;
        }

        // ================================================================
        // TAB SẢN PHẨM  (có Brand + Stock)
        // ================================================================
        private TabPage BuildSanPhamTab()
        {
            TabPage page = new TabPage("Sản phẩm");
            page.BackColor = Color.White;

            AddTitle(page, "Quản lý sản phẩm", 220, 10);

            DataGridView dgv = MakeDgv(page, 10, 45, 540, 390);
            dgv.Columns.Add("ID",    "ID");
            dgv.Columns.Add("Name",  "Tên sản phẩm");
            dgv.Columns.Add("Brand", "Thương hiệu");
            dgv.Columns.Add("Cat",   "Loại");
            dgv.Columns.Add("Price", "Giá");
            dgv.Columns.Add("Stock", "Tồn kho");

            // Search
            TextBox  txtSearch = new TextBox { Location = new Point(560, 45), Size = new Size(200, 25) };
            Button   btnTim    = new Button  { Text = "Tìm", Location = new Point(770, 43), Size = new Size(55, 28), FlatStyle = FlatStyle.Flat, BackColor = Color.Khaki };
            page.Controls.Add(txtSearch); page.Controls.Add(btnTim);

            // Right form
            int rx = 560, ry = 80, rw = 350;
            TextBox    txtID    = new TextBox(); txtID.ReadOnly = true;
            TextBox    txtTen   = new TextBox();
            TextBox    txtBrand = new TextBox();
            ComboBox   cboLoai  = new ComboBox(); cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            NumericUpDown nudGia = new NumericUpDown(); nudGia.Maximum = 99999999; nudGia.Increment = 5000;
            NumericUpDown nudStock = new NumericUpDown(); nudStock.Maximum = 99999;

            // Load categories vào combo
            Action loadCats = () => {
                string cur = cboLoai.SelectedItem?.ToString() ?? "";
                cboLoai.Items.Clear();
                try {
                    var cats = Database.Query("SELECT Ca_Name FROM Category ORDER BY Ca_Name",
                        r => r.GetString(0));
                    foreach (var c in cats) cboLoai.Items.Add(c);
                    if (!string.IsNullOrEmpty(cur)) cboLoai.SelectedItem = cur;
                    else if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
                } catch { }
            };
            loadCats();

            AddRL(page, "ID",            rx, ry); AddRT(page, txtID,    rx + 115, ry, rw - 115); ry += 38;
            AddRL(page, "Tên sản phẩm",  rx, ry); AddRT(page, txtTen,   rx + 115, ry, rw - 115); ry += 38;
            AddRL(page, "Thương hiệu",   rx, ry); AddRT(page, txtBrand, rx + 115, ry, rw - 115); ry += 38;
            AddRL(page, "Loại",          rx, ry); cboLoai.Location = new Point(rx + 115, ry - 3); cboLoai.Size = new Size(rw - 115, 25); page.Controls.Add(cboLoai); ry += 38;
            AddRL(page, "Giá",           rx, ry); nudGia.Location   = new Point(rx + 115, ry - 3); nudGia.Size   = new Size(rw - 115, 25); page.Controls.Add(nudGia);   ry += 38;
            AddRL(page, "Tồn kho",       rx, ry); nudStock.Location = new Point(rx + 115, ry - 3); nudStock.Size = new Size(rw - 115, 25); page.Controls.Add(nudStock); ry += 50;

            var btnThem = MakeBtn("Thêm",  Color.SeaGreen,  new Point(rx, ry));
            var btnXoa  = MakeBtn("Xóa",   Color.Crimson,   new Point(rx + 85, ry));
            var btnSua  = MakeBtn("Sửa",   Color.SteelBlue, new Point(rx + 165, ry));
            page.Controls.AddRange(new Control[] { btnThem, btnXoa, btnSua });

            Action<string> load = (search) => {
                dgv.Rows.Clear();
                try {
                    string sql = @"SELECT p.Product_ID, p.Product_Name, p.Brand, c.Ca_Name, p.Price, p.Stock
                                   FROM Product p JOIN Category c ON p.Ca_ID=c.Ca_ID
                                   WHERE p.Product_Name LIKE @q OR p.Brand LIKE @q
                                   ORDER BY p.Product_Name";
                    var list = Database.Query(sql,
                        r => new { ID = r.GetInt32(0), Nm = r.GetString(1), Br = r.GetString(2), Ca = r.GetString(3), Pr = r.GetDecimal(4), St = r.GetInt32(5) },
                        cmd => cmd.Parameters.AddWithValue("@q", "%" + search + "%"));
                    foreach (var p in list)
                        dgv.Rows.Add(p.ID, p.Nm, p.Br, p.Ca, p.Pr.ToString("N0"), p.St);
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };
            load("");

            btnTim.Click += (s, e) => load(txtSearch.Text.Trim());

            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count == 0) return;
                var row = dgv.SelectedRows[0];
                txtID.Text    = row.Cells[0].Value?.ToString();
                txtTen.Text   = row.Cells[1].Value?.ToString();
                txtBrand.Text = row.Cells[2].Value?.ToString();
                cboLoai.SelectedItem = row.Cells[3].Value?.ToString();
                if (decimal.TryParse(row.Cells[4].Value?.ToString()?.Replace(",",""), out decimal pr)) nudGia.Value = pr;
                if (int.TryParse(row.Cells[5].Value?.ToString(), out int st)) nudStock.Value = st;
            };

            btnThem.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtTen.Text)) return;
                try
                {
                    var cat = Database.Query("SELECT Ca_ID FROM Category WHERE Ca_Name=@n",
                        r => r.GetInt32(0), cmd => cmd.Parameters.AddWithValue("@n", cboLoai.SelectedItem?.ToString() ?? ""));
                    if (cat.Count == 0) { MessageBox.Show("Chọn loại sản phẩm hợp lệ!"); return; }

                    Database.Execute(
                        "EXEC USP_InsertProduct @ci, @nm, @br, @pr, @st",
                        cmd => {
                            cmd.Parameters.AddWithValue("@ci", cat[0]);
                            cmd.Parameters.AddWithValue("@nm", txtTen.Text.Trim());
                            cmd.Parameters.AddWithValue("@br", txtBrand.Text.Trim());
                            cmd.Parameters.AddWithValue("@pr", nudGia.Value);
                            cmd.Parameters.AddWithValue("@st", (int)nudStock.Value);
                        });
                    load(txtSearch.Text.Trim());
                }
                catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            btnXoa.Click += (s, e) => {
                if (!int.TryParse(txtID.Text, out int id)) return;
                if (MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                try {
                    Database.Execute("DELETE FROM Product WHERE Product_ID=@id",
                        cmd => cmd.Parameters.AddWithValue("@id", id));
                    load("");
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            btnSua.Click += (s, e) => {
                if (!int.TryParse(txtID.Text, out int id)) return;
                try {
                    var cat = Database.Query("SELECT Ca_ID FROM Category WHERE Ca_Name=@n",
                        r => r.GetInt32(0), cmd => cmd.Parameters.AddWithValue("@n", cboLoai.SelectedItem?.ToString() ?? ""));
                    if (cat.Count == 0) { MessageBox.Show("Chọn loại sản phẩm hợp lệ!"); return; }
                    Database.Execute(
                        "UPDATE Product SET Product_Name=@nm, Brand=@br, Ca_ID=@ci, Price=@pr, Stock=@st WHERE Product_ID=@id",
                        cmd => {
                            cmd.Parameters.AddWithValue("@nm", txtTen.Text.Trim());
                            cmd.Parameters.AddWithValue("@br", txtBrand.Text.Trim());
                            cmd.Parameters.AddWithValue("@ci", cat[0]);
                            cmd.Parameters.AddWithValue("@pr", nudGia.Value);
                            cmd.Parameters.AddWithValue("@st", (int)nudStock.Value);
                            cmd.Parameters.AddWithValue("@id", id);
                        });
                    load(txtSearch.Text.Trim());
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            return page;
        }

        // ================================================================
        // TAB LOẠI SẢN PHẨM
        // ================================================================
        private TabPage BuildLoaiSanPhamTab()
        {
            TabPage page = new TabPage("Loại SP");
            page.BackColor = Color.White;

            AddTitle(page, "Quản lý loại sản phẩm", 260, 10);

            DataGridView dgv = MakeDgv(page, 10, 45, 450, 390);
            dgv.Columns.Add("ID",   "Ca_ID");
            dgv.Columns.Add("Name", "Tên loại");

            int rx = 490, ry = 50, rw = 300;
            TextBox txtID  = new TextBox(); txtID.ReadOnly = true;
            TextBox txtTen = new TextBox();

            AddRL(page, "ID",             rx, ry); AddRT(page, txtID,  rx + 110, ry, rw - 110); ry += 42;
            AddRL(page, "Tên loại SP",    rx, ry); AddRT(page, txtTen, rx + 110, ry, rw - 110); ry += 60;

            var btnThem = MakeBtn("Thêm",  Color.SeaGreen,  new Point(rx, ry));
            var btnXoa  = MakeBtn("Xóa",   Color.Crimson,   new Point(rx + 85, ry));
            var btnSua  = MakeBtn("Sửa",   Color.SteelBlue, new Point(rx + 165, ry));
            page.Controls.AddRange(new Control[] { btnThem, btnXoa, btnSua });

            Action load = () => {
                dgv.Rows.Clear();
                try {
                    var list = Database.Query("SELECT Ca_ID, Ca_Name FROM Category ORDER BY Ca_Name",
                        r => new { ID = r.GetInt32(0), Nm = r.GetString(1) });
                    foreach (var c in list) dgv.Rows.Add(c.ID, c.Nm);
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };
            load();

            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count == 0) return;
                txtID.Text  = dgv.SelectedRows[0].Cells[0].Value?.ToString();
                txtTen.Text = dgv.SelectedRows[0].Cells[1].Value?.ToString();
            };

            btnThem.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtTen.Text)) return;
                try {
                    Database.Execute("INSERT INTO Category (Ca_Name) VALUES (@n)",
                        cmd => cmd.Parameters.AddWithValue("@n", txtTen.Text.Trim()));
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            btnXoa.Click += (s, e) => {
                if (!int.TryParse(txtID.Text, out int id)) return;
                if (MessageBox.Show("Xóa loại sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                try {
                    Database.Execute("DELETE FROM Category WHERE Ca_ID=@id",
                        cmd => cmd.Parameters.AddWithValue("@id", id));
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi (còn sản phẩm thuộc loại này?):\n" + ex.Message); }
            };

            btnSua.Click += (s, e) => {
                if (!int.TryParse(txtID.Text, out int id) || string.IsNullOrWhiteSpace(txtTen.Text)) return;
                try {
                    Database.Execute("UPDATE Category SET Ca_Name=@n WHERE Ca_ID=@id",
                        cmd => { cmd.Parameters.AddWithValue("@n", txtTen.Text.Trim()); cmd.Parameters.AddWithValue("@id", id); });
                    load();
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };

            return page;
        }

        // ================================================================
        // TAB DOANH THU
        // ================================================================
        private TabPage BuildDoanhThuTab()
        {
            TabPage page = new TabPage("Doanh Thu");
            page.BackColor = Color.White;

            MenuStrip subMenu = new MenuStrip();
            subMenu.BackColor = Color.WhiteSmoke;
            subMenu.Location  = new Point(0, 0);
            var mnuHD   = new ToolStripMenuItem("Danh sách hóa đơn");
            var mnuDTSP = new ToolStripMenuItem("Doanh thu theo sản phẩm");
            subMenu.Items.AddRange(new ToolStripItem[] { mnuHD, mnuDTSP });
            page.Controls.Add(subMenu);

            Panel pHD   = new Panel { Location = new Point(0, 30), Size = new Size(940, 455), BackColor = Color.White };
            Panel pDTSP = new Panel { Location = new Point(0, 30), Size = new Size(940, 455), BackColor = Color.White, Visible = false };
            page.Controls.Add(pHD);
            page.Controls.Add(pDTSP);

            mnuHD.Click   += (s, e) => { pHD.Visible = true;  pDTSP.Visible = false; };
            mnuDTSP.Click += (s, e) => { pHD.Visible = false; pDTSP.Visible = true; };

            BuildHoaDonPanel(pHD);
            BuildDoanhThuSPPanel(pDTSP);

            return page;
        }

        private void BuildHoaDonPanel(Panel panel)
        {
            AddTitle(panel, "Danh sách hóa đơn", 280, 10);

            DataGridView dgv = MakeDgv(panel, 10, 48, 455, 380);
            dgv.Columns.Add("ID",     "Bill_ID");
            dgv.Columns.Add("CuPh",  "SĐT Khách");
            dgv.Columns.Add("UPh",   "Nhân viên");
            dgv.Columns.Add("Date",  "Ngày");
            dgv.Columns.Add("Total", "Tổng tiền");
            dgv.Columns.Add("Status","Trạng thái");

            // Filter
            Label lblF = new Label { Text = "Từ ngày", Location = new Point(480, 55), AutoSize = true }; panel.Controls.Add(lblF);
            DateTimePicker dtpFrom = new DateTimePicker { Location = new Point(545, 52), Size = new Size(180, 25) }; panel.Controls.Add(dtpFrom);
            Label lblT = new Label { Text = "Đến ngày", Location = new Point(480, 85), AutoSize = true }; panel.Controls.Add(lblT);
            DateTimePicker dtpTo   = new DateTimePicker { Location = new Point(545, 82), Size = new Size(180, 25) }; panel.Controls.Add(dtpTo);
            Button btnTK = new Button { Text = "Thống kê", Location = new Point(740, 52), Size = new Size(90, 55), BackColor = Color.LightSteelBlue, FlatStyle = FlatStyle.Flat }; panel.Controls.Add(btnTK);

            Label lblTD = new Label { Text = "Tổng doanh thu:", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(480, 122), AutoSize = true }; panel.Controls.Add(lblTD);
            Label lblTV = new Label { Text = "0 đ", Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.DarkGreen, Location = new Point(480, 142), AutoSize = true }; panel.Controls.Add(lblTV);

            Label lblIDHD = new Label { Text = "Bill_ID:", Location = new Point(480, 182), AutoSize = true }; panel.Controls.Add(lblIDHD);
            TextBox txtIDHD = new TextBox { Location = new Point(535, 179), Size = new Size(70, 25) }; panel.Controls.Add(txtIDHD);
            Button btnXem = new Button { Text = "Xem chi tiết", Location = new Point(615, 177), Size = new Size(100, 28), FlatStyle = FlatStyle.Flat }; panel.Controls.Add(btnXem);

            DataGridView dgvDet = MakeDgv(panel, 480, 218, 450, 210);
            dgvDet.Columns.Add("Nm",  "Tên sản phẩm");
            dgvDet.Columns.Add("Br",  "Thương hiệu");
            dgvDet.Columns.Add("Qty", "Số lượng");
            dgvDet.Columns.Add("Up",  "Đơn giá");
            dgvDet.Columns.Add("Rev", "Thành tiền");

            Action load = () => {
                dgv.Rows.Clear();
                decimal total = 0;
                try {
                    var bills = Database.Query(
                        @"SELECT Bill_ID, Cu_Phone, U_Phone, Bill_Date, Total, Status
                          FROM Bill WHERE Bill_Date >= @f AND Bill_Date < DATEADD(day,1,@t)
                          ORDER BY Bill_Date DESC",
                        r => new {
                            ID = r.GetInt32(0),
                            Cu = r.IsDBNull(1) ? "" : r.GetString(1),
                            U  = r.GetString(2),
                            Dt = r.GetDateTime(3),
                            To = r.GetDecimal(4),
                            St = r.GetString(5)
                        },
                        cmd => { cmd.Parameters.AddWithValue("@f", dtpFrom.Value.Date); cmd.Parameters.AddWithValue("@t", dtpTo.Value.Date); });
                    foreach (var b in bills) {
                        dgv.Rows.Add(b.ID, b.Cu, b.U, b.Dt.ToString("dd/MM/yyyy HH:mm"), b.To.ToString("N0"), b.St);
                        total += b.To;
                    }
                    lblTV.Text = $"{total:N0} đ";
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };
            load();

            btnTK.Click += (s, e) => load();

            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count == 0) return;
                txtIDHD.Text = dgv.SelectedRows[0].Cells[0].Value?.ToString();
            };

            btnXem.Click += (s, e) => {
                if (!int.TryParse(txtIDHD.Text, out int id)) return;
                dgvDet.Rows.Clear();
                try {
                    var dets = Database.Query(
                        @"SELECT p.Product_Name, p.Brand, bd.Quantity, bd.UnitPrice,
                                 bd.Quantity * bd.UnitPrice AS Revenue
                          FROM BillDetail bd JOIN Product p ON bd.Product_ID=p.Product_ID
                          WHERE bd.Bill_ID=@id",
                        r => new { Nm = r.GetString(0), Br = r.GetString(1), Qty = r.GetInt32(2), Up = r.GetDecimal(3), Rev = r.GetDecimal(4) },
                        cmd => cmd.Parameters.AddWithValue("@id", id));
                    foreach (var d in dets) dgvDet.Rows.Add(d.Nm, d.Br, d.Qty, d.Up.ToString("N0"), d.Rev.ToString("N0"));
                } catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };
        }

        private void BuildDoanhThuSPPanel(Panel panel)
        {
            AddTitle(panel, "Doanh thu theo sản phẩm", 240, 10);

            // Date filter
            Label lblF = new Label { Text = "Từ ngày", Location = new Point(10, 55), AutoSize = true }; panel.Controls.Add(lblF);
            DateTimePicker dtpFrom = new DateTimePicker { Location = new Point(80, 52), Size = new Size(155, 25) }; panel.Controls.Add(dtpFrom);
            Label lblT = new Label { Text = "Đến ngày", Location = new Point(250, 55), AutoSize = true }; panel.Controls.Add(lblT);
            DateTimePicker dtpTo = new DateTimePicker { Location = new Point(330, 52), Size = new Size(155, 25) }; panel.Controls.Add(dtpTo);
            Button btnTK = new Button { Text = "Thống kê", Location = new Point(500, 48), Size = new Size(90, 32), FlatStyle = FlatStyle.Flat, BackColor = Color.LightSteelBlue }; panel.Controls.Add(btnTK);

            DataGridView dgv = MakeDgv(panel, 10, 95, 910, 340);
            dgv.Columns.Add("ID",    "Product_ID");
            dgv.Columns.Add("Name",  "Tên sản phẩm");
            dgv.Columns.Add("Brand", "Thương hiệu");
            dgv.Columns.Add("Cat",   "Loại");
            dgv.Columns.Add("Qty",   "Tổng SL bán");
            dgv.Columns.Add("Rev",   "Tổng doanh thu");

            Action load = () => {
                dgv.Rows.Clear();
                try
                {
                    var list = Database.Query(
                        "SELECT * FROM dbo.UDF_ThongKe_DoanhThu_PhuKien() ORDER BY TotalRev DESC",
                        r => new {
                            ID = r.GetInt32(0),
                            Nm = r.GetString(1),
                            Br = r.GetString(2),
                            Ca = r.GetString(3),
                            Qty = r.GetInt32(4),
                            Rev = r.GetDecimal(5)
                        });
                    foreach (var p in list)
                        dgv.Rows.Add(p.ID, p.Nm, p.Br, p.Ca, p.Qty, p.Rev.ToString("N0"));
                }
                catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
            };
            load();
            btnTK.Click += (s, e) => load();
        }

        // ================================================================
        // HELPERS
        // ================================================================
        private void AddTitle(Control parent, string text, int x, int y)
        {
            var lbl = new Label { Text = text, Font = new Font("Arial", 15, FontStyle.Bold), AutoSize = true, Location = new Point(x, y) };
            parent.Controls.Add(lbl);
        }

        private DataGridView MakeDgv(Control parent, int x, int y, int w, int h)
        {
            var dgv = new DataGridView {
                Location = new Point(x, y), Size = new Size(w, h),
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            parent.Controls.Add(dgv);
            return dgv;
        }

        private void AddRL(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label { Text = text, Font = new Font("Arial", 9), Location = new Point(x, y), AutoSize = true });
        }

        private void AddRT(Control parent, TextBox txt, int x, int y, int w)
        {
            txt.Location = new Point(x, y - 3);
            txt.Size = new Size(w, 25);
            parent.Controls.Add(txt);
        }

        private Button MakeBtn(string text, Color color, Point loc)
        {
            return new Button {
                Text = text, Location = loc, Size = new Size(75, 29),
                BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
        }
    }
}
