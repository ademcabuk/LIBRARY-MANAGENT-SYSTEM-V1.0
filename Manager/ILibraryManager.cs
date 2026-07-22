using Library_Management_System.Kitaplar;

namespace Library_Management_System.Manager;

internal interface ILibraryManager
{
    void MateryalEkle(KutuphaneMateryali kitap);
    void MateryalSil(int id);
    List<KutuphaneMateryali> MateryalAra(string yazarAdi);
    List<KutuphaneMateryali> TumMateryalleriGetir();
}
