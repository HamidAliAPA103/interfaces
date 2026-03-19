using InterfaceTasks.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTasks.Models
{
    class CashPayment : IPayment
    {
      

        public void Pay(double amount)
        {
            Console.WriteLine($"Cash payment: {amount} AZN");
        }
    }
}
