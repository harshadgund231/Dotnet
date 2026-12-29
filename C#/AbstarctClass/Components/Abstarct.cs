
using System;
namespace Abstract;

public abstract class Employee
{
    public int id;
    public String name;

    public int salary;

    public Employee(int id,String name,int salary)
    {
        this.id=id;
        this.name=name;
        this.salary=salary;
    }

    public void display()
    {
        Console.WriteLine(id);
        Console.WriteLine(name);
        Console.WriteLine(salary);
    }
    public abstract void Calculate();

}

public class Developer:Employee
{
    public Developer(int id,String name,int salary)
    :base(id,name,salary)
    {}

    public override void Calculate()
    {
        double bonus=salary*0.20;
        Console.WriteLine("bonus"+bonus);
    }
}
