using Microsoft.AspNetCore.Mvc;
using TequalisRestaurent.Data;
using TequalisRestaurent.Models;
using TequalisRestaurent.Repository;
using TequalisRestaurent.ViewModels.Ingredient;
using TequalisRestaurent.ViewModels.Product;

namespace TequalisRestaurent.Controllers
{
    public class IngredientController : Controller
    {
        private Repository<Ingredient> _ingredientRepository;
        public IngredientController(ApplicationDbContext dbContext)
        {
            _ingredientRepository = new Repository<Ingredient>(dbContext);
        }
        public async Task<IActionResult> Index()
        {
            var ingredients =await _ingredientRepository.GetAllAsync();
            if(ingredients==null)
                return NotFound();

            var ingredientsViewModel = ingredients.Select(i => new IngredientViewModel{
                                                            IngredientId=i.IngredientId,
                                                            Name=i.Name,
                                                            Description=i.Description});
            return View(ingredientsViewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ingredient = await _ingredientRepository.GetByIdAsync(id, new QueryOptions<Ingredient> {Includes= "ProductIngredients.Product" });
            if (ingredient == null)
                return NotFound();

            var ingredientDetailsViewModel = new IngredientDetailsViewModel
            {
                IngredientId = ingredient.IngredientId,
                Name = ingredient.Name,
                Description = ingredient.Description,
                Products = ingredient.ProductIngredients?.Select(pi => new ProductInfoViewModel
                {
                    Name = pi.Product?.Name,
                    Description = pi.Product?.Description,
                    Price = pi.Product?.Price??0,
                }).ToList(),
            };

            return View(ingredientDetailsViewModel);
        }

        [HttpGet]
        public  IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IngredientViewModel ingredientViewModel)
        {
            if (ModelState.IsValid)
            {
                var ingredient = new Ingredient { 
                    IngredientId=ingredientViewModel.IngredientId,
                    Name=ingredientViewModel.Name,
                    Description=ingredientViewModel.Description};

                await _ingredientRepository.AddAsync(ingredient);
                return RedirectToAction(nameof(Index));
            }

            return View(ingredientViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var ingredient = await _ingredientRepository.GetByIdAsync(id, new QueryOptions<Ingredient>());
            if(ingredient==null) return RedirectToAction(nameof(Index));

            var ingredientViewModel = new IngredientViewModel
            {
                IngredientId = ingredient.IngredientId,
                Name = ingredient.Name,
                Description = ingredient.Description
            };
            return View(ingredientViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _ingredientRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ingredient = await _ingredientRepository.GetByIdAsync(id, new QueryOptions<Ingredient>());
            if (ingredient == null)
                return NotFound();

            var ingredientViewModel = new IngredientViewModel
            {
                IngredientId = ingredient.IngredientId,
                Name= ingredient.Name,
                Description= ingredient.Description
            };

            return View(ingredientViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(IngredientViewModel ingredientViewModel)
        {
            if(ModelState.IsValid)
            {
                var ingredient = new Ingredient
                {
                    IngredientId = ingredientViewModel.IngredientId,
                    Name = ingredientViewModel.Name,
                    Description = ingredientViewModel.Description
                };

                await _ingredientRepository.UpdateAsync(ingredient);
                return RedirectToAction(nameof(Index));
            }

            return View(ingredientViewModel);
        }
    }
}
