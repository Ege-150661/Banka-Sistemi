
# Banka Otomasyon Sistemi (Banka-Sistemi)

Nesne Tabanlı Programlama (NTP) dersi kapsamında **C# Windows Forms** ve **Microsoft Access** veritabanı kullanılarak geliştirilmiş, yönetici (admin) ve kullanıcı işlemlerini barındıran masaüstü banka otomasyon uygulamasıdır.

## Özellikler
- **Yönetici (Admin) Paneli:** Müşteri hesaplarını görüntüleme, yeni hesap oluşturma, bilgi güncelleme ve kayıt silme (CRUD) işlemleri.
- **Müşteri İşlemleri:** Hesap bakiyesi sorgulama, para yatırma, para çekme ve hesaplar arası transfer işlemleri.
- **Veritabanı Entegrasyonu:** Microsoft Access (`.accdb`) veritabanı ile kalıcı veri saklama ve sorgulama.
- **Giriş ve Güvenlik:** Kullanıcı adı/şifre doğrulamalı giriş ekranı ve hatalı giriş kontrolleri.

## Kullanılan Teknolojiler
- **Programlama Dili:** C# (.NET Framework)
- **Arayüz:** Windows Forms (WinForms)
- **Veritabanı:** Microsoft Access (`OleDb`)
- **Geliştirme Ortamı:** Visual Studio

## Kurulum ve Çalıştırma
1. Bu depoyu bilgisayarınıza indirin (`Code > Download ZIP` veya `git clone`).
2. Proje klasöründeki `.sln` dosyasını **Visual Studio** ile açın.
3. Veritabanı dosyasının (`.accdb`) proje dizininde olduğundan emin olun.
4. `F5` tuşuna basarak uygulamayı derleyip çalıştırın.

## Demo / Test Giriş Bilgileri
Uygulamayı test etmek için aşağıdaki örnek/test hesabı kullanabilirsiniz *(not: yalnızca yerel test veritabanı içindir)*:

- **Admin Kullanıcı Adı:** `a`
- **Admin Şifresi:** `1`
