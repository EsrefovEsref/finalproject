using System;
using System.Collections.Generic;

#nullable disable

namespace finalproject.Models
{
    public partial class Product
    {
        public Product()
        {
            Baglamas = new HashSet<Baglama>();
            Sebets = new HashSet<Sebet>();
        }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductPhoto { get; set; }
        public string ProductText { get; set; }
        public int? ProductPrice { get; set; }
        public int? ProductUserId { get; set; }

        public virtual User ProductUser { get; set; }
        public virtual ICollection<Baglama> Baglamas { get; set; }
        public virtual ICollection<Sebet> Sebets { get; set; }
    }
}
