using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsAtMethodLevelExample
{
    internal class Program
    {
        //this is one generic method.
        /*Generic Method Synatx:
         * ========================
         * accessmodifier qualifier returntype methodname<typeparamter>(typename refrencevariablename)
         * {
         *  //write your logic.
         * }
         * 
         * 
         * 
         * <>   we called angle brackests (or)placeholders
         */
        public static void display<tp>(tp t)//this is onegeneric method
        {
            Console.WriteLine(t);
        }
      
        static void Main(string[] args)//this is one method
        {
            display<int>(10);//if you pass int datatype.that method is accepting int datatype values
            display<string>("hai");//i am passing string values to that mehod.
            display<bool>(true);
            display<float>(10.0f);
            display<double>(10.0);
            Console.ReadLine();
        }
    }
}
/*
Generic allows to define classes and methods with placeholder. 
C# compiler replaces these placeholders with specified type at compile time.
Generics are used to create general purpose classes and methods.
We must use angle <> brackets to define generics. 
The angle brackets are used to declare a class or method as generic type..
Generics are used to represent type safe data structures.
 These are introduced from .net 2.0version
 These are also called as general data types
 By using generics, we can confirm data types at runtime
 Generics avoids type casting like boxing of Unboxing
 These are implemented by using “generic “notation
 It consists of place holder and type parameter
 Placeholder is represented by angular braces (“<>”)
 Type parameter is a parameter or available name used to pass the required data type name to the generic notation.
 Generics are defined by using “<>’
 We can apply generics for variables, methods. Class, constructors, properties etc
Syntax:-
<tp> (tp variable)
*/