using InterfaceTasks.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTasks.Models
{
    class cat : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("miyau");
    }
};
}
