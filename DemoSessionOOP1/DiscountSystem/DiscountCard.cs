using System;

namespace DemoSessionOOP1.DiscountSystem
{
    internal class DiscountCard
    {
        public DiscountCard(string ownerName, decimal discountRate)
        {

            if (string.IsNullOrWhiteSpace(ownerName))
                throw new ArgumentException("Owner Name Is Required", nameof(ownerName));

            //0.20    0 ----- 1 
            if (discountRate < 0 || discountRate>1)
                throw new ArgumentException("Invalid Discount Rate", nameof(discountRate));

            OwnerName=ownerName;
            DiscountRate=discountRate;
        }

        public string OwnerName { get; set; } = default!;
        public decimal DiscountRate { get; protected set; }


        public virtual decimal ApplyDiscount(decimal price)
        {
            if (price< 0)
                throw new ArgumentException("Invalid  Price", nameof(price));

            return price -(price*DiscountRate);

        }


        public virtual string Describe()
        {
            return $"Discount Rate {DiscountRate:P0} Off";
        }
    }
}
