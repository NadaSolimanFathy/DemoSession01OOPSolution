namespace DemoSessionOOP1.OOP_Pilars.Abstraction
{
    internal abstract class Square : Shape
    {
        public Square(string color) : base(color)
        {
        }

        //
    }
    class MiniSquare : Square
    {
        public MiniSquare(string color) : base(color)
        {
        }

        public override double Area()
        {
            throw new System.NotImplementedException();
        }

        public override double Perimeter()
        {
            throw new System.NotImplementedException();
        }
    }

}
