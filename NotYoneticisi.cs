using System.Text.Encodings.Web;
using System.Text.Json;

namespace NotepadApp
{
    // Notların listesini tutar ve JSON dosyasına kaydetme/yükleme işlerini yapar.
    // Form "nasıl kaydedildiğini" bilmez; sadece bu sınıfı kullanır (sorumlulukların ayrılması).
    public class NotYoneticisi
    {
        private readonly string dosyaYolu;

        public List<Not> Notlar { get; private set; } = new List<Not>();

        // Türkçe karakterler JSON'da ş gibi değil, okunur şekilde yazılsın
        private static readonly JsonSerializerOptions jsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public NotYoneticisi(string dosyaYolu)
        {
            this.dosyaYolu = dosyaYolu;
        }

        public string DosyaYolu => dosyaYolu;

        // Dosyadan notları okur (deserialize).
        // Dosya yoksa: ilk açılış, boş listeyle başla.
        // Dosya bozuksa: yedeğini alır ve hatayı yukarı (forma) bildirir.
        public void Yukle()
        {
            if (!File.Exists(dosyaYolu))
            {
                Notlar = new List<Not>();
                return;
            }

            string json = File.ReadAllText(dosyaYolu);

            try
            {
                Notlar = JsonSerializer.Deserialize<List<Not>>(json, jsonAyarlari) ?? new List<Not>();
            }
            catch (JsonException)
            {
                // Bozuk dosyayı silmek yerine yedekliyoruz, veri kaybolmasın
                string yedek = dosyaYolu + ".bozuk_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                File.Copy(dosyaYolu, yedek, overwrite: true);
                Notlar = new List<Not>();
                throw new InvalidDataException($"Not dosyası bozuk olduğu için okunamadı. Yedeği alındı:\n{yedek}");
            }
        }

        // Notları dosyaya yazar (serialize)
        public void Kaydet()
        {
            string? klasor = Path.GetDirectoryName(dosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string json = JsonSerializer.Serialize(Notlar, jsonAyarlari);
            File.WriteAllText(dosyaYolu, json);
        }

        public Not Ekle(string baslik, string icerik)
        {
            Not yeni = new Not { Baslik = baslik, Icerik = icerik };
            Notlar.Add(yeni);
            Kaydet();
            return yeni;
        }

        public void Guncelle(Not not, string baslik, string icerik)
        {
            not.Baslik = baslik;
            not.Icerik = icerik;
            not.DuzenlemeTarihi = DateTime.Now;
            Kaydet();
        }

        public void Sil(Not not)
        {
            Notlar.Remove(not);
            Kaydet();
        }
    }
}
