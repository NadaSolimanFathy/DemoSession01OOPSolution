using System;

namespace DemoSessionOOP1.OOP_Pilars.Abstraction.Interfaces
{
    internal interface IPhone
    {
        public string Model { get; }

        void Call(string number);
        void SendSMS(string msg);
        void Process();//

        void LogProcess()
        {
            Console.WriteLine("IPhone Defualt Method -LogProcess-");
        }
    }
}
