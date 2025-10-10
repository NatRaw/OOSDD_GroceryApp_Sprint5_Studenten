using CommunityToolkit.Mvvm.ComponentModel;

namespace Grocery.Core.Models
{
    public partial class Product : Model
    {
        [ObservableProperty]
        public int stock;
        public DateOnly ShelfLife { get; set; }
        
        //new field for price UC14
        public decimal Price { get; set; }
        public Product(int id, string name, int stock) : this(id, name, stock, default, 0m) { }

        public Product(int id, string name, int stock, DateOnly shelfLife, decimal price) : base(id, name) 
        {
            Stock = stock;
            ShelfLife = shelfLife;
            Price = price; //UC14 constructor with price Use parameter price, and not property Price
        }
        public override string? ToString()
        {
            return $"{Name} - {Stock} op voorraad";
        }
    }
}
