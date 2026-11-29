# YMH219 - Not Defteri (Dosya İşlemleri + Serileştirme)

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması. Notlar JSON biçiminde bir dosyaya **serileştirilerek** kaydedilir. Uygulama kapatılıp açıldığında notlar otomatik olarak geri yüklenir.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- `System.Text.Json`: serileştirme (serialize / deserialize)
- `System.IO`: `File`, `StreamWriter`, `Directory`, `Path`
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/Akif099/YMH219-NotepadApp.git
   ```
2. `NotepadApp.csproj` dosyasını **Visual Studio 2022 veya üzeri** ile açın (.NET 10 SDK gereklidir).
3. **F5** ile derleyip çalıştırın.

## Özellikler

- **Not ekleme / listeleme / düzenleme / silme:** Her not bir başlık ve içerikten oluşur. Notlar solda, en son düzenlenen en üstte olacak şekilde listelenir. Silmeden önce onay istenir.
- **Tarih takibi:** Her notun oluşturma ve son düzenleme tarihi tutulur ve gösterilir.
- **JSON ile kalıcı kayıt:** Notlar `%AppData%\YMH219-NotepadApp\notlar.json` dosyasına kaydedilir. Her ekleme, düzenleme ve silmeden sonra otomatik kaydedilir. Uygulama açılırken otomatik yüklenir.
- **.txt dışa aktarma:** Seçili not; başlık, tarihler ve içerikle birlikte düz metin dosyası olarak kaydedilir.
- **Hata yönetimi:**
  - Kayıt dosyası yoksa (ilk açılış) uygulama boş listeyle başlar.
  - Kayıt dosyası bozuksa silinmez; yedeği alınır (`notlar.json.bozuk_<tarih>`), kullanıcı uyarılır ve uygulama boş listeyle açılır.
  - Dosya okunamaz ya da yazılamazsa (izin yok, disk dolu vb.) uygulama çökmez, hata mesajı gösterilir.
  - Boş not kaydedilmeye çalışılırsa kullanıcı uyarılır.

## Nesne Tabanlı Tasarım

| Sınıf | Görevi |
|---|---|
| `Not` | Tek bir notu temsil eder: `Id`, `Baslik`, `Icerik`, `OlusturmaTarihi`, `DuzenlemeTarihi`. `ToString()` override edilerek listede başlık gösterilir. |
| `NotYoneticisi` | Notları `List<Not>` içinde tutar; ekleme, güncelleme, silme ve JSON dosyasına kaydetme/yükleme işlemlerini yapar. |
| `Form1` | Kullanıcı arayüzü. Veriyi doğrudan dosyaya yazmaz, `NotYoneticisi` sınıfını kullanır. |

## Ekran Görüntüleri

**Uygulama yeniden açıldığında notlar otomatik yüklenir:**

![Notlar yüklendi](screenshots/1-notlar-yuklendi.png)

**Not düzenleme ve silme onayı:**

![Silme onayı](screenshots/2-silme-onayi.png)

**Notu .txt olarak dışa aktarma:**

![Dışa aktarma](screenshots/3-disa-aktarma.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Kaydedilmemiş değişiklikler varken başka bir not seçilirse veya uygulama kapatılırsa kullanıcı uyarılmaz, değişiklikler kaybolur.
- Arama/filtreleme, kategori/etiket ve zengin metin (RichTextBox) biçimlendirme henüz yoktur.
- Notlar tek bir yerel dosyada tutulur; senkronizasyon veya şifreleme yoktur.

## Geliştirici

- **Ad Soyad:** Ahmet Akif Yılmaz
- **Öğrenci No:** 250542011
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
