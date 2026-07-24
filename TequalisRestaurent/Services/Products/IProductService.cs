using TequalisRestaurent.Models;
using TequalisRestaurent.ViewModels.Product;

namespace TequalisRestaurent.Services.Products
{
    public interface IProductService
    {
        public Task<IEnumerable<ProductInfoViewModel>> GetAllProductsAsync();

        public Task<bool> DeactivateProductAsync(int id);

        public Task<bool> ActivateProductAsync(int id);

        public Task<ProductFormViewModel?> GetProductFormViewModelAsync(int id);

        public Task RebuildFormAsync(ProductFormViewModel model);

        public Task AddProductAsync(ProductFormViewModel model);

        public Task<bool> UpdateProductAsync(ProductFormViewModel model);
    }
}
