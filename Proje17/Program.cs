using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Proje17
{
    class Program
    {
        // İnternet üzerinden veri çekeceğimiz için Main metodunu 'async Task' yapıyoruz.
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Bilgisayar Terimleri Sözlüğüne Hoş Geldiniz ===");
            Console.WriteLine("Çıkış yapmak için 'q' tuşuna basabilirsiniz.\n");

            // Web istekleri yapmak için bir HttpClient nesnesi oluşturuyoruz.
            // 'using' bloğu, işlem bittiğinde bellekten güvenlice silinmesini sağlar.
            using HttpClient client = new HttpClient();

            while (true)
            {
                Console.Write("Aramak istediğiniz terimi girin (örn: işlemci, anakart): ");
                string kelime = Console.ReadLine()?.Trim();

                // Çıkış kontrolü
                if (string.IsNullOrEmpty(kelime) || kelime.ToLower() == "q")
                {
                    Console.WriteLine("Programdan çıkılıyor...");
                    break;
                }

                try
                {
                    // 1. TDK'nın API adresine kelimemizi ekleyerek URL oluşturuyoruz.
                    string url = $"https://sozluk.gov.tr/gts?ara={kelime}";

                    // 2. Belirtilen adrese HTTP GET isteği atıyoruz.
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode(); // Bağlantıda sorun varsa hata fırlatır.

                    // 3. Gelen cevabı metin (JSON) olarak okuyoruz.
                    string jsonCevap = await response.Content.ReadAsStringAsync();

                    // TDK API'si kelimeyi bulamazsa [{"error":"Sonuç bulunamadı"}] şeklinde yanıt döner.
                    if (jsonCevap.Contains("\"error\""))
                    {
                        Console.WriteLine($"\n[!] '{kelime}' terimi TDK sözlüğünde bulunamadı.\n");
                        continue;
                    }

                    // 4. JSON verisini C#'ın anlayabileceği bir dokümana dönüştürüyoruz.
                    using JsonDocument doc = JsonDocument.Parse(jsonCevap);
                    JsonElement root = doc.RootElement;

                    Console.WriteLine($"\n--- {kelime.ToUpper()} İÇİN BULUNAN ANLAMLAR ---");

                    // API, sonucu bir dizi (array) olarak döndürür. İlk elemanın içindeki 'anlamlarListe'sine ulaşıyoruz.
                    var anlamlarListesi = root[0].GetProperty("anlamlarListe");

                    // 5. Anlamlar listesi içinde dönerek (loop) her bir açıklamayı ekrana yazdırıyoruz.
                    int sayac = 1;
                    foreach (var anlamItem in anlamlarListesi.EnumerateArray())
                    {
                        string aciklama = anlamItem.GetProperty("anlam").GetString();
                        Console.WriteLine($"{sayac}. {aciklama}");
                        sayac++;
                    }
                    Console.WriteLine("--------------------------------------------\n");
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"\n[Hata] İnternet bağlantısında bir sorun oluştu: {e.Message}\n");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\n[Hata] Beklenmeyen bir durum oluştu: {e.Message}\n");
                }
            }
        }
    }
}