using InterfaceTasks.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTasks.Models
{
    class car : IVehicle
    {
        public string brand { get ; set; }

        public void Drive()
        {
            Console.WriteLine("car can drive");
        }
    }
}
