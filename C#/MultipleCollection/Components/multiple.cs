using System;

namespace multiple;

public class Product
{
    public int id{get;set;}
    public String name{get;set;}
    public int salary{get;set;}

    public Product(int id,String  name,int salary)
    {
        this.id=id;
        this.name=name;
        this.salary=salary;
    }
}