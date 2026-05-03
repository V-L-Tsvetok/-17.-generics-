using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_1
{
    class Account <T>
    {
        private T NumberAccount { get; set; }
        private double BalanceAccount { get; set; }
        private string FullName { get; set; }

        public string GetInfo()
        {
            return $"{NumberAccount} {BalanceAccount} {FullName}";
        }

        public void Input()
        {
            Console.WriteLine("Введите номер");
            string stringNum = Console.ReadLine();
            NumberAccount = (T)Convert.ChangeType(stringNum, typeof(T));
            Console.WriteLine("Введите баланс");
            BalanceAccount = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите ФИО владельца");
            FullName = Console.ReadLine();
        }
    }
}
