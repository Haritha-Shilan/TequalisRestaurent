
using TequalisRestaurent.ViewModels.Product;

namespace TequalisRestaurent.ViewModels.Ingredient
{
    public class IngredientDetailsViewModel
    {
        public int IngredientId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public ICollection<ProductInfoViewModel>? Products { get; set; }
    }
}
