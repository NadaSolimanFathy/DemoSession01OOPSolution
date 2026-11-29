namespace DemoSession01OOP.Struct
{
    internal struct Coin
    {

        public int value;
        public string currency;

        public override string ToString()
        {
            return $"--- {value} {currency}";
        }
    }
}
