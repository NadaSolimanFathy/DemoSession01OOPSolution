using System;

namespace DemoSessionOOP1.OOP_Pilars.Polymorphism.Overriding
{
    internal class FullTimeEmployee : Employee
    {
        public FullTimeEmployee(int id, string name, decimal salary, decimal bonus)
            : base(id, name)
        {
            if (salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }
            if (bonus < 0)
            {
                throw new ArgumentException("Bonus cannot be negative.");
            }
            Salary = salary;
            Bonus = bonus;
        }

        public decimal Salary { get; set; }
        public decimal Bonus { get; set; }


        //Method Hiding / Masking the base class method
        //Static Polymorphism
        public new void PrintInfo()
        {
            Console.WriteLine($" Full Time Employee Data :::: Id : {Id}, Name : {Name} , Salary : {Salary}, Bonus : {Bonus}");
        }

        //Method Overriding 
        public sealed override decimal CalcSalary()
        {
            Console.WriteLine("Salary Of Full Time EMp");
            return Salary + Bonus;
        }


    }

    internal class RemoteEmployee : FullTimeEmployee
    {
        public RemoteEmployee(int id, string name, decimal salary, decimal bonus) : base(id, name, salary, bonus)
        {
        }

        //public override decimal CalcSalary()
        //{

        //    Console.WriteLine("Remote Employee  Salary");
        //    return 0;
        //}
    }
}
