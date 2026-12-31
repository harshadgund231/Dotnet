using System;
using System.Dynamic;


public class Product
{
    public int id{get;set;}
    public String name{get;set;}
    public int salary{get;set;}

    public Product(int id,string name,int salary)
    {
        this.id=id;
        this.name=name;
        this.salary=salary;
    }
    public override string ToString()
    {
        return "ID:"+id+ "NAME:"+name +"SALARY"+salary;
    }
}