using InterfaceTasks.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTasks.Models
{
    class CardPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Card payment: {amount} AZN");
        }
    }
}
