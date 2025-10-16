using System.Collections.Generic;

namespace WebApplication10.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<string> SomeList { get; set; }
        public virtual User User { get; set; }
    }
}