using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class PremiumCard:Card
    {
        private decimal Limit = 5000;
        private decimal MonthlyLimit = 0;
        public PremiumCard(string cardNumber, string ownername, decimal balance, decimal annualFee):base(cardNumber,ownername,balance,annualFee)
        {
            
        }
        public override decimal WithDraw(decimal amount)
        {
            if (MonthlyLimit+amount < Limit)
            {
                Console.WriteLine($"Siz limiti kecdiniz!");
                return Balance;
            }
            decimal cashback = amount / 100 * 3;
            Balance = base.WithDraw(amount)+cashback;
            return Balance;

        }
    }
}
