using Grocery.Core.Interfaces.Repositories; 
using Grocery.Core.Interfaces.Services;    
using Grocery.Core.Models;                 
using System.Collections.Generic;         

namespace Grocery.Core.Services
{
    // Service is business logic layer
    // This class implements the ICategoryService contract
    public class CategoryService : ICategoryService
    {
        // Field to hold the repository
        // readonly is can only be set in the constructor
        private readonly ICategoryRepository _repository;

        // Constructor the repository is injected here
        // Dependency Injection the service doent create the repository itself,
        // it's given to it when the app starts registered in MauiProgram.cs
        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        // Implements the GetAll() method from ICategoryService
        // Simply asks the repository for all categories and returns them
        public List<Category> GetAll()
        {
            return _repository.GetAll();
        }
    }
}