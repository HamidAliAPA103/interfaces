using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTasks.interfaces
{
    interface IVehicle
    {
        public string brand { get; set; }
        void Drive();
    }
}
