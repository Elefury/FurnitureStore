using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Task7.Models
{
    public class User
    {
        public int Id
        { get; set; }

        public bool? IsAdmin { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите своё имя")]
        [RegularExpression("^[А-Я]+(([',. -][а-яА-Я ])?[а-яА-Я]*)*$", ErrorMessage = "Вы ввели некорректное имя")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите свою фамилию")]
        [RegularExpression("^[А-Я]+(([',. -][а-яА-Я ])?[а-яА-Я]*)*$", ErrorMessage = "Вы ввели некорректную фамилию")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите своё отчество")]
        [RegularExpression("^[А-Я]+(([',. -][а-яА-Я ])?[а-яА-Я]*)*$", ErrorMessage = "Вы ввели некорректное отчество")]
        public string Patronymic { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите Email")]
        [RegularExpression(".+\\@.+\\..+", ErrorMessage = "Вы ввели некорректный email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите телефон")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите пароль")]
        [RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$", ErrorMessage = "Пароль должен состоять минимум из 8 символов и иметь хотя бы одну цифру, заглавную букву и специальный символ")]
        public string Password { get; set; }
    }
}