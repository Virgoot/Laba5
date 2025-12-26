using System;

namespace Lab6_WinForms
{
    public class FunctionCalculator
    {
        public double Calculate(double x)
        {
            return Math.Sin(x) + 2;
        }

        public string GetFormula()
        {
            return "y = sin(x) + 2";
        }
    }
}
