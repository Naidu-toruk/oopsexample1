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
       sipdashboard objectname = new sipdashboard();
//objectname is used to call the method and syntax is objectname.methodname();
            int result1 = objectname.DislayEmployeeNumber();
            Console.WriteLine(result1);//print the data in console window
            string result2=objectname.DispalyName();
            Console.WriteLine(result2);
            objectname.excutesiplogic();
        }
    }
}
