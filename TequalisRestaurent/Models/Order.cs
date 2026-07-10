using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TequalisRestaurent.Models
{
    public class Order:IEntity
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }
        
        public string? UserId { get; set; }

        [ValidateNever]
        public ApplicationUser? User { get; set; }

        public decimal TotalAmount { get; set; }

        [ValidateNever]

        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
