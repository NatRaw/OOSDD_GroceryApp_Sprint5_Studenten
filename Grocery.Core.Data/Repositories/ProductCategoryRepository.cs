using Grocery.Core.Models;
using Grocery.Core.Interfaces.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace Grocery.Core.Data.Repositories
{
    // This repository manages ProductCategory objects
    // A ProductCategory is the link between a Product and a Category
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        // Private list that stores all ProductCategory relationships
        private readonly List<ProductCategory> productCategories;

        // Constructor runs when the repository is created
        // Needs ProductRepository and CategoryRepository to fetch real products and categories
        public ProductCategoryRepository(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            // Get all products and categories from their repositories
            var products = productRepository.GetAll();
            var categories = categoryRepository.GetAll();

            // Build a list of ProductCategory links
            productCategories = new()
            {
                // example Product with ID 1 belongs to Category with ID 3 Zuivel
                new ProductCategory(1, 3, 1)
                {
                    Product = products.FirstOrDefault(p => p.Id == 1), // Find product with ID 1
                    Category = categories.FirstOrDefault(c => c.Id == 3) // Find category with ID 3
                },
                // Product with ID 2 belongs to Category with ID 3 Zuivel
                new ProductCategory(2, 3, 2)
                {
                    Product = products.FirstOrDefault(p => p.Id == 2),
                    Category = categories.FirstOrDefault(c => c.Id == 3)
                },
                // Product with ID 3 belongs to Category with ID 2 Bakkerij
                new ProductCategory(3, 2, 3)
                {
                    Product = products.FirstOrDefault(p => p.Id == 3),
                    Category = categories.FirstOrDefault(c => c.Id == 2)
                },
                // Product with ID 4 belongs to Category with ID 5 Ontbijt
                new ProductCategory(4, 5, 4)
                {
                    Product = products.FirstOrDefault(p => p.Id == 4),
                    Category = categories.FirstOrDefault(c => c.Id == 5)
                }
            };
        }

        // Add a new ProductCategory to the list
        public ProductCategory Add(ProductCategory item)
        {
            productCategories.Add(item);
            return item; // Return the item we just added
        }

        // Get all ProductCategory relations
        public List<ProductCategory> GetAll()
        {
            return productCategories;
        }
    }
}