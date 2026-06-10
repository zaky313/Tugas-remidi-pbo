using System;

// ==========================================
// 4. ABSTRACTION & 1. ENCAPSULATION
// ==========================================
abstract class SewaKendaraan
{
    // Encapsulation
    private string namaPenyewa;
    private string idSewa;
    private string tipeMobil;

    public string NamaPenyewa
    {
        get { return namaPenyewa; }
        set { namaPenyewa = value; }
    }

    public string IdSewa
    {
        get { return idSewa; }
        set { idSewa = value; }
    }

    public string TipeMobil
    {
        get { return tipeMobil; }
        set { tipeMobil = value; }
    }

    // Konstruktor
    public SewaKendaraan(string namaPe, string id, string mobil)
    {
        NamaPenyewa = namaPe;
        IdSewa = id;
        TipeMobil = mobil;
    }

    // Method umum
    public void TampilInfo()
    {
        Console.WriteLine($"Penyewa: {NamaPenyewa} | ID: {IdSewa} | Mobil: {TipeMobil}");
    }

    // Polymorphism
    public abstract int HitungTotalSewa(int lamaHari);
}

// ==========================================
// INHERITANCE - REGULAR
// ==========================================
class SewaRegular : SewaKendaraan
{
    public int HargaPerHari { get; set; }

    public SewaRegular(int harga, string namaPe, string id, string mobil)
        : base(namaPe, id, mobil)
    {
        HargaPerHari = harga;
    }

    public override int HitungTotalSewa(int lamaHari)
    {
        return lamaHari * HargaPerHari;
    }
}

// ==========================================
// INHERITANCE - PREMIUM
// ==========================================
class SewaPremium : SewaKendaraan
{
    public int HargaPerHari { get; set; }
    public int BiayaSopir { get; set; }

    public SewaPremium(int harga, int biaya, string namaPe, string id, string mobil)
        : base(namaPe, id, mobil)
    {
        HargaPerHari = harga;
        BiayaSopir = biaya;
    }

    public override int HitungTotalSewa(int lamaHari)
    {
        return (lamaHari * HargaPerHari) + BiayaSopir;
    }
}

// ==========================================
// COMPOSITION
// ==========================================
class RiwayatSewa
{
    public string JenisPaket { get; set; }
    public int LamaHari { get; set; }
    public string TanggalSewa { get; set; }

    private SewaKendaraan kendaraanSewa;

    public RiwayatSewa(string jenisPaket, int lamaHari, string tanggalSewa)
    {
        JenisPaket = jenisPaket;
        LamaHari = lamaHari;
        TanggalSewa = tanggalSewa;
    }

    public void TambahSewa(SewaKendaraan sewa)
    {
        kendaraanSewa = sewa;
    }

    public void CetakRiwayat()
    {
        if (kendaraanSewa != null)
        {
            kendaraanSewa.TampilInfo();

            int total = kendaraanSewa.HitungTotalSewa(LamaHari);

            Console.WriteLine($"Total Sewa : Rp {total}");
            Console.WriteLine($"Paket      : {JenisPaket}");
            Console.WriteLine($"Lama Hari  : {LamaHari}");
            Console.WriteLine($"Tanggal    : {TanggalSewa}");
        }
    }
}

// ==========================================
// MAIN PROGRAM
// ==========================================
class Program
{
    static void Main(string[] args)
    {
        SewaPremium sewaDika = new SewaPremium( 250000, 150000, "Dika", "R001", "Avanza");

        RiwayatSewa riwayat = new RiwayatSewa( "Premium", 2, "14-10-2025");

        riwayat.TambahSewa(sewaDika); 
        riwayat.CetakRiwayat();

        Console.ReadLine();
    }
}
