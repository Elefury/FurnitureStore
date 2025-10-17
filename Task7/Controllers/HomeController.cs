using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Task7.Models;
using Task7.Properties;


namespace Task7.Controllers
{
   
    public class HomeController : Controller
    {
        // GET: Home
        public ViewResult Index()
        {
            
            List<Product> basket = new List<Product>();
            Session["basket"] = basket;
            Session["price"] = "0";
            
                int hour = DateTime.Now.Hour;
                ViewBag.Greeting = hour < 12 ? "Доброе утро" : "Добрый день";

            
         

            return View();

        }

        [HttpGet]
        public ViewResult RsvpForm()
        {
            return View();
        }

        [HttpPost]
        public ViewResult RsvpForm(User guestResponse)
        {
            if (ModelState.IsValid)
            {
                User u = new Models.User();
                u.Name = guestResponse.Name;
                u.Surname = guestResponse.Surname;
                u.Patronymic = guestResponse.Patronymic;
                u.Email = guestResponse.Email;
                u.Phone = guestResponse.Phone;
                u.Password = guestResponse.Password;
                
                string str = System.Configuration.ConfigurationManager.ConnectionStrings["myDB"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(str))
                {
                    connection.Open();

                    string sql1 = "select * from Пользователи";
                    SqlCommand cmd1 = new SqlCommand(sql1, connection);
                    SqlDataReader reader1 = cmd1.ExecuteReader();
                    while (reader1.Read())
                    {
                        if (guestResponse.Email == reader1["Email"].ToString())
                        {
                            ViewBag.Error = "Пользователь с таким E-mail уже существует.";
                            return View();
                        }
                    }
                }

                using (SqlConnection connection1 = new SqlConnection(str))
                {
                    connection1.Open();
                    string sql = "INSERT INTO Пользователи (IsAdmin, Name, Surname,Patronymic, Email, Phone,Password) VALUES (@value0, @value1, @value2, @value3, @value4, @value5, @value6)";
                    using (SqlCommand command = new SqlCommand(sql, connection1))
                    {
                        command.Parameters.AddWithValue("@value0", 0);
                        command.Parameters.AddWithValue("@value1", guestResponse.Name);
                        command.Parameters.AddWithValue("@value2", guestResponse.Surname);
                        command.Parameters.AddWithValue("@value3", guestResponse.Patronymic);
                        command.Parameters.AddWithValue("@value4", guestResponse.Email);
                        command.Parameters.AddWithValue("@value5", guestResponse.Phone);
                        command.Parameters.AddWithValue("@value6", guestResponse.Password);
                        command.ExecuteNonQuery();
                    }

                }
                this.Session["user"] = u;
                this.Session["IsAdmin"] = false;

                return View("Page",u);
            }
            
            return View();
        }

        [HttpGet]
        public ViewResult Login()
        {
            return View();
        }

        [HttpPost]
        public ViewResult Login(string email, string password)
        {
            User u = new Models.User();
            if (ModelState.IsValid)
            {
                string str = System.Configuration.ConfigurationManager.ConnectionStrings["myDB"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(str))
                {
                    connection.Open();
                    string sql1 = "select * from Пользователи";
                    SqlCommand cmd1 = new SqlCommand(sql1, connection);
                    SqlDataReader reader1 = cmd1.ExecuteReader();
                    while (reader1.Read())
                    {
                        
                        if (email == reader1["Email"].ToString()& password == reader1["Password"].ToString())
                        {
                            

                            {
                                u.Id = (int)reader1["ID"];
                                u.IsAdmin = reader1["IsAdmin"].ToString() == "True" ? true : false;
                                u.Name = reader1["Name"].ToString();
                                u.Surname = reader1["Surname"].ToString();
                                u.Patronymic = reader1["Patronymic"].ToString();
                                u.Email = reader1["Email"].ToString();
                                u.Phone = reader1["Phone"].ToString();
                                u.Password = reader1["Password"].ToString();


                                

               

                              if (reader1["IsAdmin"].ToString() == "True") { this.Session["IsAdmin"] = true; } else { this.Session["IsAdmin"] = false; }


                                this.Session["user"] = u;
                                return View("Page",u);
                            }
                        }
                        

                    };
                }
            }
            ViewBag.Error = "Неверный логин или пароль.";
            return View();


        }
        [HttpGet]
        public ViewResult Menu() {
            List<Product> products1 = Session["products"] as List<Product>;
            List<BasketProduct> meta = new List<BasketProduct>();
            if (products1 != null) {
                this.TempData["products"] = products1;
                return View(); }

            List<Product> products = new List<Product>();
        string str = System.Configuration.ConfigurationManager.ConnectionStrings["myDB"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("Select * From [Список товаров]", connection);
    SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if ((int)reader["Quantity"] != 0)
                    {
                        Product product = new Product()
                        {

                            Id = (int)reader["Id"],
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = (int)reader["Price"],
                            Quantity = (int)reader["Quantity"],
                        }; products.Add(product);

                        BasketProduct bp = new BasketProduct()
                        {

                            Id = (int)reader["Id"],

                            Quantity = (int)reader["Quantity"],
                        }; meta.Add(bp);

                    }
                    
                }
            }
            
