using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.Generic;
using System.Linq;

namespace Grocery.Core.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _repository;

        public ProductCategoryService(IProductCategoryRepository repository)
        {
            _repository = repository;
        }

        public ProductCategory Add(ProductCategory item)
        {
            return _repository.Add(item);
        }

        public List<ProductCategory> GetAll()
        {
            return _repository.GetAll();
        }

        public List<ProductCategory> GetAllOnCategoryId(int id)
        {
            return _repository.GetAll().Where(pc => pc.CategoryId == id).ToList();
        }
    }
}