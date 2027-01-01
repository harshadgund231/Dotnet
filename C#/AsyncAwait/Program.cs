using System;
using student;
using System.Diagnostics.Tracing;
using System.Threading;

class Program
{
    static async Task Main()
    {
     StudentManagement sm=new StudentManagement();
     sm.AddStudent(new Student(1,"harsh",20));
     sm.AddStudent(new Student(2,"rohit",30));
     sm.AddStudent(new Student(3,"harshad",40));

     await sm.DisplayStudents();

     Console.WriteLine("program complete");



     }
}