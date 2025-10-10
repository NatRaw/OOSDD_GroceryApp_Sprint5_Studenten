using Grocery.Core.Models;        
using System.Collections.Generic; 

namespace Grocery.Core.Interfaces.Services
{
    // Interface is contract rules
    // This defines what every ProductCategoryService must provide
    public interface IProductCategoryService
    {
        // Add a new product-category link connects a product to a category
        ProductCategory Add(ProductCategory item);

        // Get ALL product category links
        List<ProductCategory> GetAll();

        // Get only the product category links that belong to a specific Category
        //example all products inside Zuivel
        List<ProductCategory> GetAllOnCategoryId(int id);
    }
}