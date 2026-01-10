using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample1
{
//accessmodifier class classname
    internal class Program
    {
      
       
        static void Main(string[] args)
        {
            //if you want to access the class outside you need to create the object for that class.
            // Syntax: classname objectname = new classname();
            //Here our classname is sipdashboard.
            sipdashboard objectname = new sipdashboard();//this is the creation object.
            //without creation of object we can't access the classmembers.
            //by using object we can access the class members(variables,methods)
            //accessing the class variables (objectname.variablename)
            //accessing the methods inside class(objectname.methodname())
            //========calling parametless(without parameters) method===========
            //objectname is used to call the method or variables and syntax is objectname.methodname();
            int result1 = objectname.DislayEmployeeNumber();
            Console.WriteLine(result1);//print the data in console window
            string result2=objectname.DispalyName();//if  you want to go inside method excution FN+F11 USED.
            Console.WriteLine(result2);
            objectname.excutesiplogic();//this is the method method,it is doesnot return any value.
            //For line by line exceution FN+F10.
            //For Going Inside method use FN+F11.
            //========calling parametrized(with parameters) method===========
            //calling paramerized string method and storing the string return value into one variable.
            //if method is returning string value we need to store that result  in the string variable
            //if method is returning int value we need to store that result in the int variable
            //if method is returning double value we need to store that result in the double variable
            //if method is returning bool value we need to store that result in the bool variable.
            //except void if method is returning any datatype we need to store that result in that variable.
            //**********To call the methods inside class we will use (objectname.methodname(parmaters);
           string stringResult = objectname.caluclateFullname("sachin", "Tendulkar");
           int intResult = objectname.AddingTwoNumbers(10, 20);
           double doubleResult= objectname.AddingDecimalvalues(10.1, 10.2);
           bool boolResult = objectname.IsValideData(11, 9);
           Console.WriteLine(stringResult);//to print the values in command prompt purpose we used writeline() method
           Console.WriteLine(intResult);
           Console.WriteLine(doubleResult);
           Console.WriteLine(boolResult);
        }
    }
}
