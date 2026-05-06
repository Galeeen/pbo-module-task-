using System;
using System.Collections.Generic;

// ================= PARENT CLASS =================
public class Karyawan
{
    public string Nama { get; set; }
    public double Gaji { get; set; }

    public Karyawan(string nama, double gaji)
    {
        Nama = nama;
        Gaji = gaji;
    }

    public virtual void Kerja()
    {
        Console.WriteLine($"{Nama} sedang bekerja.");
    }

    public virtual void InfoKaryawan()
    {
        Console.WriteLine($"Nama: {Nama}, Gaji: {Gaji}");
    }
}

// ================= TURUNAN TETAP =================
public class Tetap : Karyawan
{
    public double Tunjangan { get; set; }

    public Tetap(string nama, double gaji, double tunjangan)
        : base(nama, gaji)
    {
        Tunjangan = tunjangan;
    }

    public double HitungGajiTotal()
    {
        return Gaji + Tunjangan;
    }
}

// Manager
public class Manager : Tetap
{
    public Manager(string nama, double gaji, double tunjangan)
        : base(nama, gaji, tunjangan) { }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Manager.");
    }

    public void Memimpin()
    {
        Console.WriteLine($"{Nama} sedang memimpin tim.");
    }
}

// Staff
public class Staff : Tetap
{
    public Staff(string nama, double gaji, double tunjangan)
        : base(nama, gaji, tunjangan) { }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Staff.");
    }

    public void KerjakanTugas()
    {
        Console.WriteLine($"{Nama} mengerjakan tugas.");
    }
}

// ================= TURUNAN KONTRAK =================
public class Kontrak : Karyawan
{
    public int Durasi { get; set; }

    public Kontrak(string nama, double gaji, int durasi)
        : base(nama, gaji)
    {
        Durasi = durasi;
    }

    public void CekKontrak()
    {
        Console.WriteLine($"Durasi kontrak: {Durasi} bulan");
    }
}

// Magang
public class Magang : Kontrak
{
    public Magang(string nama, double gaji, int durasi)
        : base(nama, gaji, durasi) { }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Magang.");
    }

    public void Belajar()
    {
        Console.WriteLine($"{Nama} sedang belajar.");
    }
}

// Freelancer
public class Freelancer : Kontrak
{
    public Freelancer(string nama, double gaji, int durasi)
        : base(nama, gaji, durasi) { }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Freelancer.");
    }

    public void AmbilProyek()
    {
        Console.WriteLine($"{Nama} mengambil proyek.");
    }
}

// ================= PERUSAHAAN =================
public class Perusahaan
{
    private List<Karyawan> daftar = new List<Karyawan>();

    public void TambahKaryawan(Karyawan k)
    {
        daftar.Add(k);
    }

    public void DaftarKaryawan()
    {
        foreach (var k in daftar)
        {
            k.InfoKaryawan();
            k.Kerja();
            Console.WriteLine();
        }
    }
}

// ================= MAIN =================
class Program
{
    static void Main()
    {
        Perusahaan p = new Perusahaan();

        Manager m = new Manager("Budi", 10000000, 2000000);
        Staff s = new Staff("Andi", 5000000, 1000000);
        Magang mg = new Magang("Siti", 1000000, 6);
        Freelancer f = new Freelancer("Rina", 3000000, 3);

        p.TambahKaryawan(m);
        p.TambahKaryawan(s);
        p.TambahKaryawan(mg);
        p.TambahKaryawan(f);

        p.DaftarKaryawan();

        // Polymorphism
        Karyawan k = new Staff("Joko", 4000000, 500000);
        k.Kerja();

        // Method khusus
        m.Memimpin();
        s.KerjakanTugas();
        mg.Belajar();
        f.AmbilProyek();

        Console.ReadLine();
    }
}
