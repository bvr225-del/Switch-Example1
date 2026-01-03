using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switch_Example1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             *Syntax:
Switch (condition)
{
Case 1:
Statements;
Break;
Case 2:
Statements;
Break;//break is used to for exist purpose used
-
Default:
Statements;
Break;
}
            */

            Console.WriteLine("enter a number");
            int i = 10, j = 10;
            int n = int.Parse(Console.ReadLine());
            switch (n)
            {//in switch case only one condition is excuted among multiple condition.
                case 1:
                    Console.WriteLine("sum" + (i + j));
                    break;//break is used to for exist purpose used
                case 2:
                    Console.WriteLine("sub" + (i - j));
                    break;
                case 3:
                    Console.WriteLine("mul" + (i * j));
                    break;
                case 4:
                    Console.WriteLine("div" + (i / j));
                    break;
                default://if no case is not mached it will come to default section
                    Console.WriteLine("enter the number between 1-4");
                    break;
            }

            //string example usage in switch case.


            string name = "hyderabad";
            switch (name)
            {//in switch case only one condition is excuted among multiple condition.
                case "hyderabad"://condition
                    Console.WriteLine("I am hyderbad");
                    break;//break is used to for exist purpose used
                case "chennai"://condition
                    Console.WriteLine("I am chenni");
                    break;
                case "Banglore"://condition
                    Console.WriteLine("I am chenni");
                    break;
                case "vizag"://condition
                    Console.WriteLine("I am vizag");
                    break;
                default://if no case is not mached it will come to default section
                    Console.WriteLine("I am delhi");
                    break;
            }
            Console.ReadLine();
        }
    }
}
