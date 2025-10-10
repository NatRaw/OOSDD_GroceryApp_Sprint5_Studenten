using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Grocery.App.ViewModels
{
    public partial class CategoriesViewModel : BaseViewModel
    {
        private readonly ICategoryService _categoryService; // Service to get categories from repository

        // ObservableCollection is used so the UI updates automatically when items change
        public ObservableCollection<Category> Categories { get; set; }

        // Constructor: gets all categories from the service and fills the collection
        public CategoriesViewModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
            Categories = new ObservableCollection<Category>(_categoryService.GetAll());
        }

        // Command that runs when user selects a category in the UI
        // [RelayCommand] turns this into a bindable command for the view
        [RelayCommand]
        public async Task SelectCategory(Category category)
        {
            Dictionary<string, object> parameter = new()
            {
                { nameof(Category), category }
            };

            // Navigate to ProductCategoriesView and pass the selected category
            await Shell.Current.GoToAsync($"{nameof(Views.ProductCategoriesView)}", true, parameter);
        }
    }
}