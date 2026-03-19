using System;
using System.Collections.Generic;
using System.Text;

namespace LibrarySystem
{
    internal interface IFineCalculator
    {
        static void CalculateFine(int daysLate)
        {
            Console.WriteLine($"The Fine for late Return is : {daysLate * 1.25}$");
        }
    }
}
