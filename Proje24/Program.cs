namespace Proje24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Kaç sayı gireceksiniz?");
                int n = Convert.ToInt32(Console.ReadLine());

                double carpim = 1.0;
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine("Sayı giriniz:");
                    double sayi = Convert.ToDouble(Console.ReadLine());
                    carpim = carpim * sayi;
                }

                double sonuc = Math.Pow(carpim, 1.0 / n);
                Console.WriteLine("Geometrik Ortalama: " + sonuc);
            }
            catch (FormatException)
            {
                Console.WriteLine("Hata: Geçersiz sayı girişi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Program sonlandı.");
            }
        }
    }
}
