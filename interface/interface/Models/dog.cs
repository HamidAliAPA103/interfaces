using InterfaceTasks.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTasks.Models
{
    class dog : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("hav hav");
    }
}
}
