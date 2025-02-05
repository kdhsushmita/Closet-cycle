using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ClosetCycle.Models.ProductModel
{
    public partial class Product : ObservableObject
    {
        [PrimaryKey, AutoIncrement]
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public string Category { get; set; }
        public string Condition { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string TargetAudience { get; set; }
        public bool ReturnPolicyYes { get; set; }
        public bool ReturnPolicyNo { get; set; }
        public int SellerId { get; set; }
        public string SellerName { get; set; }
        public int ProductRating { get; set; }
        public string PaymentOptions { get; set; }
        public bool IsFavorite { get; set; }

        [ObservableProperty]
        private string favoriteImagePath = "heart.png"; //Observable if the image changes at runtime
    }
}
