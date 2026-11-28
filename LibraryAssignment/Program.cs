
using System;

namespace LibraryAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Question 1: One-Dimensional Array
            Console.WriteLine("Question 1:");

            double[] prices = { 25.5, 40.0, 33.75 };

            Console.WriteLine("Second price: " + prices[1]);


            // Question 2: Multidimensional Array
            Console.WriteLine("\nQuestion 2:");

            int[,] shelfCopies =
            {
                { 3, 5 },
                { 1, 4 }
            };

            Console.WriteLine("Copies on shelf 1, slot 0: "
                + shelfCopies[1, 0]);


            // Question 3: Method without Parameters
            Console.WriteLine("\nQuestion 3:");

            PrintWelcomeMessage();


            // Question 4: Method with Parameters
            Console.WriteLine("\nQuestion 4:");

            PrintBookTitle("Clean Code");


            // Question 5: Pass by Value
            Console.WriteLine("\nQuestion 5:");

            int pages = 400;

            AddBonusPages(pages);

            Console.WriteLine("Pages after method call: " + pages);

            // Expected result: 400
            // Because C# passes the value of the integer.


            // Question 6: Passing Arrays to Methods
            Console.WriteLine("\nQuestion 6:");

            double[] discountPrices = { 25.5, 40.0 };

            ApplyDiscount(discountPrices);

            Console.WriteLine("Price after discount: "
                + discountPrices[0]);

            // Expected result: 20.5
            // Because arrays are reference types.


            // Question 7: Pass by Reference using ref
            Console.WriteLine("\nQuestion 7:");

            int refPages = 400;

            AddBonusPagesByRef(ref refPages);

            Console.WriteLine("Pages after ref method: " + refPages);

            // Expected result: 450


            // Question 8: Replace Array using ref
            Console.WriteLine("\nQuestion 8:");

            double[] newPrices = { 25.5, 40.0 };

            ReplaceArray(ref newPrices);

            Console.WriteLine("Array length after replacement: "
                + newPrices.Length);


            // Question 9: Using out
            Console.WriteLine("\nQuestion 9:");

            double price;

            bool found = TryGetPrice("Clean Code", out price);

            if (found)
            {
                Console.WriteLine("Price found: " + price);
            }
            else
            {
                Console.WriteLine("Book not found.");
            }


            // Question 10: Optional Parameters
            Console.WriteLine("\nQuestion 10:");

            PrintBookInfo("Clean Code");

            PrintBookInfo("C# Programming", 450);


            // Question 11: Named Arguments
            Console.WriteLine("\nQuestion 11:");

            PrintBookInfo(pages: 500, title: "Design Patterns");


            // Question 12: params
            Console.WriteLine("\nQuestion 12:");

            PrintAllTitles(
                "Clean Code",
                "The Pragmatic Programmer",
                "Design Patterns"
            );
        }


        // Question 3
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }


        // Question 4
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }


        // Question 5
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }


        // Question 6
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }


        // Question 7
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }


        // Question 8
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }


        // Question 9
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }


        // Question 10 and 11
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Book: " + title
                + ", Pages: " + pages);
        }


        // Question 12
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
    }
}
