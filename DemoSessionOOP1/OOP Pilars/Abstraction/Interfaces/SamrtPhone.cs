using System;

namespace DemoSessionOOP1.OOP_Pilars.Abstraction.Interfaces
{
    internal class SamrtPhone : IPhone, ICamera
    {
        public string Model { get; }

        public SamrtPhone(string model)
        {
            Model=model;
        }

        public void Call(string number)
        {
            Console.WriteLine($"Smart Phone--- {Model} -- Calling {number}");
        }

        public void RecordVideo()
        {
            Console.WriteLine($"Smart Phone--- {Model} -- Record Video ");
        }

        public void SendSMS(string msg)
        {
            Console.WriteLine($"Smart Phone--- {Model} -- Send Msg {msg} ");
        }

        public void TakePhoto()
        {
            Console.WriteLine($"Smart Phone--- {Model} -- Take Photo ");
        }

        void ICamera.Process()
        {
            Console.WriteLine($"{Model} Processing Camera");
        }

        void IPhone.Process()
        {
            Console.WriteLine($"{Model} Processing Phone");
        }
    }
}
