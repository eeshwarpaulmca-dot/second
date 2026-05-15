using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Product
    {


        class Program
        {
            static void Main(string[] args)
            {
               
              Console.ReadLine();
            }
                    
        }
        public class Department
        {
            public void print()
            {

            }
        }

        public class Salary
        {
            public void print()
            {

            }
        }

        public interface IA : Department, Salary
        {
            void Print();
        }


    }
}
