using TequalisRestaurent.Data;
using TequalisRestaurent.Mappers;
using TequalisRestaurent.Models;
using TequalisRestaurent.Repository;
using TequalisRestaurent.ViewModels.Category;
using TequalisRestaurent.ViewModels.Ingredient;
using TequalisRestaurent.ViewModels.Product;

namespace TequalisRestaurent.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly Repository<Product> _productRepository;
        private readonly Repository<Category> _categoryRepository;
        private readonly Repository<Ingredient> _ingredientRepository;
        private readonly IImageService _imageService;
        public ProductService(ApplicationDbContext dbContext, IImageService imageService)
        {
            _productRepository = new Repository<Product>(dbContext);
            _categoryRepository = new Repository<Category>(dbContext);
            _ingredientRepository = new Repository<Ingredient>(dbContext);
            _imageService = imageService;
        }
        public async Task<IEnumerable<ProductInfoViewModel>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return ProductMapper.ToInfoViewModel(products);
        }

        public async Task<bool> DeactivateProductAsync(int id)=> await ToggleState(id, false);

        public async Task<bool> ActivateProductAsync(int id) => await ToggleState(id, true);
        
        private async Task<bool> ToggleState(int id,bool isActive)
        {
            var product = await _productRepository.GetByIdAsync(id, new QueryOptions<Product>());
            if (product == null)
                return false;

            product.IsActive = isActive;

            await _productRepository.UpdateAsync(product);

            return true;
        }

        private async Task<Product?> GetProductByIdAsync(int id)=>
              await _productRepository.GetByIdAsync(id, new QueryOptions<Product> { Includes= "ProductIngredients" });

        private async Task<ProductFormViewModel> BuildProductFormViewModel(Product product)
        {
            var categories =  await FetchCategory();
            var ingredients = await FetchIngredient();

            return ProductMapper.ToFormViewModel(product, categories, ingredients);
        }

        public async Task RebuildFormAsync(ProductFormViewModel model)
        {
            var categories = await FetchCategory();
            var ingredients = await FetchIngredient();

            model.Categories = categories.Select(c => new CategoryViewModel { CategoryId = c.CategoryId, Name = c.Name }).ToList();
            model.Ingredients = ingredients.Select(i => new IngredientViewModel { IngredientId = i.IngredientId, Name = i.Name }).ToList();
        }

        private async Task<IEnumerable<Category>> FetchCategory()=>
            await _categoryRepository.GetAllAsync();

        private async Task<IEnumerable<Ingredient>> FetchIngredient() =>
            await _ingredientRepository.GetAllAsync();
        public async Task<ProductFormViewModel?> GetProductFormViewModelAsync(int id)
        {
            var product = id>0 ? await GetProductByIdAsync(id) : new Product();
            if(product==null)
                return null;

            return await BuildProductFormViewModel(product);
        }

        public async Task AddProductAsync(ProductFormViewModel model)
        {
            var imageName = await _imageService.UploadImageAsync(model.ImageFile);
            var product = new Product();
            ProductMapper.MapToEntity(product, model, imageName);
            await _productRepository.AddAsync(product);
        }

        public async Task<bool> UpdateProductAsync(ProductFormViewModel model)
        {
            var imageName = await _imageService.UploadImageAsync(model.ImageFile);

            var product = await _productRepository.GetByIdAsync(model.ProductId, new QueryOptions<Product> { Includes = "ProductIngredients" });
            if (product == null)
                return false;

            var oldImageUrl = product.ImageUrl;

            ProductMapper.MapToEntity(product, model, imageName);

            if (!string.IsNullOrEmpty(imageName))
                _imageService.DeleteImage(oldImageUrl);

            await _productRepository.UpdateAsync(product);

            return true;
        }
    }
}
