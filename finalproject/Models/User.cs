using System;
using System.Collections.Generic;

#nullable disable

namespace finalproject.Models
{
    public partial class User
    {
        public User()
        {
            Baglamas = new HashSet<Baglama>();
            Cargos = new HashSet<Cargo>();
            Products = new HashSet<Product>();
            Sebets = new HashSet<Sebet>();
        }

        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserNickname { get; set; }
        public string UserPassword { get; set; }
        public string UserRole { get; set; }

        public virtual ICollection<Baglama> Baglamas { get; set; }
        public virtual ICollection<Cargo> Cargos { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public virtual ICollection<Sebet> Sebets { get; set; }
    }
}
