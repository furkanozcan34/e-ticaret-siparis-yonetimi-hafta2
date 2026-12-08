using System;
using System.Globalization;
using System.Windows.Forms;
using ETicaretSiparisYonetimi.Data;
using ETicaretSiparisYonetimi.Models;

namespace ETicaretSiparisYonetimi.Forms
{
    public partial class UrunListeleForm : Form
    {
        private readonly VeriTabani _veriTabani = new VeriTabani();
        private int _seciliUrunId = 0;

        public UrunListeleForm()
        {
            InitializeComponent();
            ListeyiYukle();
        }

        private void ListeyiYukle()
        {
            dgvUrunler.DataSource = _veriTabani.UrunleriGetir();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                decimal fiyat = decimal.Parse(txtFiyat.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture);
                int stok = int.Parse(txtStok.Text.Trim());
                int kategoriId = int.Parse(txtKategoriId.Text.Trim());

                var urun = new Urun(txtAd.Text, fiyat, stok, kategoriId);
                _veriTabani.UrunEkle(urun);
                ListeyiYukle();
                FormuTemizle();
                MessageBox.Show("Ürün eklendi.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliUrunId <= 0)
            {
                MessageBox.Show("Lütfen güncellenecek bir ürün seçin.");
                return;
            }

            try
            {
                decimal fiyat = decimal.Parse(txtFiyat.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture);
                int stok = int.Parse(txtStok.Text.Trim());
                int kategoriId = int.Parse(txtKategoriId.Text.Trim());

                var urun = new Urun(txtAd.Text, fiyat, stok, kategoriId)
                {
                    UrunId = _seciliUrunId
                };

                _veriTabani.UrunGuncelle(urun);
                ListeyiYukle();
                FormuTemizle();
                MessageBox.Show("Ürün güncellendi.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliUrunId <= 0)
            {
                MessageBox.Show("Lütfen silinecek bir ürün seçin.");
                return;
            }

            try
            {
                _veriTabani.UrunSil(_seciliUrunId);
                ListeyiYukle();
                FormuTemizle();
                MessageBox.Show("Ürün silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvUrunler.Rows[e.RowIndex];
            _seciliUrunId = Convert.ToInt32(row.Cells["UrunId"].Value);
            txtAd.Text = row.Cells["UrunAd"].Value?.ToString();
            txtFiyat.Text = row.Cells["Fiyat"].Value?.ToString();
            txtStok.Text = row.Cells["StokAdedi"].Value?.ToString();
            txtKategoriId.Text = row.Cells["KategoriId"].Value?.ToString();
        }

        private void FormuTemizle()
        {
            _seciliUrunId = 0;
            txtAd.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            txtKategoriId.Clear();
        }
    }
}
