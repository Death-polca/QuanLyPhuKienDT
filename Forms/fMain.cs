using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhuKienDT.DB;
using QuanLyPhuKienDT.Models;
using Microsoft.Data.SqlClient;

namespace QuanLyPhuKienDT.Forms
{
    public class fMain : Form
    {
        private TextBox        txtCuPhone      = new TextBox();
        private Button         btnXacNhan      = new Button();
        private Button         btnThemKhach    = new Button();
        private ComboBox       cboCategory     = new ComboBox();
        private ComboBox       cboProduct      = new ComboBox();
        private NumericUpDown  nudQty          = new NumericUpDown();
        private Button         btnThem         = new Button();
        private Button         btnXoaSP        = new Button();
        private DataGridView   dgvCart         = new DataGridView();
        private TextBox        txtTotal        = new TextBox();
        private Button         btnThanhToan    = new Button();
        private Label          lblKhachInfo    = new Label();
        private List<CartItem> cart            = new List<CartItem>();

        public fMain()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản lý Phụ kiện Điện thoại";
            this.Size = new Size(860, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // ---- Menu ----
            MenuStrip menu = new MenuStrip();
            menu.BackColor = Color.WhiteSmoke;

            ToolStripMenuItem mnuAccount = new ToolStripMenuItem("Thông tin tài khoản");
            mnuAccount.Click += (s, e) => new fAccount().ShowDialog();
            menu.Items.Add(mnuAccount);

            ToolStripMenuItem mnuAdmin = new ToolStripMenuItem("Admin");
            mnuAdmin.Click += (s, e) => {
                var result = Database.Scalar(
                    "SELECT dbo.UDF_CheckPosition(@p)",
                    cmd => cmd.Parameters.AddWithValue("@p", AppState.LoggedInPhone));
                string pos = result?.ToString() ?? "Staff";
                new fAdmin(pos).Show();
            };
            menu.Items.Add(mnuAdmin);

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);


            // ---- LEFT: Khách hàng ----
            Label lblKhach = new Label { Text = "Khách hàng", Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(20, 48), AutoSize = true };
            this.Controls.Add(lblKhach);

            Label lblSdt = new Label { Text = "Số điện thoại", Font = new Font("Arial", 9), Location = new Point(20, 88), AutoSize = true };
            this.Controls.Add(lblSdt);

            txtCuPhone.Location = new Point(20, 108);
            txtCuPhone.Size = new Size(185, 25);
            this.Controls.Add(txtCuPhone);

            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.Location = new Point(20, 148);
            btnXacNhan.Size = new Size(90, 28);
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.Click += BtnXacNhan_Click;
            this.Controls.Add(btnXacNhan);

            lblKhachInfo.Location = new Point(20, 190);
            lblKhachInfo.Size = new Size(205, 70);
            lblKhachInfo.Font = new Font("Arial", 9);
            this.Controls.Add(lblKhachInfo);

            btnThemKhach.Text = "Thêm khách hàng mới";
            btnThemKhach.Location = new Point(20, 450);
            btnThemKhach.Size = new Size(165, 30);
            btnThemKhach.FlatStyle = FlatStyle.Flat;
            btnThemKhach.Click += BtnThemKhach_Click;
            this.Controls.Add(btnThemKhach);

            // ---- RIGHT: Sản phẩm & Giỏ hàng ----
            Label lblMenu = new Label { Text = "DANH MỤC PHỤ KIỆN", Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(460, 48), AutoSize = true };
            this.Controls.Add(lblMenu);

            Label lblCat = new Label { Text = "Loại", Font = new Font("Arial", 9, FontStyle.Bold), Location = new Point(245, 85), AutoSize = true };
            this.Controls.Add(lblCat);

            cboCategory.Location = new Point(295, 83);
            cboCategory.Size = new Size(195, 25);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.SelectedIndexChanged += CboCategory_Changed;
            this.Controls.Add(cboCategory);

            Label lblSL = new Label { Text = "Số lượng", Font = new Font("Arial", 9, FontStyle.Bold), Location = new Point(505, 68), AutoSize = true };
            this.Controls.Add(lblSL);

            nudQty.Location = new Point(505, 88);
            nudQty.Size = new Size(65, 25);
            nudQty.Minimum = 1;
            nudQty.Value = 1;
            this.Controls.Add(nudQty);

            btnThem.Text = "Thêm";
            btnThem.Location = new Point(580, 80);
            btnThem.Size = new Size(65, 35);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.BackColor = Color.White;
            btnThem.Click += BtnThem_Click;
            this.Controls.Add(btnThem);

            btnXoaSP.Text = "Xóa dòng";
            btnXoaSP.Location = new Point(655, 80);
            btnXoaSP.Size = new Size(75, 35);
            btnXoaSP.FlatStyle = FlatStyle.Flat;
            btnXoaSP.BackColor = Color.MistyRose;
            btnXoaSP.Click += BtnXoaSP_Click;
            this.Controls.Add(btnXoaSP);

