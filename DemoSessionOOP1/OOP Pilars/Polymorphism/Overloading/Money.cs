using System;

namespace DemoSessionOOP1.OOP_Pilars.Overloading
{
    internal class Money
    {
        public Money(decimal amount, string currency)
        {
            Amount=amount;
            Currency=currency;
        }

        public decimal Amount { get; set; }
        public string Currency { get; set; }


        public static Money operator +(Money left, Money right)
        {
            if (left.Currency != right.Currency)
                throw new InvalidOperationException("Currencies do not match");

            return new Money(left.Amount + right.Amount, left.Currency);
        }

        // == !=  > <   >=  <=
        // 5 > 3 true 
        // 3 < 5 true 

        //public static bool operator ==(Money left, Money right)
        //{
        //    if (left.Currency != right.Currency)
        //        throw new InvalidOperationException("Currencies do not match");
        //    return left.Amount == right.Amount;
        //}   
        //public static bool operator !=(Money left, Money right)
        //{
        //    if (left.Currency != right.Currency)
        //        throw new InvalidOperationException("Currencies do not match");
        //    return left.Amount != right.Amount;
        //}   

    }
}
