using System;

namespace DemoSessionOOP1.OOP_Pilars.Abstraction.Interfaces
{

    internal abstract class LookLikePhone
    {
        public string Model { get; set; }

        public LookLikePhone(string model)
        {
            Model=model;
        }


        public void SendSMS(string msg)
        {
            Console.WriteLine($"{Model} -- Sending  {msg}");
        }
        public void Process()
        {
            Console.WriteLine($"{Model} -- Process [BasicPhone]");
        }

        public abstract void Test();
    }


    class Child : LookLikePhone
    {
        public Child(string model) : base(model)
        {
        }



        public override void Test()
        {
            throw new NotImplementedException();
        }
    }
}
