// See https://aka.ms/new-console-template for more information

using System;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World");

            Employee emp = new Department();
            emp.display(1, "P");

            Console.ReadLine();
        }
    }
    public class Employee
    {
        public void display(int a,string b)
        {
            Console.WriteLine("A Method ");
        }
    }
    public class Department: Employee
    {
        public void Display(string a,string b)
        {
            Console.WriteLine("B Method");
        }
    }
}



