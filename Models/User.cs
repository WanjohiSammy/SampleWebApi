using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace WebApplication10.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IList<string> Emails { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}