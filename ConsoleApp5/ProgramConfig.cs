using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class ProgramConfig
    {
        private const string programVersion = "1.3";
        private const string programDeveloper = "Ослов И. А.";

        public static void configToShow()
        {
            Console.WriteLine($"Версия программы: {programVersion}");
            Console.WriteLine($"Версия программы: {programDeveloper}");
        }
    }
}