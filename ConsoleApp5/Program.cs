using ConsoleApp5;
using System;
using System.Security.Cryptography.X509Certificates;
namespace app
{
   class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1\n");

            double add = Calculator.Add(666, 77.7);
            Console.WriteLine(add);
            double sub = Calculator.Substract(218, 18);
            Console.WriteLine(sub);
            double mult = Calculator.Multiply(6, 7);
            Console.WriteLine(mult);
            double div = Calculator.Divide(19, 5);
            Console.WriteLine(div);
            double divErrorTest = Calculator.Divide(1, 0);
            Console.WriteLine(divErrorTest);

            Console.WriteLine("\n Задание 2 \n");

            ProgramConfig.configToShow();

            Console.WriteLine("\n Задание 3 \n");

            ObjectCounter firtstObject = new ObjectCounter();
            ObjectCounter secondObject = new ObjectCounter();
            ObjectCounter thirdObject = new ObjectCounter();
            ObjectCounter fourthObject = new ObjectCounter();
            
            ObjectCounter.CounterToShow();

            Console.WriteLine("\n Задание 4 \n");

            Book book = new Book("666-666-67-67-6999-00", "Лабубу", "Мегатрон");
            book.infoToShow();

            Console.WriteLine("\n Задание 4 \n");

            Settings.configToShow();
        }
    }
}