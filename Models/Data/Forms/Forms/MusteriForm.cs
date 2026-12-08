using System;
using System.Windows.Forms;
using ETicaretSiparisYonetimi.Data;

namespace ETicaretSiparisYonetimi.Forms
{
    public partial class MusteriForm : Form
    {
        private readonly VeriTabani _veriTabani = new VeriTabani();

        public MusteriForm()
        {
            InitializeComponent();
            MusterileriYukle();
        }

        private void MusterileriYukle()
        {
            dgvMusteriler.DataSource = _veriTabani.MusterileriGetir();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string tip = cmbMusteriTipi.SelectedItem?.ToString() ?? "Bireysel";
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
                    throw new ArgumentException("Ad soyad boş olamaz.");

                string tcNo = tip == "Bireysel" ? txtKimlikVergi.Text.Trim() : null;
                string vergiNo = tip != "Bireysel" ? txtKimlikVergi.Text.Trim() : null;
                string firmaUnvani = tip != "Bireysel" ? txtFirmaUnvani.Text.Trim() : null;

                _veriTabani.MusteriEkle(
                    tip,
                    txtAdSoyad.Text.Trim(),
                    txtTelefon.Text.Trim(),
                    txtEposta.Text.Trim(),
                    txtAdres.Text.Trim(),
                    tcNo,
                    vergiNo,
                    firmaUnvani);

                MusterileriYukle();
                MessageBox.Show("Müşteri kaydedildi.");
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
    }
}
