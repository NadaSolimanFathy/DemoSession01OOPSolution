namespace DemoSessionOOP1.DiscountSystem
{
    internal class GoldCard : DiscountCard
    {
        public GoldCard(string ownerName) :
            base(ownerName, 0.20m)
        {
        }
    }
}
