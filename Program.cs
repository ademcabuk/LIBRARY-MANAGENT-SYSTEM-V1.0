
using Library_Management_System.Kitaplar;
using Library_Management_System.Manager;
LibraryManager my_library = new LibraryManager("Merkez Halk Kütüphanesi");

Console.WriteLine("=== Kitap Bölümü ===");
var kitap1 = new Kitap(0001, "Sefiller", "Victor Hugo", 1862);
var kitap2 = new Kitap(0002, "Suç ve Ceza", "Fyodor Dostoevsky", 1866);
var kitap3 = new Kitap(0003, "1984", "George Orwell", 1949);
var kitap4 = new Kitap(0004, "Hayvan Çiftliği", "George Orwell", 1945);

my_library.MateryalEkle(kitap1);
my_library.MateryalEkle(kitap2);
my_library.MateryalEkle(kitap3);
my_library.MateryalEkle(kitap4);

Console.WriteLine($"=== {my_library.KutuphaneAdi}'ne Eklenen Kitaplar ===");
my_library.SadeceKitaplariGetir().ForEach(Console.WriteLine);

Console.WriteLine($"Toplam kitap sayısı : {my_library.SadeceKitaplariGetir().Count}");


Console.WriteLine("=== Dergi Bölümü ===");

var dergi1 = new Dergi(1001, "National Geographic", 1, "Ocak");
var dergi2 = new Dergi(1002, "Time", 2, "Şubat");
var dergi3 = new Dergi(1003, "Forbes", 3, "Mart");

my_library.MateryalEkle(dergi1);
my_library.MateryalEkle(dergi2);
my_library.MateryalEkle(dergi3);

Console.WriteLine($"=== {my_library.KutuphaneAdi}'ne Eklenen Dergiler ===");
my_library.SadeceDergileriGetir().ForEach(Console.WriteLine);

Console.WriteLine($"Toplam dergi sayısı : {my_library.SadeceDergileriGetir().Count}");

Console.WriteLine($"\n\nToplam materyal sayısı : {my_library.TumMateryalleriGetir().Count}");
Console.WriteLine($"{my_library.KutuphaneAdi} Envanteri :"
    +$"\n{string.Join("\n", my_library.TumMateryalleriGetir())}");
Console.ReadKey();