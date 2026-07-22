using Library_Management_System.Kitaplar;

namespace Library_Management_System.Manager;

internal class LibraryManager : ILibraryManager
{
    private List<KutuphaneMateryali> _materyaller;
    public string KutuphaneAdi { get; }
    public LibraryManager(string KutuphaneAdi = "Genel Kütüphane")
    {
        _materyaller = new List<KutuphaneMateryali>();
        this.KutuphaneAdi = KutuphaneAdi;
    }
    public List<KutuphaneMateryali> MateryalAra(string yazarAdi)
    {
        var bulunanKitaplar = new List<KutuphaneMateryali>();
        foreach (var kitap in _materyaller)
        {
            
            if(kitap.Ad.ToLower().Contains(yazarAdi.ToLower()))
            {
                bulunanKitaplar.Add(kitap);
            }
        }
        return bulunanKitaplar;
    }

    public void MateryalEkle(KutuphaneMateryali kitap)
    {
        _materyaller.Add(kitap);
    }

    public void MateryalSil(int id)
    {
        _materyaller.RemoveAll(k => k.Id == id);
    }

    public List<KutuphaneMateryali> TumMateryalleriGetir()
    {
        return _materyaller;
    }

    public List<Dergi> SadeceDergileriGetir()
    {
        return _materyaller.OfType<Dergi>().ToList();
    }

    public List<Kitap> SadeceKitaplariGetir()
    {
        return _materyaller.OfType<Kitap>().ToList();
    }
}
