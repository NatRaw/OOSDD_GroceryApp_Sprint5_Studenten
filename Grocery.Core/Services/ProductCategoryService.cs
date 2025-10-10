using Grocery.Core.Interfaces.Repositories; 
using Grocery.Core.Interfaces.Services;     
using Grocery.Core.Models;                 
using System.Collections.Generic;           

namespace Grocery.Core.Services
{
    // Service is business logic layer
    // This class implements the IProductCategoryService contract
    public class ProductCategoryService : IProductCategoryService
    {
        // Repository field data access
        private readonly IProductCategoryRepository _repository;

        // Constructor repository is injected Dependency Injection
        public ProductCategoryService(IProductCategoryRepository repository)
        {
            _repository = repository;
        }

        // Add a new ProductCategory link between product and category
        public ProductCategory Add(ProductCategory item)
        {
            return _repository.Add(item); // pass down to repository
        }

        // Get ALL product category links
        public List<ProductCategory> GetAll()
        {
            return _repository.GetAll();
        }

        // Get only the product category links that match a specific CategoryId
        public List<ProductCategory> GetAllOnCategoryId(int id)
        {
            //Get all product-category links from the repository
            //Filter them with Where() so only items with the same CategoryId remain
            //Convert result to a List
            return _repository.GetAll().Where(pc => pc.CategoryId == id).ToList();
        }
    }
}