namespace QuanLyDoAn_Shared.Models.ViewModels
{
    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; }
        public List<CartPackageViewModel> Packages { get; set; }
        public decimal TotalPrice => Items.Sum(i => i.TotalPrice) + Packages.Sum(p => p.TotalPrice);
    }

    public class CartItemViewModel
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }

    public class CartPackageViewModel
    {
        public int Id { get; set; }
        public int PackageId { get; set; }
        public string Name { get; set; }
        public List<CartPackageItemViewModel> Items { get; set; }
        public int Quantity { get; set; }
        public decimal DiscountPercentage { get; set; }
        //public decimal TotalPrice => Items.Sum(i => (i.Price - i.IndividualDiscount) * i.Quantity) * Quantity;
        public decimal TotalPrice => (Items.Sum(i => (i.Price) * i.Quantity) - Items.Sum(i => (i.Price) * i.Quantity) * (DiscountPercentage/100)) * Quantity;
    }

    public class CartPackageItemViewModel
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal IndividualDiscount { get; set; }
    }
}