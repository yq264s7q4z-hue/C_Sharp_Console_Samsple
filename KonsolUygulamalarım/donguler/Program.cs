using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Donguler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Döngü Nedir?
            Döngü bir kod parçasının birden fazla kere çalışması gerektiğinde kurulan otomatik program akışı ifadeleridir. Bir kodun kaz kez ya da hangi koşula göre tekrarlanacağı kod yapısında belirtilir.

            Kendi döngü yapımızıkurabileceğimiz gibi hazır döngü yapılarını da kullanabiliriz.

            En sık kullanılan Döngü yapıları :
            1. FOR .. NEXT döngüsü :
             For kodlama yapısı:
            for (değişken tanımı;koşul;değişken değeri artırımı)
            { 
                //kodlar
            }
             
             
             
             */

            Console.WriteLine("Kendi döngü yapımız ile yazdırıldı."  );
            Console.WriteLine("----------------------------------");

            int sayac = 0;
            int adet = 10;

        tekrar:
            if (sayac < adet)
            {
                Console.WriteLine(sayac+1);
            }
            else
            {
                goto bitir;
            }
                //sayac = sayac + 1;

                //sayac += 1;

                sayac++;

            goto tekrar;
        bitir:

            Console.WriteLine("----------------------------------");

            Console.WriteLine("FOR DÖNGÜSÜ");

            for (int i = 1; i <= adet; i++) {
                Console.WriteLine(i);                      
            }

            Console.WriteLine("----------------------------------");

            int toplam = 0;
            int min = 1;
            int max = 100;

            for (int i = min; i <= max; i++)
            {
                //toplam = toplam + i;
                toplam += i;
            }

            Console.WriteLine(min + "-" + max + " arası sayıların toplamı:" + toplam);

            Console.WriteLine("{0}-{1} arası sayıların toplamı:{2}",min,max,toplam);

            Console.WriteLine("--------------------------------------------------");

            toplam = 0;

            for (int i = 1; i <= 100; i+=2)
            {
                toplam = toplam + i;
            }
            Console.WriteLine("1-100 arası tek sayıların toplamı:{0}",toplam);

            toplam = 0;
            for (int i = 1; i <=100; i++)
            {
                if (i % 2 == 1)
                {
                    toplam += i;
                }
            }
            Console.WriteLine("1-100 arası tek sayıların toplamı:{0}", toplam);

            adet = 0;

            for (int i = 100; i >=1; i--)
            {
                if (i%2==0)
                {
                    adet++;
                }
            }

            Console.WriteLine("100-1 arası çift sayıların adedi:{0}", adet);
            Console.WriteLine("----------------------------------");

            for (int i = 1; i <= 10; i++)
            { 
                if ((i % 2) == 0)

                {
                    continue;

                }
                Console.WriteLine(i);
            }
            for (int i = 1; i <= 10; i++)
            {
                if ((i % 2) == 0)

                {
                    break;

                }
                Console.WriteLine(i);
            }

            Console.WriteLine("----------------------------------");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("WHILE Döngüsü" );
            int sayi = 0;
            int sayiToplami = 0;

            while (sayi >= 0)
                sayiToplami+= sayi;
                Console.WriteLine("Bir sayı giriniz.Çıkmak için negatif bir sayı giriniz");
                

            try
            {
                sayi = Convert.ToInt32(Console.ReadLine());

            }
            catch (Exception)
            {

                sayi = 0;

                Console.Writeline(Toplam: {0}",sayiToplami);
                if (sayi > 0)

                    sayiToplami += sayi;

            }  sayiToplami += sayi;
            Console.WriteLine ("Toplam :{0}",sayiToplami);

            Console.ReadKey();

            //while döngüsü

        }
    }
}
