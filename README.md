TEKLİF TALEP DOSYASI
CRM + Yapay Zekâ Entegrasyonlu Kurumsal İş Yönetim Platformu Geliştirme Projesi
Proje Adı:
Yapay Zekâ Destekli İlaç CRM & Kurumsal İş Yönetim Sistemi
Talep Türü:
Aşağıda detaylı şekilde belirtilen; CRM, ilaç veri tabanı, satın alma – satış operasyonları, iş akış yönetimi ve yapay zekâ entegrasyonlarını içeren profesyonel kurumsal yazılım geliştirme projesi için fiyat ve süre teklifi talebi.
________________________________________
________________________________________
1. PROJE TANIMI
Bu proje; şirket içi tüm ilaç operasyonlarının, müşteri iletişiminin, teklif – fiyatlandırma süreçlerinin, satın alma ve tedarik zinciri iş akışlarının tek platform üzerinden yönetilmesini amaçlayan kurumsal bir CRM + İş Yönetim Sistemi geliştirme projesidir.
Proje kapsamı:
•	CRM Müşteri Yönetimi
•	İlaç Veri Tabanı Yönetimi
•	İş Akış Yönetimi (workflow engine)
•	Teklif – Satış – Takip süreçleri
•	Satın Alma & Sipariş Yönetimi
•	Yapay Zekâ destekli karar motorları
•	Ürün – Etken Madde – ATC – ambalaj – üretici veri yapıları
•	Kullanıcı rol ve yetkilendirme sistemi
•	Kurum içi mesajlaşma ve görev modülleri
•	Global çok organizasyonlu çalışma altyapısı
Bu yapı; veri güvenliği, hız, ölçeklenebilirlik ve profesyonel raporlama standartlarını karşılayacak şekilde tasarlanmalıdır.
________________________________________


________________________________________
2. PROJE AMACI
Proje ile hedeflenen:
•	Tüm operasyon verilerini tek bir ERP/CRM platformunda toplamak
•	Satış süreçlerini standartlaştırmak ve hızlandırmak
•	Kullanıcıların tüm log kayıtlarını izlenebilir hale getirmek
•	Yapay zekâ ile tahminleme ve otomasyon sağlamak
•	Türkiye ve uluslararası pazarlarda rekabet avantajı oluşturmak
•	Manuel Excel süreçlerini ortadan kaldırmak
•	Teklif süresini kısaltmak
•	Maliyet kontrolü ve fiyat doğruluğu sağlamak
•	Çoklu organizasyon ve çoklu kullanıcı modeline uygun altyapı oluşturmak
________________________________________
________________________________________
3. İŞ AKIŞLARI (WORKFLOW)
Aşağıdaki süreçler yazılım içine otomatik workflow şeklinde uygulanacaktır:
Satış Süreci İş Akışı:
1️⃣ Taslak Oluşturma
2️⃣ Kodlama
3️⃣ Fiyatlandırma
4️⃣ Müşteri Takip
5️⃣ Satış Onayı
6️⃣ Kalite Onayı
7️⃣ Teklif Onayı
8️⃣ Satışın Müşteri Tarafından Onaylanması
9️⃣ Sipariş İşleme
🔟 Paketleme
1️⃣1️⃣ Lojistik & Gönderi
1️⃣2️⃣ Tamamlandı


Her aşamada zorunlu teslimatlar:
•	Yetkili rolde onay
•	Durum değişim kaydı
•	E-posta / bildirim tetikleme
•	Sorumlu kişi ataması
•	Zaman damgası
•	Log kaydı
•	Chat & yorum alanı
•	Dosya ekleme özelliği
Workflow mimarisi, görsellerde belirtilen yapıya göre uygulanacaktır.
________________________________________
________________________________________
4. VERİ TABANI MODELİ BEKLENTİSİ
Gönderilen veri modelleri sistemde uygulanacaktır.
Temel veri yapıları:
Ürün Tablosu:
•	NDC
•	Marka
•	Jenerik ad
•	ATC kodları
•	CAS numarası
•	Synonym yapısı
•	Form / Dozaj bilgisi
•	Ambalaj tipi
•	Ambalaj boyutları
•	Üretici bilgileri
•	Aktif bileşenler
•	Rota (oral – IV – IM vs)
•	Ürün açıklaması
•	Eski marka isimleri
•	Veri tarihi
•	Para birimi
•	Fiyat bilgileri
Üretici Tablosu:
•	firma adı
•	adres
•	ülke
•	web sitesi
•	iletişim
•	kalite iletişim kişisi
ATC Kodlama Yapısı:
•	ATC ONE
•	ATC TWO
•	ATC THREE
•	ATC FOUR
•	ürün eşleşmesi
Ülke Veri Yapısı:
•	ISO2 kodu
•	ISO3 kodu
•	telefon kodu
•	para birimi
•	başkent
•	kıta
Döviz & Kur Tablosu:
•	tarih
•	kur değeri
•	para kodu
________________________________________
________________________________________
5. YAPAY ZEKÂ ENTEGRASYON TALEBİ
Sistem; yapay zekâ ile otomatik karar verebilen bir yapı sunmalıdır.
A) AI Fiyatlandırma Motoru
•	kur değişimine göre fiyat önerisi
•	tedarikçi fiyat geçmişi
•	kâr marj analizi
•	rekabet analizi
B) AI Satış Tahmin Modülü
•	müşteri bazlı satış hacmi
•	aylık/ yıllık forecast
•	talep planlama
C) AI Veri Eşleştirme
•	synonym eşleştirme
•	ATC uyumluluk
•	marka – jenerik eşleşmesi
D) OCR Veri Alma Modülü
•	PDF, Excel, e-mail verilerini otomatik okunabilir formatta ürüne dönüştürme
E) Otomatik Risk Analizi
•	tedarikçi gecikme analizi
•	geçmiş sipariş davranışı
•	tedarik kalite skoru
________________________________________
________________________________________


