namespace DemoSessionOOP1.Types.Struct
{
    internal struct Coin
    {

        public Coin(int value, string currency)
        {

            //Console.WriteLine("Constructor With Value + Currency");
            this.value = value;    //Set Val
            this.currency=currency;  //Set Currency

        }
        public Coin(int value) : this(value, "LE")
        {
            //Console.WriteLine("Constructor With Value ");

            //this.value = value;  //Set Val
            //currency="LE";       //Set Currency

        }
        public Coin(string _currency) : this(default, _currency)
        {
            //Console.WriteLine("Constructor With  Currency");

            //this.currency=_currency;  //Set Currency
            //this.value =default;
        }


        public int value;
        public string currency;

        public override string ToString()
        {
            return $" {value} {currency}";
        }
    }
}
