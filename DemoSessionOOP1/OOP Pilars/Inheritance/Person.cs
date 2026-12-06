using System;
using System.ComponentModel.DataAnnotations;

namespace DemoSessionOOP1.Inheritance
{
    internal class Person
    {

        public Person(int id, int age, string name)
        {
            Console.WriteLine("Person created.");
            Id = id;
            Age = age;
            Name = name;
        }

        private string name;

        public int Id { get; set; }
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


        public int GetBirthYear()
        {
            return DateTime.Now.Year - Age;
        }




    }
}
