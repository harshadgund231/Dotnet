using System;
using System.Threading;
namespace student;
public class Student
{
    public int id{get;set;}
    public String name{get;set;}

    public int marks{get;set;}
    
    public Student(int id,String name,int marks)
    {
        this.id=id;
        this.name=name;
        this.marks=marks;
    }

}