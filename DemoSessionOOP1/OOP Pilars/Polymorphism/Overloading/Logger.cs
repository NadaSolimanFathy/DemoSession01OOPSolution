using System;

namespace DemoSessionOOP1.OOP_Pilars.Overloading
{
    internal class Logger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Log : {message}");
        }
        public void Log(string msg, string level)
        {
            Console.WriteLine($"Log : {msg} , Level : {level}");
        }
        public void Log(string msg, string level, DateTime date)
        {
            Console.WriteLine($"Log : {msg} , Level : {level}, Date : {date}");
        }
    }
}
