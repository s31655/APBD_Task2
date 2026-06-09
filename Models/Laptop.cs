using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APBD_Task2.Models
{
    public class Laptop : Equipment
    {
        public int RAM { get; set; }

        public Laptop(string name, int ram) : base(name)
        {
            RAM = ram;
        }

        public override string Description
        {
            get => $"Laptop: {Name}, RAM: {RAM}";
            set { }
        }
    }
}