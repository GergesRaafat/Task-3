using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            /* Q1 */
            //  Console.WriteLine("enter num");
            //string N=  Console.ReadLine();
            //  try
            //  {
            //      int s = int.Parse(N);
            //      Console.WriteLine(s);
            //  } 

            //  catch (FormatException)
            //  {
            //      Console.WriteLine("Format Exception");

            //  }


            //int c = Convert.ToInt32(N);
            // Console.WriteLine(c);

            /*
            // int.Parse print null exeption
            // convert.toint32 print 0
            */

            /* Q2 */
            //Console.WriteLine("enter num");
            //string N = Console.ReadLine();

            //if (int.TryParse(N, out int x))
            //{

            //    Console.WriteLine(x+"valid");
            //}

            //else 
            //{
            //    Console.WriteLine("Format Exception");

            //}
            //If the input comes from a user → always use TryParse.
            //Use Parse only when you are 100 % sure the input is valid.

            /* Q3 */
            //object obj;

            //obj = 10;
            //Console.WriteLine(obj.GetType());
            //Console.WriteLine(obj.GetHashCode());

            //obj = 9.5;
            //Console.WriteLine(obj.GetType());
            //Console.WriteLine(obj.GetHashCode());

            //obj = "Hello";
            //Console.WriteLine(obj.GetType());
            //Console.WriteLine(obj.GetHashCode());

            //Hashcode method return place in memory of the object

            /* Q4 */


            //object p1 = 20;

            //object p2 = p1;
            //p1 = 30;
            //Console.WriteLine(p2);

            //Reference equality checks whether two references point to the same object in memory.

            /* Q5 */
            //string n = "Hello";
            //Console.WriteLine(n.GetHashCode());
            //n += " World";
            //Console.WriteLine(n.GetHashCode());
            //Console.WriteLine(n);
            //Strings are immutable in C#. When you modify a string, a new string object is created in memory.
            //Strings are immutable in C# to ensure thread safety, enable string interning, maintain hash-code stability, and prevent unintended side effects.

            /* Q6 */
            //StringBuilder lsb = new StringBuilder("Hi Willy");

            //Console.WriteLine(lsb.GetHashCode());
            //lsb.Append("!");
            //Console.WriteLine(lsb.GetHashCode());
            //Console.WriteLine(lsb.ToString());
            //StringBuilder improves performance by modifying a single mutable buffer instead of creating new string objects during concatenation.

            /* Q7 */
            //Console.WriteLine("enter 2 num");
            //int x =int.Parse(Console.ReadLine());
            //int y = int.Parse(Console.ReadLine());

            ////first method
            //string Msg = "res : " + x + " + " + y + " = " + (x + y);
            //Console.WriteLine(Msg);

            ////second method
            //Console.WriteLine("res : {0} + {1} = {2}", x, y, (x + y));

            ////third
            //Console.WriteLine($"res : {x} + {y} = {x + y}");

            //String interpolation is most used because it offers the best readability, maintainability, and modern compiler optimizations.

            /* Q8 */
            //StringBuilder sb = new StringBuilder("hello world");

            //sb.Append(" c# ");
            //Console.WriteLine(sb.ToString());

            //sb.Replace("world", "gerges");
            //Console.WriteLine(sb.ToString());

            //sb.Insert(6,"sir ");
            //Console.WriteLine(sb.ToString());

            //sb.Remove(6, 4);
            //Console.WriteLine(sb.ToString());

            // StringBuilder is designed with a mutable, expandable buffer that allows in-place modifications, avoiding repeated allocations and making it efficient for frequent string changes.



            /*  What’s Enum data type, when is it used? And name three common built_in enums used frequently? */
            //    enum (enumeration) is a value type that represents a fixed set of named constants
            //    Status s = (Status)10; // possible, but logically wrong

            //Three common built-in enums used frequently:

            //    DayOfWeek today = DateTime.Now.DayOfWeek;

            //    ConsoleColor consoleColor = ConsoleColor.Green;
            //    
            //  FileAccess fileAccess = FileAccess.ReadWrite;
            //OR
            //  FileStream fs = new FileStream("test.txt", FileMode.Open);

            /* Q9 */

            //Use string when the text is:
            //- Short in length
            //- Infrequently modified
            //One-time or few concatenations

            //Use StringBuilder when the text is:
            //- Long in length
            //- Frequently modified or concatenated
            //Built in loops
            // large text

            /* https://www.linkedin.com/in/gerges-raafat-aa80ab27a/ */ // New post










        }
    }
}
