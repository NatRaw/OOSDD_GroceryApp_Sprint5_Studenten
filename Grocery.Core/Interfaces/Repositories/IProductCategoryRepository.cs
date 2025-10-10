using Grocery.Core.Models; 
using System.Collections.Generic;  

namespace Grocery.Core.Interfaces.Repositories
{
    // Interface is contract defines what methods a repository must have
    public interface IProductCategoryRepository
    {
        // Add a new ProductCategory link between Product and Category
        // Returns the ProductCategory that was just added
        ProductCategory Add(ProductCategory item);

        // Get ALL ProductCategory links such as full list
        List<ProductCategory> GetAll();
    }
}