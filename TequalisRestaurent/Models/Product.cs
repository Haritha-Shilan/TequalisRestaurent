using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Eventing.Reader;

namespace TequalisRestaurent.Models
{
    public class Product:IEntity
    {
        public int ProductId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Stock {  get; set; }

        public int CategoryId { get; set; }

        public string? ImageUrl { get; set; } = "https://via.placeholder.com/150";

        public bool IsActive { get; set; } =true;

        [ValidateNever]
        public Category? Category { get; set; }

        [ValidateNever]
        public ICollection<OrderItem>? OrderItems { get; set; }

        [ValidateNever]

        public ICollection<ProductIngredient>? ProductIngredients { get; set; }
    }
}
