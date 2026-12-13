using System;

namespace DemoSessionOOP1.OOP_Pilars.Abstraction
{
    internal abstract class Shape
    {
        //Fully Imp
        public string Color { get; protected set; }

        protected Shape(string color)
        {
            Color=color;
        }

        //abstract
        public abstract double Area();
        //abstract
        public abstract double Perimeter();

        //virtual
        public virtual void Describe()
        {
            Console.WriteLine($"I Am Parent [Shape] With Color {Color}");
        }
        public void Dispaly()
        {
            Console.WriteLine($"[{GetType().Name}] , Color = {Color}");
            Console.WriteLine($"Area = {Area():F2}");
            Console.WriteLine($"Perimeter = {Perimeter():F2}");
        }

    }
}
