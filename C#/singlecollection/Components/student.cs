using System;

namespace student;

public class Student
{
    public int id { get; set; }
    public string name { get; set; }
    public int salary { get; set; }

    public Student(int id, string name, int salary)
    {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }

    public void display()
    {
        Console.WriteLine("ID: " + id);
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Salary: " + salary);
        Console.WriteLine("----------------");
    }
}