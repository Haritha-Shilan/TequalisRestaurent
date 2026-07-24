using TequalisRestaurent.Models;
using TequalisRestaurent.ViewModels.Category;
using TequalisRestaurent.ViewModels.Ingredient;
using TequalisRestaurent.ViewModels.Product;

namespace TequalisRestaurent.Mappers
{
    public static class ProductMapper
    {
        public static void MapToEntity(Product product,ProductFormViewModel productFormViewModel,string? imageName)
        {

            product.Name = productFormViewModel.Name;
            product.Description = productFormViewModel.Description;
            product.Price = productFormViewModel.Price;
            product.Stock = productFormViewModel.Stock;
            product.CategoryId = productFormViewModel.SelectedCategoryId;
            
            if(!string.IsNullOrEmpty(imageName))
                product.ImageUrl = imageName;
            UpdateIngredients(productFormViewModel, product);
           
        }

        public static ProductFormViewModel ToFormViewModel(Product product,IEnumerable<Category> categories,IEnumerable<Ingredient> ingredients)
        {
            var productFormViewModel = new ProductFormViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                ImageUrl = product.ImageUrl,
                SelectedCategoryId = product.CategoryId,
                SelectedIngredientIds = product.ProductIngredients?.Select(pi => pi.IngredientId).ToList() ?? new List<int>(),
                Categories = categories.Select(c => new CategoryViewModel { CategoryId = c.CategoryId, Name = c.Name }).ToList(),
                Ingredients = ingredients.Select(i => new IngredientViewModel { IngredientId = i.IngredientId, Name = i.Name }).ToList(),
                Operation = product.ProductId > 0 ? Operation.Edit : Operation.Add

            };

            return productFormViewModel;
        }

        public static IEnumerable<ProductInfoViewModel> ToInfoViewModel(IEnumerable<Product> products)
        {
            
            return products.Select(p => new ProductInfoViewModel
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                Stock = p.Stock,
                IsActive = p.IsActive
                 
            });

        }

        private static void UpdateIngredients(ProductFormViewModel productFormViewModel, Product product)
        {
            product.ProductIngredients?.Clear();
            productFormViewModel.SelectedIngredientIds?.ForEach(i => product.ProductIngredients?.Add(new ProductIngredient { IngredientId = i }));

        }   
    }
}
