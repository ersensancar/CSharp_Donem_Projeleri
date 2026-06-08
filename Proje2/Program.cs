namespace Proje2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double Sayi1;
            double Sayi2;
            double Sonuc;
            string Metin1;
            string Metin2;

           Console.Write("1.Sayıyı Giriniz:");
           Metin1 = Console.ReadLine();
           Sayi1 = Convert.ToDouble(Metin1);

           Console.Write("2.Sayıyı Giriniz:");
           Metin2 = Console.ReadLine();
           Sayi2 = Convert.ToDouble(Metin2);

           Sonuc = (Sayi1 + Sayi2) / 2d;

           Console.WriteLine("{0} sayısı ile {1} sayısının aritmetik ortalaması {2} olur.",  Sayi1,Sayi2,Sonuc);




        }
    }
}
