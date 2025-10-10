using CommunityToolkit.Mvvm.ComponentModel;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    // an attribute that tells MAUI Shell Navigation:
    // navigating, pass a parameter named Category into the property Category
    [QueryProperty(nameof(Category), "Category")]
    public partial class ProductCategoriesViewModel : ObservableObject
    {
        // Dependency service to get product-categories from repository
        // readonly = can only be set once in the constructor (safety)
        private readonly IProductCategoryService _productCategoryService;

        // This generates a public property called Category automatically
        // + raises PropertyChanged events so UI updates if it changes
        [ObservableProperty]
        private Category category;

        // Collection of product categories for the selected category
        // ObservableCollection = UI auto refreshes when items are added/removed
        public ObservableCollection<ProductCategory> ProductCategories { get; } = new();

        // Constructor service is injected when the ViewModel is created
        public ProductCategoriesViewModel(IProductCategoryService productCategoryService)
        {
            _productCategoryService = productCategoryService;
        }

        // This method is automatically called by MVVM Toolkit
        // whenever the Category property changes
        partial void OnCategoryChanged(Category value)
        {
            LoadProducts();
        }

        // Loads all products that belong to the current Category
        private void LoadProducts()
        {
            if (Category != null)
            {
                // Get products for this category from the service
                var products = _productCategoryService.GetAllOnCategoryId(Category.Id);
                ProductCategories.Clear(); // Clear the old list so we don’t keep duplicates
                // Add each product category to the ObservableCollection
                foreach (var product in products)
                {
                    ProductCategories.Add(product);
                }
            }
        }
    }
}