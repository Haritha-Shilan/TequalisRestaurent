using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TequalisRestaurent.Models
{
    public class Ingredient:IEntity
    {
        public int IngredientId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        [ValidateNever]
        public ICollection<ProductIngredient>? ProductIngredients { get; set; }
    }
}
