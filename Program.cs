using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARRAY_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[10];
            int[] ages = new int[10];
            string[] categories = new string[10];

            Console.WriteLine("Voting Eligibility Check for 10 Citizens");

            for (int i = 0; i < 10; i++)
            {

                Console.Write($"\nCitizen {i + 1} name: ");
                names[i] = Console.ReadLine();

                while (true)
                {
                    Console.Write($"Age for {names[i]}: ");
                    if (int.TryParse(Console.ReadLine(), out int ageInput))
                    {
                        if (ageInput >= 0 && ageInput <= 120)
                        {
                            ages[i] = ageInput;
                            break;
                        }
                        Console.WriteLine("Invalid age. Age must be between 0 and 120.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a whole number.");
                    }
                }
                if (ages[i] < 18)
                {
                    categories[i] = "Not Eligible";
                }
                else if (ages[i] <= 30)
                {
                    categories[i] = "Young Voter";
                }
                else if (ages[i] <= 59)
                {
                    categories[i] = "Mid-age Voter";
                }
                else
                {
                    categories[i] = "Senior Voter";
                }
            }
            Console.WriteLine("\n\nVoting Eligibility Results:");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("| Name           Age | Category            |");
            Console.WriteLine("-----------------------------------------------");

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"| {names[i],-13} | {ages[i],3} | {categories[i],-18} |");
            }
        }
    }
}

        
