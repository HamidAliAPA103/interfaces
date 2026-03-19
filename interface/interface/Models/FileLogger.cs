using InterfaceTasks.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTasks.Models
{
    class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"{message} admin qiymei deyisdi");
        }
    }
}
