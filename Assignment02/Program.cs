using System;
using System.Drawing;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;

class Program
{
    static void PrintFirstBook(string[] books)
    {
        if (books.Length == 0)
        {
            return;
        }
        Console.WriteLine(books[0]);
    }

    static void Main()
    {

        string title = "Clean Code";
        int pages = 464;
        bool isAvailable = true;
        string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };


        #region Questions 1
        //Declare string title = "clean code";. Call title.ToUpper() and store it in a new variable upperTitle. Print both title and upperTitle to show that title did not change.
        
        string Title = "clean code";
        string upperTitle = Title.ToUpper();
        Console.WriteLine(Title);
        Console.WriteLine(upperTitle);
        #endregion

        #region Questions 2
        //Declare two separate string variables, both set to the literal "Clean Code". Use ReferenceEquals() to check if they point to the same object in memory.
        
        string a = "Clean Code";
        string b = "Clean Code";
        Console.WriteLine(ReferenceEquals(a, b));
        #endregion

        #region Questions 3
        // Create a StringBuilder, Append() the text "Book List", then Append() " - Updated" onto the same object.Print the final result.

        StringBuilder sb = new StringBuilder();
        sb.Append("Book List");
        sb.Append(" - Updated");
        Console.WriteLine(sb);
        #endregion

        #region Questions 4
        // Using the StringBuilder from the question above, use Replace() to change "Book List" into "Library". Print the result.

        sb.Replace("Book List", "Library");
        Console.WriteLine(sb);
        #endregion

        #region Questions 5
        // Given string title = "Clean Code"; and int pages = 464;, build the sentence "Book: Clean Code, Pages: 464" using the + operator

        string sentence1 = "Book: " + title + ", Pages: " + pages;
        Console.WriteLine(sentence1);
        #endregion

        #region Questions 6
        //Build the same sentence as above, but using string interpolation ($"...").

        string sentence2 = $"Book: {title}, Pages: {pages}";
        Console.WriteLine(sentence2);

        #endregion

        #region Questions 7
        //Build the same sentence again, but using string.Format().

        string sentence3 = string.Format("Book: {0}, Pages: {1}", title, pages);
        Console.WriteLine(sentence3);
        #endregion

        #region Questions 8
        //Given int pages = 464;, write an if / else statement that prints "Long Book" if pages is greater than 300, otherwise prints "Short Book".
    
        if (pages > 300)
        {
            Console.WriteLine("Long Book");
        }
        else
        {
            Console.WriteLine("Short Book");
        }
        #endregion

        #region Questions 9
        // Given int pages = 464; and bool isAvailable = true;, print "You can borrow this book" only if pages is greater than 300 and isAvailable is true.Use the && operator.

        if (pages > 300 && isAvailable == true)
        {
            Console.WriteLine("You can borrow this book");
        }
        #endregion

        #region Questions 10
        // Given string title = "Refactoring";, write a switch statement that prints "Great choice!" if the title is "Clean Code", "Nice pick!" if it's "Refactoring", and "Never heard of it" for anything else.

        string choose = "Refactoring";
        switch (choose)
        {
            case "Clean Code":
                Console.WriteLine("Great choice!");
                break;
            case "Refactoring":
                Console.WriteLine("Nice pick!");
                break;
            default:
                Console.WriteLine("Never heard of it");
                break;
        }
        #endregion

        #region Questions 11
        // Given int pages = 464;, use the ternary operator to store "Long Book" or "Short Book" into a variable sizeLabel(same rule as question 8: long if pages > 300).
        string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
        Console.WriteLine(sizeLabel);
        #endregion

        #region Questions 12
        // Given string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };, use a for loop to print each book with its position number, like 1.Clean Code.
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + books[i]);
        }
        #endregion

        #region Questions 13
        // Using the same books array, use a while loop to print every book title.
        int i = 0;
        while (i < books.Length)
        {
            Console.WriteLine(books[i]);
            i++;
        }
        #endregion

        #region Questions 14
        // Write a do-while loop that prints "Checking book..." exactly 3 times.

        int m = 0;
        do
        {
            Console.WriteLine("Checking book...");
            m++;
        } while (m < 3);
        #endregion

        #region Questions 15
        // Using the same books array, use a foreach loop to print every book title.
        foreach (string book in books)
        {
            Console.WriteLine(book);
        }
        #endregion

        #region Questions 16
        // Using the same books array, loop through it and print each title, but stop completely (break) once you reach "Refactoring".
        foreach (string book in books)
        {
            if (book == "Refactoring")
            {
                break;
            }
            Console.WriteLine(book);
        }
        #endregion

        #region Questions 17
        // Using the same books array, print every title except "The Pragmatic Programmer" (skip it with continue, don't stop the loop).

        foreach (string book in books)
        {
            if (book == "The Pragmatic Programmer")
            {
                continue;
            }
            Console.WriteLine(book);
        }
        #endregion

        #region Questions 18
        // Write a method PrintFirstBook() that prints the first book in the books array. If the array is empty, use return to exit the method early instead of printing anything.

        PrintFirstBook(books);
        PrintFirstBook(new string[0]);

        #endregion

    }


}