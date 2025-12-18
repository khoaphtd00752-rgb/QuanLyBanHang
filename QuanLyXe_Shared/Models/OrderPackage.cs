namespace QuanLyDoAn_Shared.Models
{
    public class OrderPackage : BaseEntity
    {
        public int OrderId { get; set; }
        public int PackageId { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtTime { get; set; }
        
        public virtual Order Order { get; set; }
        public virtual Package Package { get; set; }
    }
}