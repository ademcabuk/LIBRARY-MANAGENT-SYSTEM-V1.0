namespace Library_Management_System.Kitaplar;

internal class Dergi : KutuphaneMateryali
{
    public int CiltNo { get;}
    public string YayimAydan { get;}

    public Dergi(int id, string ad, int ciltNo, string yayimAydan)
    {
        Id = id;
        Ad = ad;
        CiltNo = ciltNo;
        YayimAydan = yayimAydan;
    }

    public override string ToString()
        => $"Dergi Id: {Id}, Ad: {Ad}, Cilt No: {CiltNo}, Yayim Ay: {YayimAydan}";
    
}
