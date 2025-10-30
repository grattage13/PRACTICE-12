using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Calculator
    {
        public static double Add(double firstNumber, double secondNumber)
        {
           double addResult = firstNumber + secondNumber;
           Console.Write($"Результат сложения: {firstNumber} + {secondNumber} = ");
            return addResult;
            
        }

        public static double Substract(double firstNumber, double secondNumber)
        {
            double subResult = firstNumber - secondNumber;
            Console.Write($"Результат вычетания: {firstNumber} - {secondNumber} = ");
            return subResult;
        }

        public static double Multiply(double firstNumber, double secondNumber)
        {
           double multResult = firstNumber * secondNumber;
            Console.Write($"Результат умножения: {firstNumber} * {secondNumber} = ");
            return multResult;
        }

        public static double Divide(double firstNumber, double secondNumber)
        {
            if (secondNumber == 0)
            {
                Console.WriteLine("На ноль делить нельзя!!!");
                return 0;
            }
            else
            {
                double divResult = firstNumber / secondNumber;
                Console.Write($"Результат деления: {firstNumber} / {secondNumber} = ");
                return divResult;
            }
        }

    }
}
