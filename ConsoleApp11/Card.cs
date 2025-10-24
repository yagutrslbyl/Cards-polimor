using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Card
    {
        public string CardNumber { get; }
        public string OwnerName { get; set; }
        protected decimal Balance { get; set; }
        protected decimal AnnualFee { get; set; }

        public Card(string cardNumber,string ownername, decimal balance, decimal annualFee )
        {
            CardNumber = cardNumber;
            OwnerName = ownername;
            Balance = balance;
            AnnualFee = annualFee;

        }
        public void Deposit(decimal amount)
        {
            Balance += amount;
            Console.WriteLine(Balance);
        }

        public virtual decimal WithDraw(decimal amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("insufficient balance");
                return Balance;
            }
            else 
            {
                return Balance -= amount;
            }
        }
        protected decimal balance;

        public decimal GetBalance()
        {
            return balance;
        }


    }
}