            this.TempData["products"] = products;
            this.Session["products"] = products;
        
             this.Session["metaproducts"] = meta; 
            
    return View();
        }



       

        [HttpGet]
        public ViewResult One(int id)
        {
            int counter = 0;
            List<Product> products1 = new List<Product>();
            List<Product> products = Session["products"] as List<Product>;
            int pr = int.Parse(Session["price"].ToString());
            if (!(Session["basket"] is List<Product> basket)) { basket = new List<Product>(); }
            for(int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {

                    if (products[i].Quantity != 0)
                    {
                        products[i].Quantity--;
                        pr += products[i].Price;
                        products1.Add(products[i]);
                        if (basket != null)
                        {
                            for (int j = 0; j < basket.Count; j++)
                            {
                                if (basket[j].Id == id) { basket[j].Quantity++; counter++; break; }
                            }
                        }

                        if(counter == 0)
                        {
                            Product product = new Product()
                            {

                                Id = products[i].Id,
                                Title = products[i].Title,
                                Price = products[i].Price,
                                Quantity = 1,
                            }; basket.Add(product);
                        }

                            break;
                    }

                    this.Session["basket"] = basket;
                    products1.Add(products[i]);
                    break;
                }
            }




            this.Session["price"] = pr;
            this.Session["products"] = products;
            this.TempData["product"] = products1;
            return View();
        }

        public ActionResult BestBook()
        {
            return PartialView();
        }

        [HttpGet]
        public ViewResult Page()
        {
            User u = Session["user"] as Task7.Models.User;
            return View("Page",u);
        }

  


