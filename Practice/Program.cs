// Properties (auto + manual) + Encapsulation
using System;

namespace A3_Properties
{
    class Product
    {
        // Encap -> only this class can access directly
        private decimal _price = 0m;

        // Manual property
        public decimal Price
        {
            get
            {
                return _price;
            }
            set
            {
                if (value < 0m)
                {
                    Console.WriteLine("Price cannot be negative.");
                }
                else _price = value;
            }
        }

        // Auto prop
        public string Code
        {
            get; private set;
        }
        public string Title
        {
            get; set;
        }

        // readonly prop
        public string Category
        {
            get;
        }

        //static prop
        public static string StoreName
        {
            get; private set;
        } = "Campus Shop";

        public Product(string code, string title, string category)
        {
            Code = code;
            Title = title;
            Category = category;
        }

        public void Show()
        {
            Console.WriteLine($"{Code} - {Title} ({Category}) | Price={Price} | Store={StoreName}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Product p = new Product("P-10", "Notebook", "Stationery");
            p.Price = 50m;
            p.Show();

            p.Title = "HSC Science";

            p.Price = -5m; // invalid -> message, unchanged
            p.Show();

            Console.ReadKey();
        }
    }
}