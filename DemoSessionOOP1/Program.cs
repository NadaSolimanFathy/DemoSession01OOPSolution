//using DemoSessionOOP1.Classes;
using DemoSessionOOP1.DiscountSystem;
using DemoSessionOOP1.OOP_Pilars.Abstraction.Interfaces;
using DemoSessionOOP1.OOP_Pilars.Polymorphism.Overriding;
using System;

namespace DemoSessionOOP1
{
    internal class Program
    {


        public static void PrintPhones(IPhone phone)
        {
            Console.WriteLine(phone.GetType().Name);

            phone.Call("011111"); // call basic , smart 
            phone.SendSMS("msggggggg"); // call basic , smart 
        }
        public static decimal CheckOut(DiscountCard card, decimal price)
        {
            if (card is null)
            {
                Console.WriteLine("Card Cannot Be NULL");
                return 0;
            }
            if (price <= 0)
            {
                Console.WriteLine("Price Cnnot Be Negative Or Zero");
                return 0;
            }

            return card.ApplyDiscount(price);
        }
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

            //PhoneBook note = new PhoneBook(3);
            //note.AddNewPerson(0, 12345, "nada");
            //note.AddNewPerson(1, 22345, "mai");
            //note.AddNewPerson(2, 33345, "rana");
            //note[0, 12345, "nada"] = 12345;



            //System.Console.WriteLine(note.GetPersonNumber("nada"));
            //note.SetPersonNumber("nada", 102030);
            //System.Console.WriteLine(note.GetPersonNumber("nada"));

            //System.Console.WriteLine("---------------------------------------");
            //System.Console.WriteLine(note["nada"]);
            //note["nada"]=405060;
            //System.Console.WriteLine(note["nada"]);



            //note.Numbers[2]
            //note.Names[2]

            //note["nada"]=1234



            #endregion

            #region Classes
            //Student student01;
            //Declare For Reference  From Type 'Student'
            // student01 Refer To NULL
            // student01 this reference can reference  to an object of type 'Student'
            //or any class that derives from 'Student'
            //Allocate 4 bytes in the stack for this reference
            //

            //student01 = new Student()
            //{
            //    //Id=10,
            //    //Name="Nada Ahmed Soliman",
            //    //Age=20,
            //    //Major="Computer Science"
            //};
            //Allocate  Required Bytes -Memory- For Object Of Type 'Student' In The Heap
            //Initialize The Object With Default Values of its type
            //Call User Defined Constructor If Exist
            //Assign The Address Of The Object In The Heap To The Reference student01



            //student01.Id=10;
            //student01.Name="Nada Ahmed Soliman";
            //student01.Age=20;
            //student01.Major="Computer Science";

            //Console.WriteLine(student01);



            //////////////////////////////////////////////////////////////////

            //Student std01 /* X123 Stack */ = /*Heap*/ new Student(10, "Mai Ahmed", 20); //
            //Student std02 = new Student(20, "Rana Mahmoud", 25, "Mathematics");//X456
            ////std01 , std02 --> Refer To Different Objects In The Heap
            //System.Console.WriteLine(std01);
            //System.Console.WriteLine(std02);

            //std02 = std01;//X123
            //              //Both Varibales std01 , std02 --> Refer To The Same Object In The Heap
            //              //                                new Student(10, "Mai Ahmed", 20);

            //System.Console.WriteLine("----------------After std02 = std01-----------------");

            //System.Console.WriteLine(std01);
            //System.Console.WriteLine(std02);

            //System.Console.WriteLine("----------------After Change-----------------");

            //std01.Id=100;
            //std02.Age=30;
            //std01.Major="Medicine";
            //std02.Name="Mohamed";

            //System.Console.WriteLine(std01);
            //System.Console.WriteLine(std02);

            //Student student = default;

            //System.Console.WriteLine(student);
            //student.Name="Nada Ahmed Soliman";


            #endregion

            #region Inheritance

            //Student s = new Student(10, "Nada Ahmed Soliman", 20, "Computer Science");
            //System.Console.WriteLine(s);


            ////Person Created 
            ////Student Created 
            ////Student To String : Id: 10, Name: Nada Ahmed Soliman, Age: 20, Major: Computer Science

            //Employee e = new Employee(20, "Mai Ahmed", 25, 10_000);
            //System.Console.WriteLine(e);


            //Person Created 
            //Employee Created 
            //Employee To String : Id: 10, Name: Nada Ahmed Soliman, Age: 20, Major: Computer Science


            //s.Id =100;
            //s.Major ="Medicine";

            //Person person = new Student(30, "Rana Mahmoud", 30, "Mathematics");


            #endregion


            #region AccessModifiers

            #region Without Inheritance
            //TypeA typeA = new TypeA();


            ////Console.WriteLine(typeA.privateField);//Invalid : Private 
            ////Console.WriteLine(typeA.internalField);//Valid : Internal --> AccessModifiers Project
            //Console.WriteLine(typeA.publicField); //Valid : Public --> AccessModifiers Project + Reference Project
            //                                      //Console.WriteLine(typeA.protectedField);//Invalid behave like private 
            //                                      //Console.WriteLine(typeA.internalProtectedField);//Valid : Internal --> AccessModifiers Project
            //                                      //Console.WriteLine(typeA.privateProtectedField);//Invalid behave like private 


            #endregion

            #region With Inheritance


