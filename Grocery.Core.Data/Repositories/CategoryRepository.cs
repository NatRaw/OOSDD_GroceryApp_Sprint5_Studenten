using Grocery.Core.Models;
using Grocery.Core.Interfaces.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace Grocery.Core.Data.Repositories
{
    // This class is the repository for categories
    // A repository is like a "data storage class" that
    // knows how to get, add, or update data.
    public class CategoryRepository : ICategoryRepository
    {
        // A private list of categories that acts like a fake database
        private readonly List<Category> categories;

        // Constructor runs when you create a new CategoryRepository
        public CategoryRepository()
        {
            // Initialize the database with some sample categories
            categories = new()
            {
                new Category(1, "Groente"),
                new Category(2, "Bakkerij"),
                new Category(3, "Zuivel"),
                new Category(4, "Conserven"),
                new Category(5, "Ontbijt")
            };
        }

        // Finds a category by its ID
        // Returns null if not found because of the ? after Category
        public Category? Get(int id)
        {
            // FirstOrDefault = return the first match, or null if none
            return categories.FirstOrDefault(c => c.Id == id);
        }

        // Returns all categories in the list
        public List<Category> GetAll()
        {
            return categories;
        }
    }
}