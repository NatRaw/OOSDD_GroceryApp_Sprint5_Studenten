using Grocery.App.ViewModels;
using Grocery.Core.Models;
using Microsoft.Maui.Controls;

namespace Grocery.App.Views
{
    public partial class CategoriesView : ContentPage
    {
        public CategoriesView(CategoriesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        private async void OnCategorySelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Category selectedCategory)
            {
                var navigationParameter = new Dictionary<string, object>
                {
                    { "Category", selectedCategory }
                };

                await Shell.Current.GoToAsync(nameof(ProductCategoriesView), navigationParameter);
            }

            ((CollectionView)sender).SelectedItem = null; // deselect after clicking
        }
    }
}