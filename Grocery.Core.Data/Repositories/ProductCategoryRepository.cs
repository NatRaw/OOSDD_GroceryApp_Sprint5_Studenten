using Grocery.Core.Models;
using Grocery.Core.Interfaces.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace Grocery.Core.Data.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly List<ProductCategory> productCategories;

        public ProductCategoryRepository(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            var products = productRepository.GetAll();
            var categories = categoryRepository.GetAll();

            productCategories = new()
            {
                new ProductCategory(1, 3, 1)
                {
                    Product = products.FirstOrDefault(p => p.Id == 1),
                    Category = categories.FirstOrDefault(c => c.Id == 3)
                },
                new ProductCategory(2, 3, 2)
                {
                    Product = products.FirstOrDefault(p => p.Id == 2),
                    Category = categories.FirstOrDefault(c => c.Id == 3)
                },
                new ProductCategory(3, 2, 3)
                {
                    Product = products.FirstOrDefault(p => p.Id == 3),
                    Category = categories.FirstOrDefault(c => c.Id == 2)
                },
                new ProductCategory(4, 5, 4)
                {
                    Product = products.FirstOrDefault(p => p.Id == 4),
                    Category = categories.FirstOrDefault(c => c.Id == 5)
                }
            };
        }

        public ProductCategory Add(ProductCategory item)
        {
            productCategories.Add(item);
            return item;
        }

        public List<ProductCategory> GetAll()
        {
            return productCategories;
        }
    }
}