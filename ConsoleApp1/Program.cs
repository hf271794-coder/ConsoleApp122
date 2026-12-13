using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void oldMain(string[] args)
        {

            //Q1
            Console.WriteLine("Q1");
            double[] prices = { 25.5, 40.0, 33.75 };

            Console.WriteLine(prices[1]);
            //Q2
            Console.WriteLine("Q2");
            int[,] shelfCopies =
{
    { 3, 5 },
    { 1, 4 }
};

            Console.WriteLine(shelfCopies[1, 0]);
        }

           


        
            // Q3
            static void PrintWelcomeMessage()
            {
                Console.WriteLine("Welcome to the Library!");
            }

            // Q4
            static void PrintBookTitle(string title)
            {
                Console.WriteLine("Book title: " + title);
            }

            // Q5
            static void AddBonusPages(int pages)
            {
                pages = pages + 50;
            }

            // Q6
            static void ApplyDiscount(double[] prices)
            {
                prices[0] = prices[0] - 5;
            }

            // Q7
            static void AddBonusPagesByRef(ref int pages)
            {
                pages = pages + 50;
            }

            // Q8
            static void ReplaceArray(ref double[] prices)
            {
                prices = new double[] { 10.0, 12.5, 15.0 };
            }

            // Q9 and Q10
            static void PrintBookInfo(string title, int pages = 300)
            {
                Console.WriteLine("Title: " + title);
                Console.WriteLine("Pages: " + pages);
            }

        static void Main()
        {
            // Q1
            Console.WriteLine("Q1:");
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);

            // Q2
            Console.WriteLine("\nQ2:");
            int[,] shelfCopies =
            {
            { 3, 5 },
            { 1, 4 }
        };
            Console.WriteLine(shelfCopies[1, 0]);

            // Q3
            Console.WriteLine("\nQ3:");
            PrintWelcomeMessage();

            // Q4
            Console.WriteLine("\nQ4:");
            PrintBookTitle("Clean Code");

            // Q5
            Console.WriteLine("\nQ5:");
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);

            // Q6
            Console.WriteLine("\nQ6:");
            prices = new double[] { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);

            // Q7
            Console.WriteLine("\nQ7:");
            pages = 400;
            AddBonusPagesByRef(ref pages);
            Console.WriteLine(pages);

            // Q8
            Console.WriteLine("\nQ8:");
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);

            // Q9
            Console.WriteLine("\nQ9:");
            PrintBookInfo("Clean Code");
            PrintBookInfo("C# Basics", 450);

            // Q10
            Console.WriteLine("\nQ10:");
            PrintBookInfo(pages: 450, title: "Clean Code");
        
        }



















    }
    
}
