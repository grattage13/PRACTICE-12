using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Settings
    {
        private static readonly string settings;
        static Settings()
        {
            settings = "С:\\labubu\\labubuconfig\\config.xml";
        }
        public static void configToShow()
        {
            Console.WriteLine($"Путь к конфигу: {settings}");
        }
    }
}
