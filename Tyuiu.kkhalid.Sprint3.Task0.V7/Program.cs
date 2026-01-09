using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using Tyuiu.kkhalid.Sprint3.Task0.V7.Lib;

namespace Tyuiu.kkhalid.Sprint3.Task0.V7
{

    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            double value = 0.75;
            int startValue = 1;
            int stopValue = 20;
            Console.WriteLine("Переменная X = " + value);
            
            Console.WriteLine(" Старт шага = " + startValue );

            Console.WriteLine(" Кониц шага =" + stopValue);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ :                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(" сума рада = " + ds.GetSumSeries(value, startValue, stopValue));
            Console.ReadKey();

        }



    }
}