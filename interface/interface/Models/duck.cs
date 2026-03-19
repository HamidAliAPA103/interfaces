using InterfaceTasks.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTasks.Models
{
    class duck : IFlyable, ISwimmable
    {
        public void Fly()
        {
            Console.WriteLine("duck can flying");
        }

        public void Swim()
        {
            Console.WriteLine("duck can swiming");
        }
    }
}
