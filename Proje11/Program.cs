namespace Proje11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Metni Giriniz:");
                string Metin = Console.ReadLine();

                string[] KelimeDizisi = Metin.Split(' ');

                string Kisaltma = "";

                foreach (string Kelime in KelimeDizisi)
                {
                    Kisaltma += Kelime[0].ToString() + ".";
                }

                Console.WriteLine(Kisaltma.ToUpper());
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

