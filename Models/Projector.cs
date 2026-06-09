using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APBD_Task2.Models
{
    public class Projector : Equipment
    {
        public bool HasHdmi { get; set; }

        public Projector(string name, bool hasHdmi) : base(name)
        {
            HasHdmi = hasHdmi;
        }

        public override string Description
        {
            get => $"Projector: {Name}, HDMI: {HasHdmi}";
            set { }
        }
    }
}