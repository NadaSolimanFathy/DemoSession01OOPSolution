using System;

namespace DemoSessionOOP1.OOP_Pilars.Polymorphism.Overriding
{
    internal class Employee
    {
        public Employee(int id, string name)
        {
            Id=id;
            Name=name;
        }

        public int Id { get; set; }
        public string Name { get; set; }


        //Non-Virtual Method     --Static Poly 
        public void PrintInfo()
        {
            Console.WriteLine($"Id : {Id}, Name : {Name}");
        }


        //Virtual Method  -- Dynamic Poly
        public virtual decimal CalcSalary()
        {
            Console.WriteLine("Salary Of Base EMp");

            return 0m;
        }
    }
}
