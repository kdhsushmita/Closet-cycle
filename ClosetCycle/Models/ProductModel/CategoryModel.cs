using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Models.ProductModel
{
    public class CategoryModel
    {
        [PrimaryKey, AutoIncrement]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryImagePath { get; set; }
    }

}
