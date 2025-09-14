using System;
using System.Collections.Generic;

namespace Go_express.Models
{
    public partial class Members
    {
        public Members()
        {
            Reservation = new HashSet<Reservation>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string AddressDetails { get; set; }
        public string Moblie { get; set; }
        public string Phone { get; set; }
        public string EMail { get; set; }
        public string Nationality { get; set; }

        public virtual ICollection<Reservation> Reservation { get; set; }
    }
}
