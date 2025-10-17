using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Task7.Models
{
    public class Order
    {
        public int Id
        { get; set; }
        public int IdCust
        { get; set; }

        public List<Product> orders { get; set; }

        public int Price { get; set; }

        public DateTime DateTime { get; set; }
        
        public Order() { 
            orders = new List<Product>();
        }
    }
}