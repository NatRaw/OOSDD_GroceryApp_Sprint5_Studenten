using Grocery.Core.Models;
using System.Collections.Generic;

namespace Grocery.Core.Interfaces.Repositories
{
    public interface IProductCategoryRepository
    {
        ProductCategory Add(ProductCategory item);
        List<ProductCategory> GetAll();
    }
}