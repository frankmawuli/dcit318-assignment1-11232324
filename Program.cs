using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a numerical grade between 0 and 100");
        
        string grade = Console.ReadLine();
        if (int.TryParse(grade, out int number))
        {
            Console.WriteLine("You entered: " + number);
            switch (number)
            {
                case >= 90:
                    Console.WriteLine("A");
                    break;
                case >= 80:
                    Console.WriteLine("B");
                    break;
                case >= 70:
                    Console.WriteLine("C");
                    break;
                case >= 60:
                    Console.WriteLine("D");
                    break;
                default:
                    Console.WriteLine("F");
                    break;
            }

        }
        else
        {
            Console.WriteLine("Enter a valid number ");
        }





        Console.ReadLine();

        }
}

