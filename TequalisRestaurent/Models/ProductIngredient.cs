using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TequalisRestaurent.Models
{
    public class ProductIngredient:IEntity
    {
        public int ProductId { get; set; }

        [ValidateNever]
        public Product? Product { get; set; }

        public int IngredientId { get; set; }
        
        
        [ValidateNever]
        public Ingredient? Ingredient { get; set; }
    }
}
