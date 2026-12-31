using System;
using student;

class Program
{
    static void Main()
    {
        Student[] s = new Student[5];

        s[0] = new Student(1, "harsh", 20000);
        s[1] = new Student(2, "ram", 30000);
        s[2] = new Student(3, "ayush", 40000);
        s[3] = new Student(4, "harshad", 50000);
        s[4] = new Student(5, "rohit", 60000);

        for (int i = 0; i < s.Length; i++)
        {
        s[i].display();

        }
    }
}