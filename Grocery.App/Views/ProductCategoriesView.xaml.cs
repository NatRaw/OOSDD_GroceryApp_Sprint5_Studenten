using Grocery.App.ViewModels;
using Microsoft.Maui.Controls;

namespace Grocery.App.Views
{
    // This class is linked with ProductCategoriesView.xaml
    // Together they define
    // the layout (XAML)
    // the logic behind the layout this file
    public partial class ProductCategoriesView : ContentPage
    {
        // Constructor called when this page View is created
        // It expects a ProductCategoriesViewModel to be given dependency injection
        public ProductCategoriesView(ProductCategoriesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel; //Loads the UI from the XAML file
            BindingContext = viewModel; //Sets the "data source" for the UI
                                        //means the XAML elements can use
                                        //properties and methods from ProductCategoriesViewModel
        }
    }
}