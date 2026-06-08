namespace Proje18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Satır sayısını giriniz:");
                int Sayi = Convert.ToInt32(Console.ReadLine());

                string Sonuc = "";

                for (int i = 0; i < Sayi; i++)
                {
                    Sonuc += "*";
                    Console.WriteLine(Sonuc);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("HATA: {0}", ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}
