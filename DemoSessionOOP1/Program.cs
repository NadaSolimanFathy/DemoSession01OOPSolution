using DemoSessionOOP1.Indexer;

namespace DemoSessionOOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Struct

            ///new --> Select | Call Constructor
            ///Console.WriteLine(coin);
            ///() : Default Parameterless Constructor
            /// value = 0 
            ///currency = null
            ///coin.value=300;

            //Console.WriteLine(coin.value);
            //Console.WriteLine(coin.currency);
            //Console.WriteLine(coin);
            //Console.WriteLine(coin.ToString());


            //Coin c01 = new Coin(100, "USD");
            //Coin c02 = new Coin(200, "LE");


            //Console.WriteLine(c01);
            //Console.WriteLine(c02);

            //c02= c01; //Copy Value
            //Console.WriteLine("----------After Assign------------");

            //Console.WriteLine(c01);
            //Console.WriteLine(c02);

            //c02.value=1000;
            //c01.currency="nada";

            //Console.WriteLine("----------After Change------------");

            //Console.WriteLine(c01);
            //Console.WriteLine(c02); 
            #endregion

            #region Encapsulation

            //Employee employee = new Employee(10, "Mai ", 10_000, 10, "nationallll", new DateTime(), "It")
            //{
            //    NationalId="Idddddddd",
            //    Department="CS"
            //};

            //employee.id=40; //XXXX 
            //Console.WriteLine(employee.id);//read - only

            ////max 50
            ////employee.name="Mai Ahmed Soliman Mohammed ,,,,,,,,,,,";

            //Console.WriteLine(employee.GetName());//Mai

            //employee.SetName("Mai Ahmed Soliman Mohammed ,,,,,,,,,,,");
            //Console.WriteLine(employee.GetName());//nada


            ////8500
            //employee.Salary = -4_000;
            //Console.WriteLine(employee.Salary);


            //employee.Age=20;
            //Console.WriteLine(employee.Age);


            //Console.WriteLine(employee.EmpId);//0
            ////employee.EmpId=10;
            //employee.NationalId="national Idddddddd";

            //employee.ChangeHireDate(new DateTime(2026, 1, 12));
            //Console.WriteLine(employee.HireDate);

            //Console.WriteLine(employee.Department);
            ////employee.Department=""
            //Console.WriteLine($"Employee Salary : {employee.Salary} , Deduction : {employee.Deduction}");
            #endregion

            #region Indexer

            PhoneBook note = new PhoneBook(3);
            note.AddNewPerson(0, 12345, "nada");
            note.AddNewPerson(1, 22345, "mai");
            note.AddNewPerson(2, 33345, "rana");



            System.Console.WriteLine(note.GetPersonNumber("nada"));
            note.SetPersonNumber("nada", 102030);
            System.Console.WriteLine(note.GetPersonNumber("nada"));

            System.Console.WriteLine("---------------------------------------");
            System.Console.WriteLine(note["nada"]);
            note["nada"]=405060;
            System.Console.WriteLine(note["nada"]);



            note[]
            //note.Numbers[2]
            //note.Names[2]

            //note["nada"]=1234



            #endregion

        }


    }
}
