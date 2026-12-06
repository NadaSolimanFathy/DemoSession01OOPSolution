using System;
using System.ComponentModel.DataAnnotations;

namespace DemoSessionOOP1.Types.Classes
{
    internal class Student
    {

        protected int x;
        int y;//Private
        #region Constructors

        public Student(int id, string name, int age, string major)
        {
            Id=id;
            Name=name;
            Age=age;
            Major=major;
        }

        public Student(int id, string name, int age) : this(id, name, age, "CS")
        {
            //Id=id;
            //Name=name;
            //Age=age;
            //Major="CS";
        }


        #endregion

        #region Attributes / Fields
        private string name;


        #endregion
        #region Properties
        public int Id { get; set; }
        //public string Name { get; set; }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)|| value.Length < 5)
                    throw new ValidationException("Name is invalid.");
                else
                    name = value;
            }
        }
        public int Age { get; set; }
        public string Major { get; set; }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        //public int BirthYear => DateTime.Now.Year - Age;

        #endregion
        #region Methods
        public int GetBirthYear()
        {
            return DateTime.Now.Year - Age;
        }


        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}, Major: {Major}";
        }
        #endregion
    }
}
