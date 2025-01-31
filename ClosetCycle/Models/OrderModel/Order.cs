using ClosetCycle.Models.Authentication;
using ClosetCycle.Models.ProductModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Models.OrderModel
{
    public class Order
    {
        [PrimaryKey, AutoIncrement]
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
        public int SellerId { get; set; } 
        public DateTime OrderDate { get; set; }
        public int BuyerId { get; set; }
        public string BuyerName { get; set; } 
        public string BuyerEmail { get; set; } 
        public string BuyerPhone { get; set; }
        public string BuyerUsername { get; set; }
        public string SellerName { get; set; }
        public string SellerEmail { get; set; } 
        public string SellerPhone { get; set; }
        public string SellerUsername { get; set; }

    }

}
