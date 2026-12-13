namespace DemoSessionOOP1.OOP_Pilars.Abstraction
{

    //class : class --> Inherit
    //class : interface --> Implement
    //class : abstract  -->  Inherit & Implement
    internal class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle(string color, double h, double w)
            : base(color)
        {
            Width=w;
            Height=h;
        }

        public override double Area()
        {
            return Width*Height;
        }

        public override double Perimeter()
        {
            return 2*(Width+Height);
        }
    }
}
