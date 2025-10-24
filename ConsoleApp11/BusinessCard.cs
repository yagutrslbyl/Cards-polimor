using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class BusinessCard:Card
    {
        public BusinessCard(string cardNumber, string ownername, decimal balance, decimal annualFee): base(cardNumber,ownername,balance,annualFee)
        {
            
        }
        public override decimal WithDraw(decimal amount)
        {
            decimal cashback = amount / 100 * 2;
            Balance = base.WithDraw(amount) + cashback - 2;
            return Balance;
        }
    }

}