        [HttpGet]
        public ViewResult Two(int id)
        {
           
            int counter = 0;
            List<Product> products1 = new List<Product>();
            List<Product> products = Session["products"] as List<Product>;
            List<BasketProduct> metaproducts = Session["metaproducts"] as List<BasketProduct>;
            List<Product> basket = Session["basket"] as List<Product>;
            User u = Session["user"] as Task7.Models.User;
           
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id )
                {
                    int pr = int.Parse(Session["price"].ToString());
                    if (metaproducts[i].Quantity > products[i].Quantity)
                    {
                        products[i].Quantity++;
                        pr -= products[i].Price;
                        for (int j = 0; j < basket.Count; j++)
                        {
                            if (basket[j].Id == id) { basket[j].Quantity--; counter++; break; }
                        }
                    }
                        products1.Add(products[i]);
                       

                     
                    this.Session["price"] = pr;
                    this.Session["products"] = products;
                    this.Session["basket"] = basket;
            
                    break;
                }
               
            }






            this.TempData["product"] = products1;
            return View();
        }
        [HttpGet]
        public ViewResult Basket()
        {

            return View();
        }

        [HttpGet]
        public ViewResult Thanks()
        {
       User u = Session["user"] as Task7.Models.User;
            List<Product> basket = Session["basket"] as List<Product>;
            List<Product> products = Session["products"] as List<Product>;
            string str = System.Configuration.ConfigurationManager.ConnectionStrings["myDB"].ConnectionString;
            int ai = 0;
            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();

                string sql = "INSERT INTO Заказы (IdCust, Price, DateTime) VALUES (@value0, @value1, @value2)";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@value0", u.Id);
                    command.Parameters.AddWithValue("@value1", int.Parse(Session["price"].ToString()));
                    command.Parameters.AddWithValue("@value2", DateTime.Now);
                    command.ExecuteNonQuery();

                } }
            using (SqlConnection connection = new SqlConnection(str))
            {

                connection.Open();
                string sql11 = "select Id from Заказы order by Id";
                SqlCommand cmd11 = new SqlCommand(sql11, connection);
                SqlDataReader reader11 = cmd11.ExecuteReader();
                while (reader11.Read())
                { ai = (int)reader11["Id"];
                } }
            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();
                string sql3 = "INSERT INTO [Заказы по продуктам] (IdOrder, IdProduct, Quantity) VALUES (@value1, @value2,@value3)";
                for(int i = 0; i < basket.Count; i++) {

                    using (SqlCommand command = new SqlCommand(sql3, connection))
                    {
                        command.Parameters.AddWithValue("@value1", ai);
                        command.Parameters.AddWithValue("@value2", basket[i].Id);
                        command.Parameters.AddWithValue("@value3", basket[i].Quantity);
                        command.ExecuteNonQuery();

                    }

                }
            }

            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();
                string sql3 = "Update [Список товаров] set Quantity = @value1 where Id=@value2";
                for (int i = 0; i < products.Count; i++)
                {

                    using (SqlCommand command = new SqlCommand(sql3, connection))
                    {
                        command.Parameters.AddWithValue("@value1", products[i].Quantity);
                        command.Parameters.AddWithValue("@value2", products[i].Id);
                        command.ExecuteNonQuery();

                    }

                }
            }

            return View();
        }
        [HttpGet]
        public ViewResult Admin()
        {

            List<Product> products1 = Session["aproducts"] as List<Product>;
            List<BasketProduct> meta = new List<BasketProduct>();
            if (products1 != null)
            {
                this.TempData["aproducts"] = products1;
                return View();
            }

            List<Product> products = new List<Product>();
            string str = System.Configuration.ConfigurationManager.ConnectionStrings["myDB"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("Select * From [Список товаров]", connection);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if ((int)reader["Quantity"] != 0)
                    {
                        Product product = new Product()
                        {

                            Id = (int)reader["ID"],
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = (int)reader["Price"],
                            Quantity = (int)reader["Quantity"],
                        }; products.Add(product);

                        BasketProduct bp = new BasketProduct()
                        {

                            Id = (int)reader["ID"],

                            Quantity = (int)reader["Quantity"],
                        }; meta.Add(bp);

                    }

                }
            }

            this.Session["aproducts"] = products;

            this.Session["metaproducts"] = meta;

            return View();
        }


        [HttpGet]
        public ViewResult One1(int id)
        {
            List<Product> products1 = new List<Product>();
            List<Product> products = Session["aproducts"] as List<Product>;
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    if (products[i].Quantity != 0)
                    {
                        products[i].Quantity--;
                        products1.Add(products[i]);
                        break;
                    }}
            }
            this.Session["aproducts"] = products;
            this.TempData["product"] = products1;
            return View("One");
        }

        [HttpGet]
        public ViewResult Two1(int id)
        {
            List<Product> products1 = new List<Product>();
            List<Product> products = Session["aproducts"] as List<Product>;
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                        products[i].Quantity++;
                   
                    products1.Add(products[i]);
                    this.Session["aproducts"] = products;
                    break;
                }

            }

         this.TempData["product"] = products1;
            return View("Two");
        }



        [HttpGet]
        public ViewResult Thanks1()
        {

            List<Product> products = Session["aproducts"] as List<Product>;
            string str = System.Configuration.ConfigurationManager.ConnectionStrings["myDB"].ConnectionString;
            
            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();
                string sql3 = "Update [Список товаров] set Quantity = @value1 where Id=@value2";
                for (int i = 0; i < products.Count; i++)
                {

                    using (SqlCommand command = new SqlCommand(sql3, connection))
                    {
                        command.Parameters.AddWithValue("@value1", products[i].Quantity);
                        command.Parameters.AddWithValue("@value2", products[i].Id);
                        command.ExecuteNonQuery();

                    }

                }
            }

            return View("Thanks");
        }

        [HttpGet]
        public ViewResult Add()
        {
            return View();
        }

        [HttpPost]
        public ViewResult Add(Product guestResponse)
        {
            if (ModelState.IsValid)
            {
                Product u = new Models.Product();
                u.Title = guestResponse.Title;
                u.Description = guestResponse.Description;
                u.Price = guestResponse.Price;
                u.Quantity = guestResponse.Quantity;
                List<Product> products = Session["aproducts"] as List<Product>;
                products.Add(u);
                this.Session["aproducts"] = products;
                string str = System.Configuration.ConfigurationManager.ConnectionStrings["myDB"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(str))
                {
                    connection.Open();

                    string sql1 = "select * from [Список товаров]";
                    SqlCommand cmd1 = new SqlCommand(sql1, connection);
                    SqlDataReader reader1 = cmd1.ExecuteReader();
                    while (reader1.Read())
                    {
                        if (guestResponse.Title == reader1["Title"].ToString())
                        {
                            return View();
                        }
                    }
                }

                using (SqlConnection connection1 = new SqlConnection(str))
                {
                    connection1.Open();
                    string sql = "INSERT INTO [Список товаров] (Title, Description, Price,Quantity) VALUES (@value0, @value1, @value2, @value3)";
                    using (SqlCommand command = new SqlCommand(sql, connection1))
                    {
                        command.Parameters.AddWithValue("@value0", guestResponse.Title);
                        command.Parameters.AddWithValue("@value1", guestResponse.Description);
                        command.Parameters.AddWithValue("@value2", guestResponse.Price);
                        command.Parameters.AddWithValue("@value3", guestResponse.Quantity);
                        command.ExecuteNonQuery();
                    }

                }

                return View("Admin");
            }
            return View();
        }


        [HttpGet]
        public ViewResult Ord()
        {

            List<Order> orders = new List<Order>();
            string str = System.Configuration.ConfigurationManager.ConnectionStrings["myDB"].ConnectionString;
            
            
            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("Select * From Заказы", connection);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                 
                        Order product = new Order()
                        {

                            Id = (int)reader["ID"],
                            IdCust = (int)reader["IdCust"],
                            Price = (int)reader["Price"],
                            DateTime = (DateTime)reader["DateTime"]
                        }; orders.Add(product); 

                    

                }
            }

            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("Select * From [Заказы по продуктам]", connection);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    for (int j = 0; j<orders.Count;j++) {

                        if (orders[j].Id == (int)reader["IdOrder"])
                        {
                            Product product = new Product()
                            {

                                Id = (int)reader["IdProduct"],
                                Title = "пусто",
                                Quantity = (int)reader["Quantity"],
                                Price = 0
                            
                            }; orders[j].orders.Add(product);
                        }

                    } }

                }

            using (SqlConnection connection = new SqlConnection(str))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("Select * From [Список товаров]", connection);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    for (int j = 0; j < orders.Count; j++)
                    {
                        for (int k = 0; k < orders[j].orders.Count; k++)
                        {

                            if (orders[j].orders[k].Id == (int)reader["ID"])
                            {
                                Product product = new Product()
                                {

                                    Id = (int)reader["ID"],
                                    Title = reader["Title"].ToString(),
                                    Description = reader["Description"].ToString(),
                                    Price = (int)reader["Price"],
                                    Quantity = (int)reader["Quantity"],

                                }; orders[j].orders[k].Title=product.Title;
                            }
                        }

                    }
                }

            }
            Session["orders"] = orders;
            return View();


        }

    }
}