using System;
using System.Threading;

using student;
class StudentManagement
{
    List<Student> students=new List<Student>();

    public void AddStudent(Student s)
    {
        students.Add(s);
        Console.WriteLine("student add successfully");
    }
    public async Task DisplayStudents()
    {
        Console.WriteLine("student detail");
        await Task.Delay(200);
        Console.WriteLine("Student Record");

         Console.WriteLine("\nStudent Records:");

        foreach (Student s in students)
        {
            Console.WriteLine("ID: " + s.id);
            Console.WriteLine("Name: " + s.name);
            Console.WriteLine("Marks: " + s.marks);
            Console.WriteLine("----------------");
        }
    }
    }
