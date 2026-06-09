using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APBD_Task2.Models
{
    public class Camera : Equipment
    {
        public int Resolution { get; set; }

        public Camera(string name, int resolution) : base(name)
        {
            Resolution = resolution;
        }

        public override string Description
        {
            get => $"Camera: {Name}, Resolution: {Resolution}";
            set { }
        }
    }
}