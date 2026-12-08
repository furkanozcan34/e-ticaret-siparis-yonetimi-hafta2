using System;
using System.Data;
using System.Data.SqlClient;
using ETicaretSiparisYonetimi.Models;

namespace ETicaretSiparisYonetimi.Data
{
    public class VeriTabani
    {
        private readonly string _baglantiCumlesi;

        public VeriTabani()
            : this(@"Server=localhost\SQLEXPRESS;Database=ETicaretSiparisDB;Trusted_Connection=True;")
        {
        }

        public VeriTabani(string baglantiCumlesi)
        {
            if (string.IsNullOrWhiteSpace(baglantiCumlesi))
                throw new ArgumentException("Bağlantı cümlesi boş olamaz.", nameof(baglantiCumlesi));

            _baglantiCumlesi = baglantiCumlesi;
        }

        public DataTable UrunleriGetir()
        {
            const string sql = @"
                SELECT u.UrunId, u.Ad AS UrunAd, k.KategoriAd, u.KategoriId, u.Fiyat, u.StokAdedi
                FROM Urunler u
                INNER JOIN Kategoriler k ON u.KategoriId = k.KategoriId
                ORDER BY u.UrunId DESC";

            using (var conn = new SqlConnection(_baglantiCumlesi))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int UrunEkle(Urun urun)
        {
            if (urun == null)
                throw new ArgumentNullException(nameof(urun));

            const string sql = @"
                INSERT INTO Urunler (KategoriId, Ad, Fiyat, StokAdedi)
                VALUES (@KategoriId, @Ad, @Fiyat, @StokAdedi)";

            using (var conn = new SqlConnection(_baglantiCumlesi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@KategoriId", SqlDbType.Int).Value = urun.KategoriId;
                cmd.Parameters.Add("@Ad", SqlDbType.NVarChar, 150).Value = urun.Ad;
                cmd.Parameters.Add("@Fiyat", SqlDbType.Decimal).Value = urun.Fiyat;
                cmd.Parameters.Add("@StokAdedi", SqlDbType.Int).Value = urun.StokAdedi;

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UrunGuncelle(Urun urun)
        {
            if (urun == null)
                throw new ArgumentNullException(nameof(urun));

            const string sql = @"
                UPDATE Urunler
                SET KategoriId = @KategoriId, Ad = @Ad, Fiyat = @Fiyat, StokAdedi = @StokAdedi
                WHERE UrunId = @UrunId";

            using (var conn = new SqlConnection(_baglantiCumlesi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@UrunId", SqlDbType.Int).Value = urun.UrunId;
                cmd.Parameters.Add("@KategoriId", SqlDbType.Int).Value = urun.KategoriId;
                cmd.Parameters.Add("@Ad", SqlDbType.NVarChar, 150).Value = urun.Ad;
                cmd.Parameters.Add("@Fiyat", SqlDbType.Decimal).Value = urun.Fiyat;
                cmd.Parameters.Add("@StokAdedi", SqlDbType.Int).Value = urun.StokAdedi;

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int UrunSil(int urunId)
        {
            if (urunId <= 0)
                throw new ArgumentException("Geçersiz ürün ID.", nameof(urunId));

            const string sql = "DELETE FROM Urunler WHERE UrunId = @UrunId";

            using (var conn = new SqlConnection(_baglantiCumlesi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@UrunId", SqlDbType.Int).Value = urunId;

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public DataTable MusterileriGetir()
        {
            const string sql = @"
                SELECT MusteriId, MusteriTipi, AdSoyad, Telefon, Eposta, Adres, TcKimlikNo, VergiNo, FirmaUnvani
                FROM Musteriler
                ORDER BY MusteriId DESC";

            using (var conn = new SqlConnection(_baglantiCumlesi))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int MusteriEkle(string musteriTipi, string adSoyad, string telefon, string eposta, string adres, string tcNo, string vergiNo, string firmaUnvani)
        {
            const string sql = @"
                INSERT INTO Musteriler (MusteriTipi, AdSoyad, Telefon, Eposta, Adres, TcKimlikNo, VergiNo, FirmaUnvani)
                VALUES (@MusteriTipi, @AdSoyad, @Telefon, @Eposta, @Adres, @TcKimlikNo, @VergiNo, @FirmaUnvani)";

            using (var conn = new SqlConnection(_baglantiCumlesi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MusteriTipi", SqlDbType.NVarChar, 20).Value = musteriTipi;
                cmd.Parameters.Add("@AdSoyad", SqlDbType.NVarChar, 150).Value = adSoyad;
                cmd.Parameters.Add("@Telefon", SqlDbType.NVarChar, 20).Value = telefon;
                cmd.Parameters.Add("@Eposta", SqlDbType.NVarChar, 150).Value = eposta;
                cmd.Parameters.Add("@Adres", SqlDbType.NVarChar, 300).Value = adres;
                cmd.Parameters.Add("@TcKimlikNo", SqlDbType.Char, 11).Value = (object)tcNo ?? DBNull.Value;
                cmd.Parameters.Add("@VergiNo", SqlDbType.VarChar, 20).Value = (object)vergiNo ?? DBNull.Value;
                cmd.Parameters.Add("@FirmaUnvani", SqlDbType.NVarChar, 150).Value = (object)firmaUnvani ?? DBNull.Value;

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
