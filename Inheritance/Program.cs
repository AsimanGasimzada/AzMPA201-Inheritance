using Inheritance.Models;

namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Student student2 = new()
            //{
            //    Name = "Seyidage",
            //    Surname = "Kazimli",
            //    Age = 23,
            //    Grade = 60,
            //};

            //Person person = new("Ehmed", "Quliyev", 19);


            Person person = new Person("Bulqeyis", "", 19);

            //Console.WriteLine(person.Name);

            person.PrintInfo();

            int number = 4;
            Person person1 = new ("Name");
            //Student student = new("Elgun", "Xelilzade");



            //Console.WriteLine($"{student.Name} {student.Surname} {student.Age} {student.Grade}");
        }
    }
}
