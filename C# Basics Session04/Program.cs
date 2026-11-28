using System.Drawing;
using System.Reflection;
using static System.Console;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C__Basics_Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Yousef!");

            #region Q1
            //Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
            // the second price(index 1).

            //double[] Prices = { 25.5, 40.0, 33.75 };

            //Console.WriteLine($"the second price is {Prices[1]}");


            #endregion


            #region Q2

            //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            // shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.


            //int[,] shelfCopies =
            //{
            //    {3,5 },
            //    {1,4}

            //};

            //Console.WriteLine($"the number of copies on shelf 1, slot 0  is {shelfCopies[1,0]}");


            #endregion


            #region Q3

            //Write a method called PrintWelcomeMessage that takes no parameters and prints
            //"Welcome to the Library!".Call it from Main.

            //   PrintWelcomeMessage();

            #endregion


            #region Q4

            //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
            //  "Clean Code".


            // PrintBookTitle("Clean Code");


            #endregion

            #region Q5



            //            Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //int pages = 400; and print pages afterward. What do you expect to see, and why?


            //int pages = 400;

            //Console.WriteLine(pages);

            //AddBonusPages(pages);
            //Console.Write("pages afterward :");      // value still 400 as its passing by value 
            //Console.WriteLine(pages);

            #endregion

            #region Q6
            //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
            // with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to see, and why?


            //double[] prices = { 25.5, 40.0 };

            //Console.WriteLine($"prices[0]  Before calling Method is {prices[0]}");

            //ApplyDiscount(prices);                      // value 'll change as it is refrence type 
            //Console.WriteLine($"prices[0]  After calling Method is {prices[0]}");







            #endregion



            #region Q7
            //Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            // Call it and print pages afterward. How is the result different from question 5 ?

            //int pages = 400;

            //Console.WriteLine(pages);

            //AddBonusPages(ref pages);
            //Console.Write("pages afterward :");      // value 'll change as it is passing by refrence 
            //Console.WriteLine(pages);


            #endregion




            #region  Q8

            //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            // new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Lengthafterward.


            //double[] prices = new double[] {12,14,18 };

            //foreach (var item in prices)
            //{
            //    Console.Write(item+" ");
            //}

            //ReplaceArray(ref prices);
            //Console.WriteLine(" ");

            //foreach (var item in prices)
            //{
            //    Console.Write(item+" ");
            //}
            #endregion


            #region Q9
            //Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            //  price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it  and print the price if found


            //string title = "Clean Code";
            //double price;

            //if (TryGetPrice(title, out price))
            //{

            //    Console.WriteLine(price);
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            #endregion

            #region Q10

            //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
            //   it once with only a title, and once passing both a title and pages.


            //string title = "Clean Code";
            //int pages = 200;

            //PrintBookInfo(title);
            //PrintBookInfo(title,pages);


            #endregion


            #region Q11

            //Using the PrintBookInfo method from the question above, call it by naming the
            // parameters, passing pages before title


            //   PrintBookInfo(pages :40,title: "Programming in C#");

            #endregion


            #region Q12

            //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            // Call it with three book titles.



          //  PrintAllTitles("Clean Code ", "Programming in World ", "ElFarah");


            #endregion
        }

        public static void PrintAllTitles(params string[] titles)
        {

            for (int i = 0; i < titles.Length; i++)
            {
                Console.WriteLine(titles[i]);
            }
        }

        public static void PrintBookInfo(string title, int pages = 300)
        {

            Console.WriteLine($"Tilte is : {title} And Pages is {pages}");

        }

        public static bool TryGetPrice(string title, out double price)
        {

            if (title =="Clean Code")
            {
                
                price = 25.5;
                return true;
            }
            else price= 0;

            return false;
            

        }
        public static void ReplaceArray(ref double[] prices)
        {

            //  prices = new double[] {10.0,12.5,15.0 };



            prices = new double[prices.Length];

            prices[0] = 10.0;
            prices[1] = 12.5;
            prices[2] = 15.0;




        }
        public static void ApplyDiscount(double[] prices) {

            prices[0] -= 5;
        
        }

        //for Q7
        public static void AddBonusPages(ref int pages)
        {

            pages += 50;

        }

        // for Q5    //public static void AddBonusPages(int pages){

        //    pages += 50;

        //    }

        public static void PrintWelcomeMessage()
        {


            Console.WriteLine("Welcome to the Library!  " + " this is acall outside Main ");
        }

       public static void PrintBookTitle(string title)
        {


            Console.WriteLine($"Book title :  {title}");
        }
    }
}
