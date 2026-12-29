
using System;

namespace user
{
    public class Student()
    {
      public void display()
      {
       Console.WriteLine("i am studnet");
      }

    }

    public class Info:Student
    {
        public void show()
        {
            Console.WriteLine("i got 40 in exam");
        }
    }
}