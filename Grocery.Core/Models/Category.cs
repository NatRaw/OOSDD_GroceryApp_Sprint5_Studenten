namespace Grocery.Core.Models
{
    // This class represents a Category such as Groente, Bakkerij
    // It inherits from Model so it already has properties like id and Name
    public class Category : Model
    {
        // Constructor: runs when you create a new Category object
        // Takes an id like 1 and a "name" like Groente
        // and passes them to the base class Model to handle
        public Category(int id, string name) : base(id, name)
        {
            // Nothing here, just calling constructor
        }
    }
}