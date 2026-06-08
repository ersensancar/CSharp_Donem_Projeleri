namespace Proje23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                StreamWriter sw = new StreamWriter("D:\\DonanimBilgileri.txt");

                sw.WriteLine("İşlemci    : Intel Core i5 2400 Mhz");
                sw.WriteLine("Ekran Kartı: NVIDIA GeForce GTX 1650");
                sw.WriteLine("RAM        : 16 GB DDR4");
                sw.WriteLine("Sabit Disk : 512 GB SSD");

                sw.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
            finally
            {
                Console.WriteLine("İşlem Tamamlandı.");
            }

            Console.ReadKey();
        }
    }
}
        
    

