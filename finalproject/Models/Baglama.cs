using System;
using System.Collections.Generic;

#nullable disable

namespace finalproject.Models
{
    public partial class Baglama
    {
        public int BaglamaId { get; set; }
        public int? BaglamaProductId { get; set; }
        public string BaglamaColor { get; set; }
        public int? BaglamaCount { get; set; }
        public int? BaglamaCargoId { get; set; }
        public int? BaglamaUserId { get; set; }

        public virtual Cargo BaglamaCargo { get; set; }
        public virtual Product BaglamaProduct { get; set; }
        public virtual User BaglamaUser { get; set; }
    }
}
