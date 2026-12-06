using System;

namespace DemoSessionOOP1.Inheritance
{
    internal class Student : Person
    {
        //Parameter Less Constuructor Chain Parent Parameter Less Constructor

        public Student(int id, string name, int age, string major) : base(id, age, name)
        {
            Console.WriteLine("Student created.");
            Major = major;
        }
        public string Major { get; set; } //


        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}, Major: {Major} , Birth Year: {GetBirthYear()}   ";
        }
    }
}