6. TEKNİK BEKLENTİLER
Backend
•	Python (FastAPI) veya .NET Coretercih edilebilir. (Opsiyonel)

Frontend
•	React veya Angulartercih edilebilir. (Opsiyonel)

Veritabanı
•	PostgreSQL

Hosting
•	Bulut altyapısı (AWS/Azure) veya On-Premise seçilebilir. (Opsiyonel)

Güvenlik Standartları:
•	JWT
•	2FA
•	SSL
•	ISO uyumlu veri şifreleme
•	loglama
•	yedekleme sistemi
•	RBAC erişim modeli
________________________________________






________________________________________
7. MODÜL LİSTESİ
Aşağıdaki modüller zorunlu olarak talep edilmektedir:
1.	CRM Müşteri Yönetimi
2.	İlaç Veri Tabanı Yönetimi
3.	Satış Süreç Yönetimi (Workflow)
4.	Satın Alma Yönetimi
5.	Teklif Üretme Sistemi
6.	Yapay Zekâ Öneri Motoru
7.	Ürün Detay Bilgi Modülü
8.	Raporlama Modülü
9.	Çoklu Para Birimi Fiyatlandırma
10.	Üretici Yönetim Modülü
11.	Chat ve Dosya Paylaşım Sistemi
12.	Kullanıcı Rol – Yetki Modülü
13.	Faturalama – Proforma Oluşturma
14.	Sistem Yönetimi Paneli
15.	Yedekleme & Loglama Yapısı
16.	Depo/ Stok Takibi (Opsiyonel)
17.	Mobil uyumluluk
18.	Teklif PDF üretimi
19.	Excel içeri aktarma
20.	API entegrasyon altyapısı
________________________________________




________________________________________
8. TESLİMAT PLAN BEKLENTİSİ
Firmadan aşağıdaki teslimatlar talep edilmektedir:
A) Ön Analiz Dokümanı
Süreç + veri modeli değerlendirmesi
B) Teknik Proje Planı
•	Sprint yapısı
•	test planı
•	zaman çizelgesi
C) Demo Sunumu
D) Kod Sahipliği ve Lisans Durumu Açıklaması
E) Geliştirme Takvimi
________________________________________
________________________________________
9. TEKLİFTE İSTENEN DETAYLAR
Firma teklifinde aşağıdaki başlıkların bulunması zorunludur:
1️⃣ Toplam Proje Maliyeti
a) modül bazlı fiyat
b) yapay zekâ entegrasyon fiyatı
c) yıllık bakım maliyeti
2️⃣ Zaman Planı
•	sprint takvimi
•	proje aşamaları
3️⃣ Teknik Altyapı Tercihi
•	kullanılan dil ve frameworklerin açıklaması
4️⃣ Referans Projeler
•	benzer iş örnekleri
5️⃣ Destek & bakım modeli
•	SLA içeriği
•	hata çözüm süresi
________________________________________
________________________________________
SONUÇ & BEKLENTİ
Bu proje; şirketimizin tüm ilaç ticaret operasyonlarını tek sistemde toplayarak verimliliğimizi artırmayı hedeflemektedir.
Yukarıda tanımlanan iş, rol, modül ve entegrasyon kapsamlarına uygun şekilde:
fiyat teklifi, zaman planı ve geliştirme yöntemi sunmanızı talep ederiz.