            //TypeC typeC = new TypeC();
            ////typeC.privateField=10; //Invalid : Private For Type A
            ////typeC.internalField=10;  //Valid  //For Access Modifier   Project
            //typeC.publicField=10;    //Valid 
            ////typeC.protectedField=10; //Valid   Act As  Private   For Child (Inside , OutSide)
            ////typeC.internalProtectedField=10;//Valid   Act As  Private
            ////typeC.privateProtectedField=10;//InValid



            //TypeA typeA = new TypeD();
            #endregion


            //Employee employee = new Employee(10, 100, "", 50000, "123456789", DateTime.Now, "IT");

            //Console.WriteLine(employee);
            #endregion


            #region Overloading

            #region Method

            //System.Console.WriteLine("Hello World"); 

            //Calculator calculator = new Calculator();
            //calculator.Add(10, 10);
            //calculator.Add(10.5, 10.5);


            //Logger logger = new Logger();
            //logger.Log("User Logged In");//Info 
            ////
            //logger.Log("File Not Found", "Error");//Error   
            #endregion


            #region Operator


            //int res = 10+10;
            //string str = "Hello" + "World";

            //Money price = new Money(100, "LE");
            //Money tax = new Money(10, "LE");


            //Money total = price + tax;

            //decimal totalAmount = price.Amount + tax.Amount;
            //string totalCurrency = price.Currency == tax.Currency ? price.Currency : throw new InvalidOperationException("Currencies do not match ");

            //Money total = new Money(totalAmount, totalCurrency);





            #endregion



            #endregion

            #region Method Hiding


            //FullTimeEmployee employee = new FullTimeEmployee(10, "Ahmed", 10000, 100);
            //employee.PrintInfo();


            //PartTimeEmployee partTime = new PartTimeEmployee(20, "rana", 10000, 10);
            //partTime.PrintInfo();

            //Employee employee = new FullTimeEmployee(10, "Ahmed", 10000, 100);
            //FullTimeEmployee emp = (FullTimeEmployee)new Employee(10, "");

            //employee.PrintInfo();
            //((FullTimeEmployee)employee).PrintInfo();



            //Employee partTime = new PartTimeEmployee(20, "rana", 10000, 10);
            //partTime.PrintInfo();


            //ProccessEmployee(employee);
            //ProccessEmployee(partTime);



            #endregion

            #region Method Overriding

            //FullTimeEmployee fullTime = new FullTimeEmployee(10, "Ahmed", 10000, 100);
            //PartTimeEmployee partTime = new PartTimeEmployee(20, "rana", 10000, 10);
            //Employee fullTime = new FullTimeEmployee(10, "Ahmed", 10000, 100);
            //Employee partTime = new PartTimeEmployee(20, "rana", 10000, 10);


            //System.Console.WriteLine(fullTime.CalcSalary());
            //System.Console.WriteLine(partTime.CalcSalary());

            #endregion


            #region Discount System
            //decimal originalPrice = 200m;
            //DiscountCard[] cards =
            //{
            //    new GoldCard("Mohammed"),
            //    new StudentCard("mai" , 70)
            //};

            //Console.WriteLine($"Original Price : {originalPrice}");
            //Console.WriteLine("--------------------------------");

            //foreach (var card in cards)
            //{
            //    Console.WriteLine($"{card.OwnerName} - {card.Describe()}");
            //    Console.WriteLine($"Checkout ---> {CheckOut(card, originalPrice)}");
            //}


            //DiscountCard card1 = new DiscountCard("", 0);
            #endregion



            #region Abstraction

            #region Abstract Class
            //Shape shape = new Shape();

            //Rectangle rectangle = new Rectangle("red", 200, 350);
            //Circle circle = new Circle("yellow", 45);

            //Shape rectRef = rectangle;
            //Shape circleRef = circle;

            //Shape[] shapes = { rectangle, circle, new Circle("green", 30) };


            //double totalArea = 0;
            //foreach (Shape shape in shapes)
            //{

            //    Console.WriteLine(shape.GetType().Name);
            //    totalArea+= shape.Area();
            //}

            //Console.WriteLine($"Total Area = {totalArea}");




            //rectangle.Dispaly();//parent 
            //rectangle.Describe();
            //Console.WriteLine("---------------------------");
            //circle.Dispaly(); //child
            //circle.Describe();
            //Console.WriteLine("============================================");


            //rectRef.Dispaly();//parent 
            //rectRef.Describe();
            //Console.WriteLine("---------------------------");
            //circleRef.Dispaly(); //child
            //circleRef.Describe();
            #endregion

            #region Interfaces

            //IPhone basicPhone = new BasicPhone("Nokia");
            //Console.WriteLine(basicPhone.Model);
            //basicPhone.Call("0111111");
            //basicPhone.SendSMS("msggggg");
            ////basicPhone.Process();
            //basicPhone.LogProcess();//Interface Default Implemented MEthod


            //SamrtPhone smartPhone = new SamrtPhone("Samsung");
            //smartPhone.Call("00000000");
            //ICamera phone = smartPhone;
            //phone.Process();

            //ICamera camera = smartPhone;
            //smartPhone.RecordVideo();
            //smartPhone.TakePhoto();

            //ProcessPhones(camera);


            //PrintPhones(new LookLikePhone());

            IPhone basicPhone = new BasicPhone("Nokia");
            basicPhone.LogProcess();
            #endregion
            #endregion
        }

        public static void ProccessEmployee(Employee employee)
        {
            employee.PrintInfo();


        }


    }
}
