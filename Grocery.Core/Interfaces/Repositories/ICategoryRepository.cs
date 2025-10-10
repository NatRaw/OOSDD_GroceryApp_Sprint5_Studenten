using Grocery.Core.Models;
using System.Collections.Generic;

namespace Grocery.Core.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Category? Get(int id);
        List<Category> GetAll();
    }
}