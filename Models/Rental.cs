using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APBD_Task2.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public User User { get; set; }
        public Equipment Equipment { get; set; }

        public Rental(int id, User user, Equipment equipment)
        {
            Id = id;
            User = user;
            Equipment = equipment;
        }
    }
}
