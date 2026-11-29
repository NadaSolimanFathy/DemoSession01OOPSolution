using System;

namespace DemoSessionOOP1.Encapsulation
{
    internal struct Employee
    {
        public int id;

        public Employee(int id, string name, decimal salary, int empId, string natId, DateTime date, string dept)
        {
            this.id=id;
            SetName(name);
            this.salary=salary;

            nationalId=natId;
            NationalId = natId;
            EmpId=empId;   //Read Only //Valid 
            HireDate= date;//Private Set
            Department = dept; //init only
        }

        public override string ToString()
        {
            return $"{id} - {name} - {salary}";
        }

        //Apply Encapsulation
        //1) Getter , Setter 
        //2) Property


        #region Apply Encapsulation Using Getter , Setter
        private string name; // Using Getter , Setter  

        public string GetName()
        {
            return name;
        }

        public void SetName(string value)
        {
            name = value.Length > 10 ? value.Substring(0, 10) : value;
        }

        #endregion

        #region Apply Encapsulation Using Property


        private decimal salary; //Using Property

        public decimal Salary // Read Write Property// Access Point
        {
            get => salary;
            set => salary = value < 10_000 ? 10_000 : value;

        }


        #endregion


        #region Auto Property

        //private int age;

        //public int Age
        //{
        //    get { return age; }
        //    set { age=value; }
        //}
        public int Age { set; get; }

        #endregion


        //Read Only Property

        public int EmpId { get; }//Read Only -- No Set Accessor


        //Write Only Property
        private string nationalId;
        public string NationalId
        {
            set
            {
                nationalId=value; // Write Only
            }
        }



        //Property With Private Setter

        public DateTime HireDate { get; private set; }


        public void ChangeHireDate(DateTime val)
        {
            HireDate = val;
        }


        //Computed Property
        public decimal Deduction
        {
            get
            {
                return Salary*0.1m;
            }
        }



        //Expression Bodied

        //public string EmployeeInfo
        //{
        //    get
        //    {
        //        return $"{id} - {EmpId} - {salary:c} - {Age}";
        //    }
        //}
        public string EmployeeInfo => $"{id} - {EmpId} - {salary:c} - {Age}";


        //Init Only Property
        public string Department { get; init; }
        public void Test()
        {
            salary =10000;
            Salary=200000;
            System.Console.WriteLine(Salary);

            //EmpId=10; --read only
            System.Console.WriteLine(EmpId);
            NationalId = "100000";
            //System.Console.WriteLine(/*NationalId*/);
            HireDate= new DateTime(); // private set
            Console.WriteLine(Deduction);
            //Department=
        }

    }
}
