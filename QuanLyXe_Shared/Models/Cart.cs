namespace QuanLyDoAn_Shared.Models
{
    public class Cart : BaseEntity
    {
        public int UserId { get; set; }
        
        public virtual User User { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }
        public virtual ICollection<CartPackage> CartPackages { get; set; }
    }
}