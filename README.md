Motto Hotel Otomasyonu (VTYS Projesi)

C# WinForms (.NET) ve Microsoft SQL Server (`OtelDB`) tabanlı otel yönetim ve otomasyon uygulaması. Projenin amacı; müşteri kayıtları, oda envanteri, rezervasyon (Check-In / Check-Out), ödeme takibi ve özel raporlama süreçlerini tek bir masaüstü arayüzde ilişkisel veritabanı kurallarıyla yönetmektir.

Modüller ve Özellikler
* **Ana Ekran (`Form1`):** Sol menü üzerinden tüm modüllere hızlı geçiş ve marka arayüzü.
* **Müşteri İşlemleri (`FrmMusteriIslemleri`):** Ad soyad, telefon, TC kimlik ve cinsiyet bilgileriyle kayıt ekleme, güncelleme, silme ve listeleme.
* **Oda İşlemleri (`FrmOdaIslemleri`): Oda numarası, oda tipi (`Standart`, `Deluxe`, `Suit`), fiyat ve durum (`Boş`, `Dolu`) yönetimi.
* **Rezervasyon (`FrmRezervasyon`): Müşteri ve boş oda seçimi, tarih aralığına göre gün/tutar hesaplama, kayıt, silme ile Giriş Yap (Check-In)** ve Çıkış Yap (Check-Out) akışları.
* **Ödeme (`FrmOdeme`): Rezervasyon bazlı toplam ücret, ödenen/kalan tutar takibi, ödeme türü seçimi ve tahsilat ekranı.
* **Raporlar (`FrmRaporlar`): VTYS kapsamındaki özel sorguların (örneğin en yüksek fiyatlı odalar) listelenmesi ve yenilenmesi.
* **Altyapı Sınıfları:** `Db.cs` (veritabanı bağlantısı), `GridStil.cs` (tablo biçimlendirme) ve `IslemLog.cs` (işlem kayıtları).

Ekran Görüntüleri
 Bölüm  Dosya 

 Ana Ekran  ![Ana Ekran](Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-23%20072231.jpg) 
 Müşteri İşlemleri  ![Müşteri İşlemleri](Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-23%20072043.png) 
 Oda İşlemleri  ![Oda İşlemleri](Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-23%20072056.png) 
 Rezervasyon ![Rezervasyon](Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-23%20072108.png) 
 Ödeme  ![Ödeme](Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-23%20072133.png) 
 Raporlar  ![Raporlar](Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-23%20072152.png) 

Veritabanı Diyagramları
 ![ER Diyagramı](Diagram.png)
 ![SQL Diyagramı](diagramSql.png)

Kurulum ve Notlar
1. `Otel.sln` dosyasını Visual Studio ile açın ve `Db.cs` içindeki SQL Server bağlantı dizesini ortamınıza göre kontrol edin.
2. `OtelDB` veritabanı için SSMS betik sihirbazında nesne listeleme hatası alındığından, şimdilik repoda `sql/` scripti yerine şema diyagramları (`Diagram.png`, `diagramSql.png`) paylaşılmıştır; tam `.bak` yedeği boyut/repo temizliği nedeniyle GitHub'a eklenmemiştir.
3. Derleme çıktıları (`bin/`, `obj/`) ve kullanıcı ayar dosyaları `.gitignore` kapsamında hariç tutulmuştur.
4. Commit geçmişi teslim öncesi aynı gün içinde toplandığından değerlendirmede not olarak belirtilmiştir.
