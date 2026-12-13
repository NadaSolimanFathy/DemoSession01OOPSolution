using System;

namespace DemoSessionOOP1.OOP_Pilars.Abstraction.Interfaces
{
    internal class BasicPhone : IPhone
    {
        public string Model { get; set; }

        public BasicPhone(string model)
        {
            Model=model;
        }

        public void Call(string number)
        {
            Console.WriteLine($"{Model} -- Calling {number}");
        }

        public void SendSMS(string msg)
        {
            Console.WriteLine($"{Model} -- Sending  {msg}");
        }
        public void Process()
        {
            Console.WriteLine($"{Model} -- Process [BasicPhone]");
        }

        public void LogProcess()
        {
            Console.WriteLine("Myyyyyyyyyyyyy -LogProcess-");
        }
    }


}
