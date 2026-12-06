using System;

namespace DemoSessionOOP1.OOP_Pilars.Polymorphism.Seales
{
    internal class Parent
    {
        public virtual int X { get; set; }
        public virtual void Display()
        {
            Console.WriteLine("Hello From Parent");
        }
    }

    class Child : Parent
    {

        public override int X { get => base.X; set => base.X=value; }
        public sealed override void Display()
        {
            Console.WriteLine("Hello From Child");
        }
    }
    sealed class GrandChild : Child
    {

        //public new void Display()//Hamada
        //{
        //    Console.WriteLine("Hello From Grand Child");
        //}
    }
    //class GrandGrandChild : GrandChild
    //{

    //}
}
