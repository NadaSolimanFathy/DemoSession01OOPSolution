using System;

namespace DemoSessionOOP1.Encapsulation
{
    internal struct Employee
    {
        public int id;

        public Employee(int id, int empId, string empName, decimal salary, string natId, DateTime date, string dept)
        {
            this.id=id;
            Name =empName;
            this.salary=salary;
            EmpId=empId;    // The Only Valid Place To Set Read Only Property
            HireDate= date; // With Private Setter
            Department=dept;
            //Deduction = 


            NationalId=natId;

        }

        public override string ToString() => $"{id} , {Name} , {salary}";

        //To Apply Encapsulation 
        //1)Getter , Setter
        //2)Property

        #region Apply Encapsulation Using Setter , Gtter   -Old Way-

        //Private Field & Create Access Point
        //private string Name; //Getter , Setter 


        //public string GetName()
        //{
        //    return Name;
        //}

        ////readliine()
        //public void SetName(string value)
        //{

        //    //Apply Business Rule
        //    if (string.IsNullOrWhiteSpace(value) || value.Length < 5)
        //    {
        //        bool notParsed;
        //        string name;
        //        do
        //        {
        //            Console.WriteLine("Enter Valid Name");
        //            name = Console.ReadLine();
        //            notParsed = string.IsNullOrWhiteSpace(name) || name.Length < 5;

        //        } while (notParsed);
        //        Name=name;
        //    }
        //    else
        //        Name=value;
        //}


        private string name;

        public string Name
        {
            get { return name; }
            set
            {

                //Apply Business Rule
                if (string.IsNullOrWhiteSpace(value) || value.Length < 5)
                {
                    bool notParsed;
                    string name;
                    do
                    {
                        Console.WriteLine("Enter Valid Name");
                        name = Console.ReadLine();
                        notParsed = string.IsNullOrWhiteSpace(name) || name.Length < 5;

                    } while (notParsed);
                    this.name=name;//LOOP Muti sets
                }
                else
                    Name=value;

            }
        }

        #endregion


        #region Apply Encapsulation Using Property -Modern Way-


        //private decimal salary; //Propery

        //public decimal Salary
        //{
        //    get
        //    {
        //        return salary;
        //    }
        //    set
        //    {
        //        salary = value < 10_000 ? 10_000 : value;
        //    }
        //}

        #region Read - Write Property  -- Full Property
        private decimal salary;//Backing Filed

        public decimal Salary //Access Point Property
        {
            get => salary;
            set => salary = value < 10_000 ? 10_000 : value;
        }
        #endregion


        #region Automatic Propery

        //private int age;

        //public int Age
        //{
        //    get { return age; }
        //    set { age =value; }
        //}

        //public int Age { get; set; }


        public int Age { get; set; }



        #endregion


        #region Read Only Property  , Set Is Only Valid In The Constructor
        public int EmpId { get; }



        #endregion


        #region Write Only Property

        private string nationalId;

        public string NationalId
        {
            set { nationalId=value; }
        }


        #endregion

        #region Property With Private Setter

        public DateTime HireDate { get; private set; }

        public void ChangeDateTime(DateTime val)
        {
            HireDate = val;
        }

        #endregion

        #region Computed Property


        public decimal Deduction => Salary * 0.1m;
        //{
        //    get
        //    {
        //        return Salary * 0.1m;

        //    }
        //}

        #endregion
        #region Expression Bodied


        public string EmployeeInfo => $"{id} , {Name} , {salary}";//Computed

        #endregion


        #region Init Only Property 

        public string Department { get; init; }
        #endregion
        #endregion



        public void Test()
        {
            salary=20000;
            Salary=20000;

            //EmpId=1;
            HireDate= new DateTime();

            System.Console.WriteLine(EmpId);

            NationalId="";
            //System.Console.WriteLine(NationalId);
            Console.WriteLine(Deduction);

            Console.WriteLine(Department);
            //Department=

        }
    }
}
