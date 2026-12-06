namespace DemoSessionOOP1.OOP_Pilars.Overloading
{
    internal class Calculator
    {



        public int Add(int x, int y)//
        {
            return x + y;
        }
        public int Add(int x, int y, int z)
        {
            return x + y + z;
        }

        public double Add(double x, double y)
        {
            return x + y;
        }
        public double Add(int x, double y)//
        {
            return x + y;
        }
        public double Add(double x, int y)//
        {
            return x + y;
        }
    }
}
