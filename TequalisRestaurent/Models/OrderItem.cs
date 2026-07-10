using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Net.Http.Headers;

namespace TequalisRestaurent.Models
{
    public class OrderItem:IEntity
    {
        public int OrderItemId { get; set; }

        public int OrderId {  get; set; }

        [ValidateNever]
        public Order? Order { get; set; }

        public int ProductId {  get; set; }

        [ValidateNever]

        public Product? Product { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

    }
}
