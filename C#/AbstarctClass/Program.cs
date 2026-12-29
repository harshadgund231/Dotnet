using System;

using Abstract;
class Program
{

static void Main()
{
  Developer dev=new Developer(1,"rohit",10000);
  
  Console.WriteLine("Information");
  dev.display();

  Console.WriteLine("bouns");
  dev.Calculate();


}
}