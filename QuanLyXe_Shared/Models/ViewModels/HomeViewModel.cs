namespace QuanLyDoAn_Shared.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Item> Items { get; set; }
        public List<PackageWithItems> Packages { get; set; }
    }

    public class PackageWithItems
    {
        public Package Package { get; set; }
        public List<(Item Item, int Quantity, decimal IndividualDiscount)> Items { get; set; }
        public decimal TotalPrice => Items.Sum(i => (i.Item.BasePrice - i.IndividualDiscount) * i.Quantity);
    }
}