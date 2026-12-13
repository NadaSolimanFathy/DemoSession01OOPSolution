using System;

namespace DemoSessionOOP1.DiscountSystem
{
    internal class StudentCard : DiscountCard
    {
        public decimal FlatDiscount { get; }
        public StudentCard(string ownerName, decimal flatDiscount)
            : base(ownerName, 0m)
        {


            if (flatDiscount < 0)
                throw new ArgumentException("Invalid Discount", nameof(flatDiscount));
            FlatDiscount=flatDiscount;
        }

        public override decimal ApplyDiscount(decimal price)
        {
            if (price < 0)
                throw new ArgumentException("Invalid Price", nameof(price));

            if (price <= FlatDiscount)
                return 0;

            return price-FlatDiscount;
        }

        public override string Describe()
        {
            return $"{FlatDiscount:N2} EGP Off";
        }
    }
}
