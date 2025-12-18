using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLyDoAn_Shared.Models
{
    public class Order : BaseEntity
    {
        [ValidateNever]
        public int UserId { get; set; }

        [ValidateNever]
        //public decimal TotalAmount { get; set; }
        public decimal TotalAmount =>
            (OrderItems?.Sum(item => item.PriceAtTime * item.Quantity) ?? 0) +
            (OrderPackages?.Sum(pkg => pkg.PriceAtTime * pkg.Quantity) ?? 0);

        public string Status { get; set; }

        [ValidateNever]
        public virtual User User { get; set; }

        [ValidateNever]
        public virtual ICollection<OrderItem> OrderItems { get; set; }

        [ValidateNever]
        public virtual ICollection<OrderPackage> OrderPackages { get; set; }
    }
}
