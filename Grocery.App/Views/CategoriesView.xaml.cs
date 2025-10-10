using Grocery.App.ViewModels;
using Grocery.Core.Models;
using Microsoft.Maui.Controls;

namespace Grocery.App.Views
{
    // partial = this class is split into 2 files:
    //  CategoriesView.xaml UI layout in XAML
    //  CategoriesView.xaml.cs (this code-behind, logic for UI)
    public partial class CategoriesView : ContentPage
    {
        // Constructor runs when this View is created
        // It expects a ViewModel (CategoriesViewModel) to be passed in
        public CategoriesView(CategoriesViewModel viewModel)
        {
            InitializeComponent(); // Connects the XAML UI with this code
            BindingContext = viewModel; // Sets the data source for the UI the ViewModel
        }

        // event handler runs when a category is clicked/selected in the CollectionView
        private async void OnCategorySelected(object sender, SelectionChangedEventArgs e)
        {
            // e.CurrentSelection = the currently selected items (list)
            // .FirstOrDefault() = get the first item, or null if none
            if (e.CurrentSelection.FirstOrDefault() is Category selectedCategory)
            {
                // prepare navigation data to send to the next page (ProductCategoriesView)
                var navigationParameter = new Dictionary<string, object>
                {
                    { "Category", selectedCategory } // Key must match QueryProperty in the ViewModel
                };

                // Navigate to ProductCategoriesView and pass the parameter
                await Shell.Current.GoToAsync(nameof(ProductCategoriesView), navigationParameter);
            }

            // This clears the selection after clicking
            // so the item doesn’t stay highlighted
            ((CollectionView)sender).SelectedItem = null; // deselect after clicking
        }
    }
}