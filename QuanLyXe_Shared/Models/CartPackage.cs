namespace QuanLyDoAn_Shared.Models
{
    public class CartPackage : BaseEntity
    {
        public int CartPackageId { get; set; }
        public int CartId { get; set; }
        public int PackageId { get; set; }
        public int Quantity { get; set; }
        
        public virtual Cart Cart { get; set; }
        public virtual Package Package { get; set; }
    }
}