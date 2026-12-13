using System;

namespace DemoSessionOOP1.Inheritance
{
    //IPerson
    internal class Employee : Person
    {
        public Employee(int id, string name, int age, decimal salary) : base(id, age, name)
        {
            Console.WriteLine("Employee created.");
            Salary = salary;
        }


        public decimal Salary { get; set; }


        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}, Salary: {Salary}  , Birth Year: {GetBirthYear()}   ";
        }
    }
}
