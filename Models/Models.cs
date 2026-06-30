using System;

namespace QuanLyPhuKienDT.Models
{
    public class User
    {
        public string U_Phone    { get; set; } = "";
        public string U_Password { get; set; } = "";
        public string U_Name     { get; set; } = "";
        public string Position   { get; set; } = "";   // Manager | Staff
        public DateTime Birthdate{ get; set; } = DateTime.Now;
        public string Gender     { get; set; } = "";
        public string Address    { get; set; } = "";
    }

    public class Customer
    {
        public string Cu_Phone { get; set; } = "";
        public string Cu_Name  { get; set; } = "";
        public int    Point    { get; set; }
    }

    public class Category
    {
        public int    Ca_ID   { get; set; }
        public string Ca_Name { get; set; } = "";
    }

    public class Product
    {
        public int     Product_ID   { get; set; }
        public string  Product_Name { get; set; } = "";
        public string  Brand        { get; set; } = "";
        public decimal Price        { get; set; }
        public int     Stock        { get; set; }
        public int     Ca_ID        { get; set; }
        public string  Ca_Name      { get; set; } = "";  // join từ Category
    }

    public class Bill
    {
        public int      Bill_ID   { get; set; }
        public string   Cu_Phone  { get; set; } = "";
        public string   U_Phone   { get; set; } = "";
        public DateTime Bill_Date { get; set; }
        public decimal  Total     { get; set; }
        public string   Status    { get; set; } = "Đã thanh toán";
    }

    public class BillDetail
    {
        public int     BillDetail_ID { get; set; }
        public int     Bill_ID       { get; set; }
        public int     Product_ID    { get; set; }
        public string  Product_Name  { get; set; } = "";  // join
        public string  Brand         { get; set; } = "";  // join
        public int     Quantity      { get; set; }
        public decimal UnitPrice     { get; set; }
        public decimal Revenue       => Quantity * UnitPrice;
    }

    public class CartItem
    {
        public int     Product_ID   { get; set; }
        public string  ProductName  { get; set; } = "";
        public int     Quantity     { get; set; }
        public decimal UnitPrice    { get; set; }
        public decimal Total        => Quantity * UnitPrice;
    }

    /// <summary>Trạng thái toàn cục của phiên đăng nhập.</summary>
    public static class AppState
    {
        public static string? LoggedInPhone = null;
        public static string? LoggedInPosition = null;
    }
}
