using DemoSession01OOP.Struct;

namespace DemoSession01OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Coin coin;
            //Declare Variable From TypeCoin

            //8 bytes at stack
            // 4 --> int value
            // 4 --> ref string "Currency"


            coin = new Coin();
            //new --> Select | Call Constructor
            //Console.WriteLine(coin);
            //() : Default Parameterless Constructor
            // value = 0 
            //currency = null

            Console.WriteLine(coin.value);
            Console.WriteLine(coin.currency);
            Console.WriteLine(coin);

        }
    }
}
