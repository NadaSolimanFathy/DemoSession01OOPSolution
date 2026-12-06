using System;

namespace DemoSessionOOP1.OOP_Pilars.Polymorphism.Overriding
{
    internal class PartTimeEmployee : Employee
    {
        public PartTimeEmployee(int id, string name, decimal hourRate, int countOfHrs) : base(id, name)
        {
            if (hourRate < 0)
            {
                throw new ArgumentException("Hour rate cannot be negative.");
            }
            if (countOfHrs < 0)
            {
                throw new ArgumentException("Count of hours cannot be negative.");
            }

            HourRate = hourRate;
            CountOfHrs = countOfHrs;
        }

        public decimal HourRate { get; set; }
        public int CountOfHrs { get; set; }


        //Method Overriding 
        public override decimal CalcSalary()
        {
            Console.WriteLine("Salary Of Part Time EMp");

            return HourRate * CountOfHrs;
        }

    }
}
