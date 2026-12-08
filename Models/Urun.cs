using System;

namespace ETicaretSiparisYonetimi.Models
{
    public class Urun
    {
        public int UrunId { get; set; }
        public int KategoriId { get; set; }
        public string Ad { get; set; }
        public decimal Fiyat { get; set; }
        public int StokAdedi { get; set; }

        public Urun()
        {
            Ad = string.Empty;
        }

        public Urun(string ad, decimal fiyat)
        {
            Ad = DegerKontrolAd(ad);
            Fiyat = DegerKontrolFiyat(fiyat);
            StokAdedi = 0;
            KategoriId = 1;
        }

        public Urun(string ad, decimal fiyat, int stokAdedi, int kategoriId)
        {
            Ad = DegerKontrolAd(ad);
            Fiyat = DegerKontrolFiyat(fiyat);
            StokAdedi = DegerKontrolStok(stokAdedi);
            KategoriId = DegerKontrolKategoriId(kategoriId);
        }

        private static string DegerKontrolAd(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Ürün adı boş olamaz.", nameof(ad));
            return ad.Trim();
        }

        private static decimal DegerKontrolFiyat(decimal fiyat)
        {
            if (fiyat < 0)
                throw new ArgumentException("Ürün fiyatı negatif olamaz.", nameof(fiyat));
            return fiyat;
        }

        private static int DegerKontrolStok(int stokAdedi)
        {
            if (stokAdedi < 0)
                throw new ArgumentException("Stok adedi negatif olamaz.", nameof(stokAdedi));
            return stokAdedi;
        }

        private static int DegerKontrolKategoriId(int kategoriId)
        {
            if (kategoriId <= 0)
                throw new ArgumentException("Geçerli bir kategori seçilmelidir.", nameof(kategoriId));
            return kategoriId;
        }
    }
}
