using Microsoft.AspNetCore.Mvc;
using TequalisRestaurent.Services.Products;
using TequalisRestaurent.ViewModels.Product;

namespace TequalisRestaurent.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService=productService;
        }

        public async Task<IActionResult> Index()=>
            View(await _productService.GetAllProductsAsync());


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id) =>await ToggleState(id, false);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id) => await ToggleState(id, true);

        private async Task<IActionResult> ToggleState(int id,bool isActive)
        {
            var success = isActive? await _productService.ActivateProductAsync(id) : await _productService.DeactivateProductAsync(id);
            if (!success)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) =>
            View(await _productService.GetProductFormViewModelAsync(id));
    

        [HttpGet]
        public async Task<IActionResult> Add()=>
            View(await _productService.GetProductFormViewModelAsync(0));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ProductFormViewModel productFormViewModel) 
        {
            if (!ModelState.IsValid)
            {
                await _productService.RebuildFormAsync(productFormViewModel);
                return View(productFormViewModel);
            }

            await _productService.AddProductAsync(productFormViewModel);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductFormViewModel productFormViewModel)
        {
            if(!ModelState.IsValid)
            {
                await _productService.RebuildFormAsync(productFormViewModel);
                return View(productFormViewModel);
            }

            var success = await _productService.UpdateProductAsync(productFormViewModel);
            if(!success)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}
