namespace QuanLyDoAn_Shared.Models
{
    public class CartItem : BaseEntity
    {
        public int CartItemId { get; set; }
        public int CartId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        
        public virtual Cart Cart { get; set; }
        public virtual Item Item { get; set; }
    }
}