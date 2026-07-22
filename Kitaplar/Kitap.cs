namespace Library_Management_System.Kitaplar;

internal class Kitap : KutuphaneMateryali
{
    public string Yazar { get;}

    public Kitap() 
    {
        Id = -1;
        Ad = string.Empty;
        Yazar = string.Empty;
        YayinYili = -1;
    }
    public Kitap(int id, string ad, string yazar, int yayinYili)
    {
        Id = id;
        Ad = ad;
        Yazar = yazar;
        YayinYili = yayinYili;
    }

    public override string ToString() 
        => $"Kitap Id: {Id}, Ad: {Ad}, Yazar: {Yazar}, Yayin Yili: {YayinYili}";
}
