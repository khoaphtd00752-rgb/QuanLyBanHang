namespace QuanLyDoAn.Areas.Admin.Models.ViewModels
{
    public class OrderViewModel
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public List<OrderItemViewModel> Items { get; set; } = new();
        public List<OrderPackageViewModel> Packages { get; set; } = new();
        public decimal TotalPrice => Items.Sum(i => i.TotalPrice) + Packages.Sum(p => p.TotalPrice);
    }

    public class OrderItemViewModel
    {
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }

    public class OrderPackageViewModel
    {
        public string PackageName { get; set; }
        public int Quantity { get; set; }
        public decimal BasePrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountedPrice => BasePrice * (1 - DiscountPercentage / 100);
        public decimal TotalPrice => Quantity * DiscountedPrice;
        public List<OrderItemViewModel> Items { get; set; } = new();
    }
}