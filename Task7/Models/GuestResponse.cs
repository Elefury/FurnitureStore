using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Task7.Models
{
    public class GuestResponse
    {
        [Required(ErrorMessage ="Пожалуйста, введите своё имя")]
        [RegularExpression("^[А-Я]+(([',. -][а-яА-Я ])?[а-яА-Я]*)*$", ErrorMessage = "Вы ввели некорректное имя")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Пожалуйста, введите email")]
        [RegularExpression(".+\\@.+\\..+", ErrorMessage = "Вы ввели некорректный email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Пожалуйста, введите телефон")]
        [RegularExpression("^\\+?[0-9]{1,3}?[-. ]?\\(?[0-9]{3}\\)?[-. ]?[0-9]{3}[-. ]?[0-9]{4}$", ErrorMessage = "Вы ввели неверный номер телефона")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Пожалуйста, укажите, примите ли участие в вечеринке")]
        public bool? WillAttend { get; set; }
        public string toString()
        {
            string res ="";

            if (WillAttend == true) { res = "придёт"; } else { res = "не придёт"; }
            return (Name+" "+ Email +" " + Phone + " " + res);
        }
    }
}