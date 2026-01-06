using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace opertorler
{
    internal class Program
    {
        private static bool boolSonuc;

        static void Main(string[] args)
        {
            int sayi1= 5;
            int sayi2 = 10;


            double dblsonuc;
            bool bollsonuc;

            boolSonuc =  sayi1 == sayi2;
            sayi2 *= sayi1;
            

            Console.WriteLine(sayi2);
            sayi1++;

            
            sayi1 = sayi1;
            
        Console.WriteLine(boolSonuc);
        Console.WriteLine(boolSonuc);
            sayi2 = sayi1;

            sayi1 += sayi1;
            Console.WriteLine(sayi1);
            Console.WriteLine(sayi2 % sayi1);



         Console.ReadKey();


        }





    }
}