            Label lblProd = new Label { Text = "Sản phẩm", Font = new Font("Arial", 9, FontStyle.Bold), Location = new Point(245, 122), AutoSize = true };
            this.Controls.Add(lblProd);

            cboProduct.Location = new Point(295, 120);
            cboProduct.Size = new Size(195, 25);
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cboProduct);

            // Cart grid
            dgvCart.Location = new Point(245, 158);
            dgvCart.Size = new Size(575, 280);
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.ReadOnly = true;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.Columns.Add("ColName",  "Tên sản phẩm");
            dgvCart.Columns.Add("ColBrand", "Thương hiệu");
            dgvCart.Columns.Add("ColQty",   "Số lượng");
            dgvCart.Columns.Add("ColPrice", "Đơn giá");
            dgvCart.Columns.Add("ColTotal", "Thành tiền");
            this.Controls.Add(dgvCart);

            Label lblTong = new Label { Text = "Tổng tiền", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(370, 455), AutoSize = true };
            this.Controls.Add(lblTong);

            txtTotal.Location = new Point(465, 453);
            txtTotal.Size = new Size(160, 28);
            txtTotal.ReadOnly = true;
            txtTotal.Text = "0";
            txtTotal.Font = new Font("Arial", 10);
            this.Controls.Add(txtTotal);

            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.Location = new Point(638, 445);
            btnThanhToan.Size = new Size(120, 38);
            btnThanhToan.Font = new Font("Arial", 11, FontStyle.Bold);
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.BackColor = Color.White;
            btnThanhToan.Click += BtnThanhToan_Click;
            this.Controls.Add(btnThanhToan);
        }

        // ---- Load danh mục ----
        private void LoadCategories()
        {
            try
            {
                cboCategory.Items.Clear();
                var cats = Database.Query("SELECT Ca_ID, Ca_Name FROM Category ORDER BY Ca_Name",
                    r => new Category { Ca_ID = r.GetInt32(0), Ca_Name = r.GetString(1) });
                foreach (var c in cats) cboCategory.Items.Add(c.Ca_Name);
                if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh mục:\n" + ex.Message); }
        }

        private void CboCategory_Changed(object? sender, EventArgs e)
        {
            cboProduct.Items.Clear();
            if (cboCategory.SelectedItem == null) return;
            string catName = cboCategory.SelectedItem.ToString()!;
            try
            {
                var prods = Database.Query(
                    @"SELECT p.Product_ID, p.Product_Name FROM Product p
                      JOIN Category c ON p.Ca_ID = c.Ca_ID
                      WHERE c.Ca_Name = @cn AND p.Stock > 0
                      ORDER BY p.Product_Name",
                    r => new { ID = r.GetInt32(0), Name = r.GetString(1) },
                    cmd => cmd.Parameters.AddWithValue("@cn", catName));
                foreach (var p in prods) cboProduct.Items.Add(p.Name);
                if (cboProduct.Items.Count > 0) cboProduct.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải sản phẩm:\n" + ex.Message); }
        }

        private void BtnXacNhan_Click(object? sender, EventArgs e)
        {
            string phone = txtCuPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone)) return;
            try
            {
                var list = Database.Query(
                    "SELECT Cu_Name, Point FROM Customer WHERE Cu_Phone=@p",
                    r => new { Name = r.GetString(0), Point = r.GetInt32(1) },
                    cmd => cmd.Parameters.AddWithValue("@p", phone));
                if (list.Count > 0)
                    lblKhachInfo.Text = $"Tên: {list[0].Name}\nĐiểm tích lũy: {list[0].Point:N0}";
                else
                    MessageBox.Show("Không tìm thấy khách hàng!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
        }

        private void BtnThemKhach_Click(object? sender, EventArgs e)
        {
            string phone = txtCuPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var dlg = new InputDialog("Nhập họ và tên khách hàng:", "Thêm khách hàng mới");
            if (dlg.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(dlg.InputValue)) return;

            try
            {
                Database.Execute(
                    "INSERT INTO Customer (Cu_Phone, Cu_Name, Point) VALUES (@p, @n, 0)",
                    cmd => { cmd.Parameters.AddWithValue("@p", phone); cmd.Parameters.AddWithValue("@n", dlg.InputValue); });
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnXacNhan_Click(null, EventArgs.Empty);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (cboProduct.SelectedItem == null) return;
            string prodName = cboProduct.SelectedItem.ToString()!;
            try
            {
                var list = Database.Query(
                    "SELECT Product_ID, Brand, Price, Stock FROM Product WHERE Product_Name=@n",
                    r => new { ID = r.GetInt32(0), Brand = r.GetString(1), Price = r.GetDecimal(2), Stock = r.GetInt32(3) },
                    cmd => cmd.Parameters.AddWithValue("@n", prodName));
                if (list.Count == 0) return;
                var prod = list[0];
                int qty = (int)nudQty.Value;

                // Kiểm tra tồn kho
                var existing = cart.Find(i => i.Product_ID == prod.ID);
                int alreadyInCart = existing?.Quantity ?? 0;
                if (alreadyInCart + qty > prod.Stock)
                {
                    MessageBox.Show($"Không đủ hàng tồn kho! Còn lại: {prod.Stock}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (existing != null)
                    existing.Quantity += qty;
                else
                    cart.Add(new CartItem { Product_ID = prod.ID, ProductName = prodName, Quantity = qty, UnitPrice = prod.Price });

                RefreshCart();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi:\n" + ex.Message); }
        }

        private void BtnXoaSP_Click(object? sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0) return;
            string name = dgvCart.SelectedRows[0].Cells["ColName"].Value?.ToString() ?? "";
            cart.RemoveAll(i => i.ProductName == name);
            RefreshCart();
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            decimal total = 0;
            foreach (var item in cart)
            {
                // Lấy brand từ DB nếu chưa có
                dgvCart.Rows.Add(item.ProductName, GetBrand(item.Product_ID),
                    item.Quantity, item.UnitPrice.ToString("N0"), item.Total.ToString("N0"));
                total += item.Total;
            }
            txtTotal.Text = total.ToString("N0");
        }

        private string GetBrand(int productId)
        {
            try
            {
                var r = Database.Scalar("SELECT Brand FROM Product WHERE Product_ID=@id",
                    cmd => cmd.Parameters.AddWithValue("@id", productId));
                return r?.ToString() ?? "";
            }
            catch { return ""; }
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm trong giỏ hàng!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = 0;
            foreach (var item in cart) total += item.Total;
            string cuPhone = txtCuPhone.Text.Trim();
            string uPhone  = AppState.LoggedInPhone!;

            try
            {
                using var con = Database.GetConnection();
                con.Open();
                using var tx = con.BeginTransaction();
                try
                {
                    // Thêm Bill
                    int billId = 0;
                    using (var cmd = new SqlCommand(
                        @"INSERT INTO Bill (Cu_Phone, U_Phone, Bill_Date, Total, Status)
                        VALUES (@cu, @u, GETDATE(), 0, N'Chưa thanh toán');
                        SELECT SCOPE_IDENTITY();", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@cu", string.IsNullOrEmpty(cuPhone) ? (object)DBNull.Value : cuPhone);
                        cmd.Parameters.AddWithValue("@u", uPhone);
                        var result = cmd.ExecuteScalar();
                        if (result != null) billId = Convert.ToInt32(result);
                    }

                    if (billId == 0) { tx.Rollback(); return; }

                    // Insert BillDetail → trigger tự giảm Stock + tự cộng Total vào Bill
                    foreach (var item in cart)
                    {
                        using var cmdDet = new SqlCommand(
                            "INSERT INTO BillDetail (Bill_ID,Product_ID,Quantity,UnitPrice) VALUES (@bid,@pid,@qty,@up)", con, tx);
                        cmdDet.Parameters.AddWithValue("@bid", billId);
                        cmdDet.Parameters.AddWithValue("@pid", item.Product_ID);
                        cmdDet.Parameters.AddWithValue("@qty", item.Quantity);
                        cmdDet.Parameters.AddWithValue("@up", item.UnitPrice);
                        cmdDet.ExecuteNonQuery();
                    }

                    // Cộng điểm khách
                    if (!string.IsNullOrEmpty(cuPhone))
                    {
                        int pts = (int)(total / 1000);
                        using var cmdPt = new SqlCommand(
                            "UPDATE Customer SET Point=Point+@pt WHERE Cu_Phone=@p", con, tx);
                        cmdPt.Parameters.AddWithValue("@pt", pts);
                        cmdPt.Parameters.AddWithValue("@p", cuPhone);
                        cmdPt.ExecuteNonQuery();
                    }

                    // Cập nhật Status → Đã thanh toán
                    using var cmdUpdate = new SqlCommand(
                        "EXEC USP_UpdateBillStatusAndTotal @id, @st", con, tx);
                    cmdUpdate.Parameters.AddWithValue("@id", billId);
                    cmdUpdate.Parameters.AddWithValue("@st", "Đã thanh toán");
                    cmdUpdate.Parameters.AddWithValue("@total", total);
                    cmdUpdate.ExecuteNonQuery();

                    tx.Commit();
                    MessageBox.Show($"Thanh toán thành công!\nHóa đơn #{billId}\nTổng tiền: {total:N0} đ",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cart.Clear();
                    RefreshCart();
                    txtCuPhone.Clear();
                    lblKhachInfo.Text = "";
                    CboCategory_Changed(null, EventArgs.Empty); // refresh stock
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
