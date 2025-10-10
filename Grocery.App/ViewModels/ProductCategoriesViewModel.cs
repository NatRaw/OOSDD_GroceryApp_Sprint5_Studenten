using CommunityToolkit.Mvvm.ComponentModel;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    [QueryProperty(nameof(Category), "Category")]
    public partial class ProductCategoriesViewModel : ObservableObject
    {
        private readonly IProductCategoryService _productCategoryService;

        [ObservableProperty]
        private Category category;

        public ObservableCollection<ProductCategory> ProductCategories { get; } = new();

        public ProductCategoriesViewModel(IProductCategoryService productCategoryService)
        {
            _productCategoryService = productCategoryService;
        }

        partial void OnCategoryChanged(Category value)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            if (Category != null)
            {
                var products = _productCategoryService.GetAllOnCategoryId(Category.Id);
                ProductCategories.Clear();
                foreach (var product in products)
                {
                    ProductCategories.Add(product);
                }
            }
        }
    }
}