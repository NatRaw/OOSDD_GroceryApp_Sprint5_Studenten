using Grocery.Core.Models;   
using System.Collections.Generic; 

namespace Grocery.Core.Interfaces.Repositories
{
    // An interface is like a contract.
    // It says any class that implements this interface
    // need to provide these methods.
    public interface ICategoryRepository
    {
        // Get one Category by ID.
        // Returns null if the ID does not exist because of the ?.
        Category? Get(int id);

        // Get all categories as a list.
        List<Category> GetAll();
    }
}