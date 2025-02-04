using SQLite;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ClosetCycle.Models.ProductModel
{
    public class FavoriteModel 
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }  
        public int UserId { get; set; } 
        public int ProductId { get; set; }  
        public string ProductName { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
    }
}
