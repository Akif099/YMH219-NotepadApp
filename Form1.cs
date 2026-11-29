namespace NotepadApp
{
    public partial class Form1 : Form
    {
        // Notlar kullanıcının AppData klasöründe tutulur:
        // C:\Users\<kullanıcı>\AppData\Roaming\YMH219-NotepadApp\notlar.json
        private readonly NotYoneticisi yonetici = new NotYoneticisi(
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-NotepadApp",
                "notlar.json"));

        // Şu an düzenlenen not. null ise "yeni not" yazılıyor demektir.
        private Not? seciliNot = null;

        // Listeyi kodla yenilerken SelectedIndexChanged olayının tetiklenmesini yok saymak için
        private bool listeGuncelleniyor = false;

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            btnYeni.Click += btnYeni_Click;
            btnKaydet.Click += btnKaydet_Click;
            btnSil.Click += btnSil_Click;
            btnDisaAktar.Click += btnDisaAktar_Click;
        }

        // Uygulama açılınca notları dosyadan otomatik yükle
        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                yonetici.Yukle();
                DurumYaz($"{yonetici.Notlar.Count} not yüklendi. Kayıt dosyası: {yonetici.DosyaYolu}");
            }
            catch (InvalidDataException ex)
            {
                // Dosya bozuk: boş listeyle devam edilir
                MessageBox.Show(ex.Message, "Bozuk dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumYaz("Not dosyası bozuktu, boş liste ile başlatıldı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Notlar yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Notlar yüklenemedi.");
            }

            ListeyiYenile();
            YeniNotModu();
        }

        private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listeGuncelleniyor)
                return;

            // ListBox'taki öğeler doğrudan Not nesneleri; "is" ile tür kontrolü yapıp alıyoruz
            if (lstNotlar.SelectedItem is Not not)
            {
                seciliNot = not;
                txtBaslik.Text = not.Baslik;
                txtIcerik.Text = not.Icerik;
                TarihleriGoster();
            }
        }

        private void btnYeni_Click(object? sender, EventArgs e)
        {
            YeniNotModu();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = txtIcerik.Text;

            if (baslik.Length == 0 && icerik.Trim().Length == 0)
            {
                MessageBox.Show("Boş not kaydedilemez. Başlık veya içerik yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (seciliNot == null)
                {
                    seciliNot = yonetici.Ekle(baslik, icerik);
                    DurumYaz($"Yeni not eklendi: {seciliNot}");
                }
                else
                {
                    yonetici.Guncelle(seciliNot, baslik, icerik);
                    DurumYaz($"Not güncellendi: {seciliNot}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Not kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ListeyiYenile();
            TarihleriGoster();
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show($"\"{seciliNot}\" silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                string silinen = seciliNot.ToString();
                yonetici.Sil(seciliNot);
                DurumYaz($"Not silindi: {silinen}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Not silinemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ListeyiYenile();
            YeniNotModu();
        }

        // Seçili notu düz metin (.txt) olarak dışa aktarır
        private void btnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Dışa aktarmak için önce bir not seçin veya kaydedin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Dosya adında kullanılamayan karakterleri (\ / : * ? " < > |) "_" ile değiştir
            string dosyaAdi = seciliNot.ToString();
            foreach (char c in Path.GetInvalidFileNameChars())
                dosyaAdi = dosyaAdi.Replace(c, '_');

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = dosyaAdi + ".txt";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                // StreamWriter: dosyaya yazmak için bir "akış" açar; using bitince dosya kapatılır
                using (StreamWriter yazici = new StreamWriter(dialog.FileName))
                {
                    yazici.Write(seciliNot.DuzMetinHali());
                }

                DurumYaz($"Dışa aktarıldı: {dialog.FileName}");
                MessageBox.Show($"Not dışa aktarıldı:\n{dialog.FileName}", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---- Yardımcı metotlar ----

        // Listeyi en son düzenlenen not en üstte olacak şekilde yeniden doldurur
        private void ListeyiYenile()
        {
            listeGuncelleniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();

            foreach (Not not in yonetici.Notlar.OrderByDescending(n => n.DuzenlemeTarihi))
                lstNotlar.Items.Add(not);

            if (seciliNot != null)
                lstNotlar.SelectedItem = seciliNot;

            lstNotlar.EndUpdate();
            listeGuncelleniyor = false;
        }

        private void YeniNotModu()
        {
            seciliNot = null;
            listeGuncelleniyor = true;
            lstNotlar.ClearSelected();
            listeGuncelleniyor = false;
            txtBaslik.Clear();
            txtIcerik.Clear();
            lblTarih.Text = "Yeni not (henüz kaydedilmedi)";
            txtBaslik.Focus();
        }

        private void TarihleriGoster()
        {
            if (seciliNot == null)
                return;

            lblTarih.Text = $"Oluşturma: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}   ·   " +
                            $"Son düzenleme: {seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {mesaj}";
        }
    }
}
