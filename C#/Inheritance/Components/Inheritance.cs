using System;
using System.Data.Common;

namespace Inheritance;

public class student
{

    public int id;
    public String name;

    public int mobile_no;
    public void info(int id,String name,int mobile_no)
    {
      this.id=id;
      this.name=name;
      this.mobile_no=mobile_no;


    }
    public void display()
    {
        Console.WriteLine("id"+id);
        Console.WriteLine("name"+name);
        Console.WriteLine("mobile_no"+mobile_no);
    }
}

public class marks:student
{
    public int marks1;
    public int marks2;

    public int marks3;

    public void calculate(int marks1,int marks2,int marks3)
    {
        this.marks1=marks1;
        this.marks2=marks2;
        this.marks3=marks3;

    }
    public void show()
    {
       Console.WriteLine("marks1"+marks1); 
       Console.WriteLine("marks2"+marks2); 
       Console.WriteLine("marks3"+marks3); 

       int total=marks1+marks2+marks3;
       Console.WriteLine("totalmarks"+total);
    }
}

