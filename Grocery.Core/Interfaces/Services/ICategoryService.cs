using Grocery.Core.Models;        
using System.Collections.Generic;  

namespace Grocery.Core.Interfaces.Services
{
    // Interface is contract rules
    // This defines what the Category Service must provide
    public interface ICategoryService
    {
        // Get all categories
        // A service can add extra logic here like filtering, validation
        List<Category> GetAll();
    }
}