using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample1
{ 
    /*
     Class is a closed container where we can bind variables and methods. 
     In C#.Net, class is declared by using class keyword.
    if you create any class must and stood we need to give a classname.
    ==========================
    Syntax to declaring a class: -
    ==========================
  accessmofier class class-name
       {
      Variables;
      Methods ()
      }
    
    */
    //accessmodier class classname
    internal class sipdashboard
    {//curly baracket open
        //members(variables+methods).this varaibles+methods we called as class members

     //Variables or datamembers or state;
//Instance variable or  Non static variable(without static keyword if you creat a variable we called this as non static variable or instance variable)
        int a = 100;//Instance variable or  Non static variable
        static int b = 100;//static variable(Before datatype if you have a static keyword we called this as static variable)
                           //A variable which is declared inside class and before/outside methods called as Instance variable.
                           //Methods() or member functions or behavior
                           //=======================method started=============================

        /*method synatx:
         * qualifier   is optional(qualifier means static or non static)
         *accessmofifier qualifier returntype methodname(arguments or parameters)
         {
         //method logic or functionality

         }
        parameter less method:-
        =======================
        example1://create the parameter less method(it means method doesn't having a parameters.
        public  void dispaly()          =>()  this is called parameter leass method
        {
        console.writeline("hai");
        }

        parameterized method:-
        ========================

        public  void dispaly(string firstname,string lastname)=>()  this is called parameterized  method
        {
        string fullname=firstname+lastname;
        console.writeline(fullname);
        }



        */
        //qualifier   is optional..(if it is a static  method ..use static keyword)

        // accessmodifier qualifier returntype methodname()
  public  string DispalyName()//this is the method
 {
//A variable which is declared with in a method can be called as Local variable.
//Local variable can be accessed with in the method or  function only.
     string result = "hello hyd";//Local variable.
     Console.WriteLine(result);

     return result;
 }
 //Method is used to perform some opertion or logic on varaibles and return data.
public  int DislayEmployeeNumber()//this is the method
 {//curly bracket open
     int employeenumber = 100;

//if you create a variable inside a method is called "local variable"
     string result = "hello";//Local variable.

     Console.WriteLine(employeenumber);
     return employeenumber+10;
 }//curly bracket close.
 //void method doesn't return any value.(inside void method we are writing logic as per requirment just for exceution purpose.
 //except void remaing all datatypes must be return the value in a method.


          public void excutesiplogic()//void method doesn't return any value.
        {
            Console.WriteLine("excuting sip logic");
        }

 //=========================method ended============================



}//curly bracket close
}
