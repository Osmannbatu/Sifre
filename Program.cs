using System;
using System.Linq;

namespace SifreGucuOlcer
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("\nTest edilecek şifreyi girin (Çıkış için 'q'): ");
                string sifre = Console.ReadLine();

                if (sifre == "q") break;

                int puan = 0;

                if (sifre.Length >= 8) puan++;
                if (sifre.Any(char.IsUpper)) puan++;
                if (sifre.Any(char.IsDigit)) puan++;
                if (sifre.Any(c => !char.IsLetterOrDigit(c))) puan++;

                Console.Write("Sonuç: ");
                if (puan <= 1)
                    Console.WriteLine("Zayıf Şifre (En az 8 karakter, büyük harf, rakam ve sembol ekleyin)");
                else if (puan <= 3)
                    Console.WriteLine("Orta Seviye Şifre (Biraz daha güçlendirilebilir)");
                else
                    Console.WriteLine("Güçlü Şifre!");
            }
        }
    }
}
