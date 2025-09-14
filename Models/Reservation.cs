using System;
using System.Collections.Generic;

namespace Go_express.Models
{
    public partial class Reservation
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Discount { get; set; }
        public double NetPrice { get; set; }
        public int Number { get; set; }
        public int Id { get; set; }

        public virtual Members IdNavigation { get; set; }
        public virtual Trips NumberNavigation { get; set; }
    }
}
