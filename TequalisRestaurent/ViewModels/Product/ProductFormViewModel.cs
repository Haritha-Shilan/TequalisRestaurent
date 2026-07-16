using System.ComponentModel.DataAnnotations;
using TequalisRestaurent.ViewModels.Category;
using TequalisRestaurent.ViewModels.Ingredient;

namespace TequalisRestaurent.ViewModels.Product
{
    public class ProductFormViewModel
    {
        public int ProductId { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }

        public int SelectedCategoryId { get; set; }

        public List<int> SelectedIngredientIds { get; set; } = new List<int>();

        public ICollection<CategoryViewModel> Categories { get; set; }= new HashSet<CategoryViewModel>();

        public ICollection<IngredientViewModel> Ingredients { get; set; }=new HashSet<IngredientViewModel>();

        public Operation Operation { get; set; }


    }

    public enum Operation
    {
        Add,
        Edit
    }
}
