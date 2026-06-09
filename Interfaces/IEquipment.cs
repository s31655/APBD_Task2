using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APBD_Task2.Interfaces
{
    public interface IEquipment
    {
        string Description();
        bool isAvailable();
    }
}