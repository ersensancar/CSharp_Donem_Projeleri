namespace Proje22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                StreamWriter sw = new StreamWriter("D:\\Sample.txt");
                sw.WriteLine("Hello World!!");
                sw.WriteLine("From the StreaWriter class");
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
        }
    }
}
