using System;
using System.Collections.Generic;

#nullable disable

namespace finalproject.Models
{
    public partial class Cargo
    {
        public Cargo()
        {
            Baglamas = new HashSet<Baglama>();
        }

        public int CargoId { get; set; }
        public DateTime? CargoDate { get; set; }
        public int? CargoUserId { get; set; }
        public int? CargoLevelId { get; set; }

        public virtual Level CargoLevel { get; set; }
        public virtual User CargoUser { get; set; }
        public virtual ICollection<Baglama> Baglamas { get; set; }
    }
}
