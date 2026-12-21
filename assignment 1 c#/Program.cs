
#region Q 1
//Book book = new Book { Title = "Clean Code", Pages = 464 };
//object objBook = book;
//Console.WriteLine(objBook);
#endregion
#region Q2
//using System;

//class Program
//{
//    static void Main()
//    {
//        Book book = new Book { Title = "Clean Code", Pages = 464 };
//        object objBook = book;
//        Console.WriteLine(objBook);
//    }
//}
#endregion
#region Q3
//using System;

//class Program
//{
//    static void Main()
//    {
//        Book book = new Book { Title = "Clean Code", Pages = 464 };

//        Console.WriteLine(book.ToString());
//        Console.WriteLine(book.Equals(book));   // True
//        Console.WriteLine(book.GetHashCode());
//        Console.WriteLine(book.GetType());      // Book
//    }
//}
#endregion
#region Q4
//string pagesText = "464";
//int pages = int.Parse(pagesText);
#endregion
#region Q5
//try
//{
//    int numerator = 10;
//    int denominator = 0;
//    int result = numerator / denominator;
//    Console.WriteLine(result);
//}
//catch (DivideByZeroException)
//{
//    Console.WriteLine("Cannot divide by zero");
//}
//finally
//{
//    Console.WriteLine("Done");
//}
#endregion
#region Q6
//int pages = 300;
//double pagesAsDouble = pages;
//Console.WriteLine(pagesAsDouble); // 300
#endregion
#region Q7
//double price = 49.99;
//int intPrice = (int)price;
//Console.WriteLine(intPrice); // 49
#endregion
#region Q8
//string pagesText = "464";
//int pages = Convert.ToInt32(pagesText);
//Console.WriteLine(pages); // 464
#endregion
#region Q9
//string yearText = "2023";
//int year = int.Parse(yearText);
//Console.WriteLine(year); // 2023

//string badText = "abc";
//if (int.TryParse(badText, out int badYear))
//{
//    Console.WriteLine(badYear);
//}
//else
//{
//    Console.WriteLine("Invalid number");
//}
#endregion
#region Q10
//int pages = 464;
//string pagesAsString = pages.ToString();
//Console.WriteLine(pagesAsString.GetType()); 
#endregion
#region Q11
//int pages = 464;
//string pagesText = pages.ToString();
//Console.WriteLine(pagesText.GetType()); // System.String
#endregion
#region Q12
//int copies = 100;
//object boxedCopies = copies;            // Boxing
//int unboxedCopies = (int)boxedCopies;   // Unboxing

//Console.WriteLine($"Boxed: {boxedCopies}, Unboxed: {unboxedCopies}");
#endregion
#region Q13
//int? year = null;
//Console.WriteLine(year.HasValue); 

//year = 2023;
//Console.WriteLine(year.Value);    
#endregion
#region Q14
//string? reviewer = null;
//Console.WriteLine(reviewer is null); 
#endregion
#region Q15
//Book? book = null;
//string? title = book?.Title;
//Console.WriteLine(title ?? "No book");
#endregion
#region     Q16
//Book? book = null;
//string? title = book?.Title;

//Console.WriteLine(title ?? "Untitled");

//title ??= "Untitled";
//string finalTitle = title!; 
//Console.WriteLine(finalTitle);
#endregion
#region Q17
//string? name = "Ahmed";
//string confirmedName = name!;
//Console.WriteLine(confirmedName);

#endregion