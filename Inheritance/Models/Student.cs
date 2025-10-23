//Ctrl+R+G remove unused usings

namespace Inheritance.Models;


//Miras veren drived,base,parent
//Miras alan child
internal class Student : Person
{
    public int Grade;

    public Student(string name, string surname) : base(name)
    {
        Console.WriteLine("Student Created");
    }
}