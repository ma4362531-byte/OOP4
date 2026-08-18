using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Diagnostics.Contracts;

namespace OOP4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Part1

            //A) What is Abstraction in Object - Oriented Programming?

            // Abstraction is an OOP concept that hides internal implementation details

            //b) Why is abstraction considered one of the four pillars of OOP?

            // It reduces system complexity, enhances security, improves code maintainability, and allows developers to focus on high - level interactions rather than implementation details.

            #region Q2 Part1

            //A) What is the difference between an Abstract Class and an Interface?

            //An Abstract Class can contain implemented methods, fields, and constructor logic, representing an "IS-A" relationship.An Interface contains only method declarations(contracts without state), representing a "CAN-DO" capability.

            // B) When would you choose an Interface instead of an Abstract Class ?

            //Choose an Interface when you want to define a specific capability or contract across unrelated classes, or when you need multiple inheritance of behavior.

 //           c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

 //No, a class cannot inherit from multiple abstract classes because C# supports single class inheritance. Yes, a class can implement multiple interfaces.



            #endregion


            #endregion





        }
    }
}
