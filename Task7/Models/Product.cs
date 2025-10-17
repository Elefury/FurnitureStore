using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Task7.Models
{
    public class Product : ICloneable
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите название продукта")]
        public string Title { get; set; }
        public string Description { get; set; }


        [Required(ErrorMessage = "Пожалуйста, введите цену")]
        public int Price { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите количество товара на складе")]
        public int Quantity { get; set; }
        public object Clone() => MemberwiseClone();
    }
}