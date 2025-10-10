namespace Grocery.Core.Models
{
    // ProductCategory link/relationship between a Product and a Category
    // Example Melk Product belongs to Zuivel Category
    public class ProductCategory : Model
    {
        // Foreign key values just the IDs
        public int CategoryId { get; set; } // Which Category it belongs to
        public int ProductId { get; set; }  // Which Product is linked

        // Constructor: called when making a new ProductCategory object
        // id = unique ID for this link
        // categoryId is which Category this link is for
        // productId is which Product this link is for
        //base(id, "")" calls the base Model constructor with id and empty name (name not needed here)
        public ProductCategory(int id, int categoryId, int productId) : base(id, "")
        {
            CategoryId = categoryId;
            ProductId = productId;
        }

        // Navigation properties (optional, can be null = "?")
        // These hold the full Product or Category object, not just the IDs
        public Product? Product { get; set; }
        public Category? Category { get; set; }
    }
}