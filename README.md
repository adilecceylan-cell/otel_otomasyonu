# 🏨 Otel Otomasyonu

C# Windows Forms • SQL Server • ADO.NET • Visual Studio

## 📌 Proje Hakkında

Otel Otomasyonu, otellerde müşteri, oda, personel ve rezervasyon işlemlerinin kolayca yönetilebilmesi amacıyla geliştirilmiş bir masaüstü otomasyon sistemidir.

Bu proje sayesinde müşteriler kayıt altına alınabilir, odalar yönetilebilir, personel bilgileri takip edilebilir ve rezervasyon işlemleri gerçekleştirilebilir.

Proje, C# Windows Forms kullanılarak geliştirilmiş olup veriler SQL Server veritabanında saklanmaktadır.

---

## 🎯 Projenin Amacı

Bu projenin amacı;

* SQL Server üzerinde ilişkisel veritabanı tasarlamak,
* C# ile masaüstü uygulama geliştirmek,
* Veritabanı işlemlerini kullanıcı dostu arayüzlerle yönetmek,
* CRUD (Create, Read, Update, Delete) işlemlerini uygulamak,
* Otel yönetim süreçlerini dijital ortama taşımaktır.

---

## 🧩 Kullanılan Teknolojiler

| Teknoloji     | Açıklama                   |
| ------------- | -------------------------- |
| C#            | Programlama Dili           |
| Windows Forms | Masaüstü Arayüz Geliştirme |
| SQL Server    | Veritabanı Yönetim Sistemi |
| ADO.NET       | Veritabanı Bağlantıları    |
| Visual Studio | Geliştirme Ortamı          |
| Git & GitHub  | Sürüm Kontrol Sistemi      |

---

## 🗃️ Veritabanı Tasarımı

Projede 4 temel tablo bulunmaktadır.

### 👤 Musteriler

Otelde konaklayan müşterilerin bilgilerinin tutulduğu tablodur.

| Alan Adı  | Veri Tipi |
| --------- | --------- |
| MusteriID | int       |
| Ad        | nvarchar  |
| Soyad     | nvarchar  |
| TC        | nvarchar  |
| Telefon   | nvarchar  |

---

### 🛏️ Odalar

Otelde bulunan odalara ait bilgilerin tutulduğu tablodur.

| Alan Adı | Veri Tipi |
| -------- | --------- |
| OdaID    | int       |
| OdaNo    | int       |
| Kat      | int       |
| Fiyat    | decimal   |
| Durum    | nvarchar  |

---

### 👨‍💼 Personeller

Otelde çalışan personellerin bilgilerinin tutulduğu tablodur.

| Alan Adı   | Veri Tipi |
| ---------- | --------- |
| PersonelID | int       |
| Ad         | nvarchar  |
| Soyad      | nvarchar  |
| Gorev      | nvarchar  |
| Maas       | decimal   |

---

### 📅 Rezervasyonlar

Müşteri rezervasyon bilgilerinin tutulduğu tablodur.

| Alan Adı    | Veri Tipi |
| ----------- | --------- |
| RezID       | int       |
| MusteriID   | int       |
| OdaID       | int       |
| PersonelID  | int       |
| GirisTarihi | datetime  |

---

## 🔗 Tablo İlişkileri

Projede kullanılan ilişkisel yapı aşağıdaki gibidir:

```text
Musteriler
     │
     └───── Rezervasyonlar ─────┐
                                │
                             Odalar
                                │
                                │
                          Personeller
```

### İlişki Açıklamaları

* Bir müşteri birden fazla rezervasyon oluşturabilir.
* Bir oda farklı zamanlarda birden fazla rezervasyona sahip olabilir.
* Bir personel birçok rezervasyon işlemini gerçekleştirebilir.
* Her rezervasyon bir müşteri, bir oda ve bir personel ile ilişkilidir.

---

## 🪟 Formlar ve Görevleri

### 🏠 Ana Form

Program açıldığında kullanıcıyı karşılayan ve diğer formlara yönlendiren ana menüdür.

### 👤 Müşteri Formu

* Müşteri Ekle
* Müşteri Güncelle
* Müşteri Sil
* Müşteri Listele

### 🛏️ Oda Formu

* Oda Ekle
* Oda Güncelle
* Oda Sil
* Oda Listele

### 👨‍💼 Personel Formu

* Personel Ekle
* Personel Güncelle
* Personel Sil
* Personel Listele

### 📅 Rezervasyon Formu

* Rezervasyon Oluştur
* Rezervasyon Güncelle
* Rezervasyon Sil
* Rezervasyon Listele

---

## 🛠️ Kullanılan Kontroller

Projede yaygın olarak aşağıdaki kontroller kullanılmıştır:

| Kontrol      | Amaç                   |
| ------------ | ---------------------- |
| DataGridView | Kayıtları listelemek   |
| TextBox      | Veri girişi almak      |
| ComboBox     | İlişkili kayıt seçmek  |
| Button       | CRUD işlemleri         |
| Label        | Bilgilendirme alanları |

---

## 🧾 CRUD İşlemleri

Tüm tablolar için aşağıdaki işlemler uygulanmıştır:

➕ Kayıt Ekle

📋 Kayıt Listele

✏️ Kayıt Güncelle

🗑️ Kayıt Sil

---

## ⚙️ Kurulum

### 1️⃣ Projeyi Klonlayın

```bash
git clone https://github.com/kullaniciadi/otel_otomasyonu.git
```

### 2️⃣ SQL Server Veritabanını Oluşturun

```sql
CREATE DATABASE OtelOtomasyon;
```

### 3️⃣ Connection String Ayarını Yapın

App.config dosyasında bulunan bağlantı bilgisini kendi SQL Server kurulumunuza göre düzenleyin.

```xml
<connectionStrings>
  <add name="OtelDb"
       connectionString="Data Source=.;Initial Catalog=OtelOtomasyon;Integrated Security=True"
       providerName="System.Data.SqlClient"/>
</connectionStrings>
```

### 4️⃣ Projeyi Çalıştırın

Visual Studio üzerinden:

```bash
F5
```

---

## 📁 Proje Klasör Yapısı

```text
OtelOtomasyon/
│
├── Forms/
│   ├── FrmAnaMenu.cs
│   ├── FrmMusteriler.cs
│   ├── FrmOdalar.cs
│   ├── FrmPersoneller.cs
│   └── FrmRezervasyonlar.cs
│
├── App.config
├── Program.cs
└── OtelOtomasyon.sln
```

---

## 🚀 Özellikler

✅ Müşteri Yönetimi

✅ Oda Yönetimi

✅ Personel Yönetimi

✅ Rezervasyon Yönetimi

✅ SQL Server Veritabanı Kullanımı

✅ DataGridView ile Listeleme

✅ Windows Forms Arayüzü

✅ CRUD İşlemleri

✅ İlişkisel Veritabanı Yapısı

---

##

---

## 👨‍💻 Geliştirici

**Adile Ceylan**

---

## 📄 Lisans

Bu proje eğitim amacıyla geliştirilmiştir.
