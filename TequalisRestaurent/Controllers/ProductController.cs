using Microsoft.AspNetCore.Mvc;
using System.Collections;
using TequalisRestaurent.Data;
using TequalisRestaurent.Models;
using TequalisRestaurent.Repository;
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
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(ApplicationDbContext dbContext,IWebHostEnvironment webHostEnvironment)
        {
            _productRepository= new Repository<Product>(dbContext);
            _categoryRepository= new Repository<Category>(dbContext);
            _ingredientRepository = new Repository<Ingredient>(dbContext);
            _webHostEnvironment=webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            var productViewModel = products.Select(p => new ProductInfoViewModel
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                Stock = p.Stock,
            });
            return View(productViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id,new QueryOptions<Product>());
            if (product == null)
                return NotFound();

            await _productRepository.DeleteAsync(id);

            if (product.ImageUrl != null)
            {
                var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", product.ImageUrl);
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepository.GetByIdAsync(id, new QueryOptions<Product> { Includes= "ProductIngredients" });
            if (product == null)
                return NotFound();

            var categories = await _categoryRepository.GetAllAsync();
            var ingredients = await _ingredientRepository.GetAllAsync();

            var productAddEditViewModal = new ProductFormViewModel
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
                Operation =  Operation.Edit

            };

            return View(productAddEditViewModal);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {

            var categories = await _categoryRepository.GetAllAsync();
            var ingredients = await _ingredientRepository.GetAllAsync();

            var productAddEditViewModal = new ProductFormViewModel
            {
                Categories = categories.Select(c => new CategoryViewModel { CategoryId = c.CategoryId, Name = c.Name }).ToList(),
                Ingredients = ingredients.Select(i => new IngredientViewModel { IngredientId = i.IngredientId, Name = i.Name }).ToList(),
                Operation =  Operation.Add 

            };

            return View(productAddEditViewModal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ProductFormViewModel productFormViewModel) 
        {

            if(ModelState.IsValid)
            {
                var uniqueFileName = string.Empty;
                //image upload
                if (productFormViewModel.ImageFile != null)
                {
                    var uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    uniqueFileName = $"{Guid.NewGuid()}_{productFormViewModel.ImageFile.FileName}";
                    var completePath = Path.Combine(uploadFolder, uniqueFileName);
                    using (var fileStream = new FileStream(completePath, FileMode.Create))
                    {
                        await productFormViewModel.ImageFile.CopyToAsync(fileStream);
                    }
                }
                    var product = new Product
                    {
                        Name = productFormViewModel.Name,
                        Description = productFormViewModel.Description,
                        Price = productFormViewModel.Price,
                        Stock = productFormViewModel.Stock,
                        ImageUrl = uniqueFileName,
                        CategoryId = productFormViewModel.SelectedCategoryId,

                    };

                    productFormViewModel.SelectedIngredientIds.ForEach(i=>product.ProductIngredients?.Add(new ProductIngredient { IngredientId= i }));
                
                await _productRepository.AddAsync(product);
                return RedirectToAction(nameof(Index));
            }
            var categories = await _categoryRepository.GetAllAsync();
            var ingredients = await _ingredientRepository.GetAllAsync();

            productFormViewModel.Categories = categories.Select(c => new CategoryViewModel { CategoryId = c.CategoryId, Name = c.Name }).ToList();
            productFormViewModel.Ingredients = ingredients.Select(i => new IngredientViewModel { IngredientId = i.IngredientId, Name = i.Name }).ToList();
            return View(productFormViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductFormViewModel productFormViewModel)
        {

            if (ModelState.IsValid)
            {
                var uniqueFileName = string.Empty;
                //image upload
                if (productFormViewModel.ImageFile != null)
                {
                    var uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    uniqueFileName = $"{Guid.NewGuid()}_{productFormViewModel.ImageFile.FileName}";
                    var completePath = Path.Combine(uploadFolder, uniqueFileName);
                    using (var fileStream = new FileStream(completePath, FileMode.Create))
                    {
                        await productFormViewModel.ImageFile.CopyToAsync(fileStream);
                    }
                }
                    var product = await _productRepository.GetByIdAsync(productFormViewModel.ProductId , new QueryOptions<Product> { Includes= "ProductIngredients" });
                    if(product==null)
                        return NotFound();

                    product.Name = productFormViewModel.Name;
                    product.Description = productFormViewModel.Description;
                    product.Price = productFormViewModel.Price;
                    product.Stock = productFormViewModel.Stock;
                    product.CategoryId = productFormViewModel.SelectedCategoryId;

                if (productFormViewModel.ImageFile != null)
                {
                    if(product.ImageUrl!=null)
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", product.ImageUrl);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Exists(oldImagePath);
                        }
                    }

                    product.ImageUrl = uniqueFileName; 
                }

                product.ProductIngredients?.Clear();
                productFormViewModel.SelectedIngredientIds.ForEach(i => product.ProductIngredients?.Add(new ProductIngredient { IngredientId = i }));

                await _productRepository.UpdateAsync(product);
                return RedirectToAction(nameof(Index));
            }
            var categories = await _categoryRepository.GetAllAsync();
            var ingredients = await _ingredientRepository.GetAllAsync();

            productFormViewModel.Categories = categories.Select(c => new CategoryViewModel { CategoryId = c.CategoryId, Name = c.Name }).ToList();
            productFormViewModel.Ingredients = ingredients.Select(i => new IngredientViewModel { IngredientId = i.IngredientId, Name = i.Name }).ToList();
            return View(productFormViewModel);
        }
    }
}
