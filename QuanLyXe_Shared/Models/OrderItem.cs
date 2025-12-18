namespace QuanLyDoAn_Shared.Models
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtTime { get; set; }
        
        public virtual Order Order { get; set; }
        public virtual Item Item { get; set; }
    }
}
