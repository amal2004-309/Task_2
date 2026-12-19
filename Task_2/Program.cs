using System;
using System.Runtime.Remoting.Contexts;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /* 
                Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a variable of type object. Print it.
             */



            #region Task_1
            Book book = new Book()
            {
                Title = "Book Title",
                Pages = 20
            };

            object obj = book;
            Console.WriteLine(obj);
            #endregion


            #region Task_2
            Console.WriteLine(book.ToString());
            Console.WriteLine(book.Equals(book));
            Console.WriteLine(book.GetHashCode());
            Console.WriteLine(book.GetType());
            #endregion

            /*
                Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot divide by zero", and then prints "Done" in a finally block.
             */

            #region Task_3
            try
            {
                int numerator = 10;
                int denominator = 0;
                int result = numerator / denominator;
                Console.WriteLine(result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Done");
            }
            #endregion

            /*Declare an int pages = 300; then store it in a double variable without using a cast.*/
            #region Task_4

            int pages = 300;
            double new_pages = pages;
            Console.WriteLine(new_pages);

            #endregion


            #region Task_5

            //Declare a double price = 49.99; then convert it into an int using a cast.

            double price = 49.99;
            int new_price = (int)price;
            Console.WriteLine(new_price);

            #endregion


            #region Task_6

            //Given string pagesText = "464";, convert it into an int using the Convert class.

            string pagesText = "464";
            int new_pagesText = Convert.ToInt32(pagesText);
            Console.WriteLine(new_pagesText);

            #endregion

            /*
                Given string yearText = "2023";, convert it using int.Parse(). 
                Then given string badText = "abc";, 
                use int.TryParse() to safely try converting it, 
                and print "Invalid number" if it fails.
             */

            #region Task_7

            string yearText = "2023";
            string badText = "abc";
            int new_yearText = int.Parse(yearText);
            Console.WriteLine(new_yearText);
            if (int.TryParse(badText, out int badNumber))
            {
                Console.WriteLine(badNumber);
            }
            else
            {
                Console.WriteLine("Invalid number");
            }



            #endregion


            #region Task_8

            /*Given int pages = 464;, 
             * convert it into a string using ToString() 
             * and print its type using GetType() to prove it's now a string.*/


            int Pages = 464;
            string new_str = Pages.ToString();
            Console.WriteLine(new_str);
            Console.WriteLine(new_str.GetType());


            #endregion

            #region Task_9

            //Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int variable, and print both.

            int copies = 100;
            // Boxing
            object boxedCopies = copies;

            // Unboxing
            int unboxedCopies = (int)boxedCopies;

            Console.WriteLine(boxedCopies);
            Console.WriteLine(unboxedCopies);

            #endregion


            #region Task_10

            //Declare an int? year = null;. Print whether it has a value, then assign it 2023 and print its value.

            int? year = null;
            Console.WriteLine(year.HasValue);

            year = 2023;
            Console.WriteLine(year.HasValue);
            Console.WriteLine(year.Value);


            #endregion

            
        }


    }
}
