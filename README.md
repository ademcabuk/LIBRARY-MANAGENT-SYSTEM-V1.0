# 📚 Library Management System (v1.0)

## 🚀 Proje Hakkında
Bu proje, Nesne Yönelimli Programlama (OOP) prensipleri merkeze alınarak C# ile geliştirilmiş, esnek ve ölçeklenebilir bir Kütüphane Yönetim Sistemidir. Geleneksel sistemlerin aksine sadece kitapları değil, dergi gibi farklı yayın türlerini de tek bir çatı altında yönetebilecek **polimorfik (çok biçimli)** bir mimariye sahiptir.

## ✨ Öne Çıkan Özellikler (v1.0)
*   **Kapsülleme (Encapsulation):** Veri bütünlüğünü sağlamak ve dış müdahaleleri engellemek adına modellerde `public get; protected set;` mimarisi kullanılmıştır.
*   **Çok Biçimlilik (Polymorphism):** `KutuphaneMateryali` base (üst) sınıfı sayesinde `Kitap` ve `Dergi` nesneleri türetilmiş ve tek bir arayüz/koleksiyon üzerinden yönetilebilir hale getirilmiştir.
*   **Akıllı Filtreleme (LINQ):** Sistem performansını artırmak ve karmaşıklığı önlemek için veriler farklı listelere bölünmek yerine, tek bir koleksiyon üzerinden `OfType<T>` metodu ile dinamik olarak filtrelenmektedir.
*   **Genişletilebilir Şablon Mimarisi:** `LibraryManager` yapıcısı (constructor) sayesinde, aynı uygulama içinde birbirine verisi karışmayan birden fazla bağımsız kütüphane örneği (instance) oluşturulabilmektedir.

## 📂 Proje Yapısı (Klasör Mimarisi)
*   **`/Kitaplar`**: Sistemin veri modellerini (Base Class ve Derived Classes) barındırır. (`KutuphaneMateryali.cs`, `Kitap.cs`, `Dergi.cs`)
*   **`/Manager`**: İş mantığını, kuralları ve sözleşmeleri barındırır. (`ILibraryManager.cs`, `LibraryManager.cs`)
*   **`Program.cs`**: Uygulamanın çalıştırıldığı ve test edildiği ana giriş noktasıdır.

## 🛠️ Kullanılan Teknolojiler ve Kavramlar
*   C# & .NET
*   Object-Oriented Programming (OOP)
*   SOLID Prensipleri
*   LINQ (Language Integrated Query)
