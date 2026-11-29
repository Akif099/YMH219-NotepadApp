namespace NotepadApp
{
    // Tek bir notu temsil eden sınıf (model).
    // JSON'a serileştirilirken bu public özellikler (property) dosyaya yazılır.
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        // ListBox bir nesneyi gösterirken ToString() metodunu çağırır.
        // override ederek listede başlığın görünmesini sağlıyoruz.
        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız not)" : Baslik;
        }

        // Notu .txt olarak dışa aktarırken kullanılacak düz metin hali
        public string DuzMetinHali()
        {
            return $"Başlık: {Baslik}{Environment.NewLine}" +
                   $"Oluşturma: {OlusturmaTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}" +
                   $"Düzenleme: {DuzenlemeTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}" +
                   $"{new string('-', 40)}{Environment.NewLine}" +
                   Icerik;
        }
    }
}
