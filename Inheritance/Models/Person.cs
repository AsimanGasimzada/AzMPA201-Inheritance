namespace Inheritance.Models;

internal class Person
{
    public string Name;
    public string Surname;
    public int Age;

    public Person(string name, string surname) : this(name)
    {

        //if (name.Length > 3)
        //{
        //    Name = name;
        //}

        if (surname.Length > 3)
            this.Surname = surname;
        else
            this.Surname = "XXXXX";
    }

    public Person(string name, string surname, int age) : this(name, surname)
    {
        //if (name.Length > 3)
        //{
        //    Name = name;
        //}

        //if (surname.Length > 3)
        //    Surname = surname;

        if (age > 0)
            Age = age;
    }

    public Person(string name)
    {

        if (name.Length > 3)
            Name = name;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"{Name} {Surname} {Age}");
    }


}


