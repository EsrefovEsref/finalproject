using System;
using System.Collections.Generic;

#nullable disable

namespace finalproject.Models
{
    public partial class Sebet
    {
        public int SebetId { get; set; }
        public int? SebetProductId { get; set; }
        public int? SebetUserId { get; set; }
        public string SebetColor { get; set; }
        public int? SebetCount { get; set; }

        public virtual Product SebetProduct { get; set; }
        public virtual User SebetUser { get; set; }
    }
}
