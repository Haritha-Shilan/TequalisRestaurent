using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TequalisRestaurent.Models
{
    public class Category:IEntity
    {
        public int CategoryId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        [ValidateNever]
        public ICollection<Product>? Products { get; set; }
    }
}
