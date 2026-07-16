using Microsoft.AspNetCore.Mvc;
using TequalisRestaurent.Data;
using TequalisRestaurent.Mappers;
using TequalisRestaurent.Models;
using TequalisRestaurent.Repository;
using TequalisRestaurent.Services;
using TequalisRestaurent.ViewModels.Category;
using TequalisRestaurent.ViewModels.Ingredient;
using TequalisRestaurent.ViewModels.Product;

namespace TequalisRestaurent.Controllers
{
    public class ProductController : Controller
    {
        private readonly Repository<Product> _productRepository;
        private readonly Repository<Category> _categoryRepository;
        private readonly Repository<Ingredient> _ingredientRepository;
        private readonly IImageService _imageService;

        public ProductController(ApplicationDbContext dbContext,IImageService imageService)
        {
            _productRepository= new Repository<Product>(dbContext);
            _categoryRepository= new Repository<Category>(dbContext);
            _ingredientRepository = new Repository<Ingredient>(dbContext);
            _imageService=imageService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            
            return View(ProductMapper.ToInfoViewModel(products));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id,new QueryOptions<Product>());
            if (product == null)
                return NotFound();

            await _productRepository.DeleteAsync(id);

            _imageService.DeleteImage(product.ImageUrl);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepository.GetByIdAsync(id, new QueryOptions<Product> { Includes= "ProductIngredients" });
            if (product == null)
                return NotFound();

            return View(await BuildProductFormViewModel(product));
        }

        [HttpGet]
        public async Task<IActionResult> Add()=>
            View(await BuildProductFormViewModel(new Product()));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ProductFormViewModel productFormViewModel) 
        {
            if (!ModelState.IsValid)
            {
                await PopulateLookupData(productFormViewModel);
                return View(productFormViewModel);
            }

            var imageName = await _imageService.UploadImageAsync(productFormViewModel.ImageFile);
            var product = new Product();
            ProductMapper.MapToEntity(product, productFormViewModel, imageName);
            await _productRepository.AddAsync(product);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductFormViewModel productFormViewModel)
        {
            if(!ModelState.IsValid)
            {
                await PopulateLookupData(productFormViewModel);
                return View(productFormViewModel);
            }

            var imageName = await _imageService.UploadImageAsync(productFormViewModel.ImageFile);

            var product = await _productRepository.GetByIdAsync(productFormViewModel.ProductId, new QueryOptions<Product> { Includes = "ProductIngredients" });
            if (product == null)
                return NotFound();

            var oldImageUrl = product.ImageUrl;

            ProductMapper.MapToEntity(product, productFormViewModel, imageName);

            if (!string.IsNullOrEmpty(imageName))
                _imageService.DeleteImage(oldImageUrl);

            await _productRepository.UpdateAsync(product);
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateLookupData(ProductFormViewModel model)
        {
            var categories = await _categoryRepository.GetAllAsync();
            var ingredients = await _ingredientRepository.GetAllAsync();

            model.Categories = categories.Select(c => new CategoryViewModel { CategoryId = c.CategoryId, Name = c.Name }).ToList();
            model.Ingredients = ingredients.Select(i => new IngredientViewModel { IngredientId = i.IngredientId, Name = i.Name }).ToList();
        }

        private async Task<ProductFormViewModel> BuildProductFormViewModel(Product product)
        {
            var categories = await _categoryRepository.GetAllAsync();
            var ingredients = await _ingredientRepository.GetAllAsync();

            return ProductMapper.ToFormViewModel(product, categories, ingredients);
        }
    }
}
