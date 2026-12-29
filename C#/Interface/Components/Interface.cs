using System;

namespace Interface;

 interface  Employee
{
    public void display();
    public void calculate();
    
}

public class Developer:Employee
{
  public int id;
  public String name;
  public int salary;

  public Developer(int id,String name,int salary)
    {
        this.id=id;
        this.name=name;
        this.salary=salary;
    }  
    public void display()
    {
        Console.WriteLine("id"+id);
        Console.WriteLine("name"+name);
        Console.WriteLine("salary"+salary);

    }

    public void calculate()
    {
        double bonus=salary*2;
        Console.WriteLine("bonus"+bonus);
    }
}