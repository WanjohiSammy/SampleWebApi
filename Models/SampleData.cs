using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication10.Models
{
    public static class SampleData
    {
        private static IList<User> _users;
        private static IList<Product> _products;

        public static IList<User> Users
        {
            get
            {
                if (_users == null)
                {
                    InitializeSampleData();
                }
                return _users;
            }
        }
        public static IList<Product> Products
        {
            get
            {
                if (_products == null)
                {
                    InitializeSampleData();
                }
                return _products;
            }
        }
        private static void InitializeSampleData()
        {
            _users = new List<User>
            {
                new User
                {
                    Id = 1,
                    Name = "Alice",
                    Emails = new List<string> { "1@em.com", "3@em.com" }
                },
                new User
                {
                    Id = 2,
                    Name = "Bob",
                    Emails = new List<string> { "2@em.com", "4@em.com" }
                },
                new User
                {
                    Id = 3,
                    Name = "Charlie",
                    Emails = new List<string> { "5@em.com", "6@em.com" }
                }
            };

            _products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Product 1",
                    SomeList = new List<string> { "str1", "str2" },
                    User = _users[0]
                },
                new Product
                {
                    Id = 2,
                    Name = "Product 2",
                    SomeList = new List<string> { "str3", "str4", "str5" },
                    User = _users[0]
                },
                new Product
                {
                    Id = 3,
                    Name = "Product 3",
                    SomeList = new List<string> { "str6" },
                    User = _users[1]
                },
                new Product
                {
                    Id = 4,
                    Name = "Product 4",
                    SomeList = new List<string> { "str7", "str8" },
                    User = _users[2]
                }
            };

            _users[1].Products = new List<Product> { _products[2] };
            _users[2].Products = new List<Product> { _products[3] };
            _users[0].Products = new List<Product> { _products[0], _products[1] };
        }
    }
}