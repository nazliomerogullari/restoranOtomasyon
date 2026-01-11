using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestoranSistemi
{
    public partial class FormSiparis : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=NAZL\\SQLEXPRESS;Initial Catalog=RestoranDB;Integrated Security=True");
        public string masaIsmi;
        void UrunleriGetir()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT * FROM Urunler", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                // Tasarımdaki ComboBox isminin 'cmbUrunler' olduğundan emin ol
                cmbUrunler.Items.Add(dr["UrunAd"].ToString());
            }
            baglanti.Close();
        }
        void SiparisleriGoster()
        {
            if (baglanti.State == ConnectionState.Closed) baglanti.Open();

            // 1. Masanın numarasını alıyoruz (Örn: "Masa 1" -> "1")
            string sadeceRakam = masaIsmi.Replace("Masa ", "");

            // 2. SADECE BU MASANIN VE ÖDENMEMİŞ (Durum=0) SİPARİŞLERİNİ GETİR
            string sorgu = @"SELECT UrunAd, Adet, BirimFiyat, (Adet * BirimFiyat) as Toplam 
                     FROM SiparisDetaylari 
                     INNER JOIN Urunler ON SiparisDetaylari.UrunID = Urunler.UrunID 
                     INNER JOIN Siparisler ON SiparisDetaylari.SiparisID = Siparisler.SiparisID
                     WHERE Siparisler.MasaID = @mID AND Siparisler.Durum = 0";

            SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
            da.SelectCommand.Parameters.AddWithValue("@mID", sadeceRakam);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSiparisler.DataSource = dt;

            baglanti.Close();

            // 3. Sadece bu filtrelenmiş listeyi topla
            ToplamTutarHesapla();
        }

        void ToplamTutarHesapla()
        {
            decimal toplam = 0;
            foreach (DataGridViewRow row in dgvSiparisler.Rows)
            {
                // Satırın boş olup olmadığını ve "Toplam" hücresinin dolu olduğunu kontrol ediyoruz
                if (!row.IsNewRow && row.Cells["Toplam"].Value != null && row.Cells["Toplam"].Value != DBNull.Value)
                {
                    toplam += Convert.ToDecimal(row.Cells["Toplam"].Value);
                }
            }
            lblToplamTutar.Text = "Toplam: " + toplam.ToString("N2") + " TL";
        }
        public FormSiparis()
        {
            InitializeComponent();
        }

        private void FormSiparis_Load(object sender, EventArgs e)
        {
            // Buradaki lblMasaNo senin eklediğin Label'ın ismi olmalı
            lblMasaNo.Text = masaIsmi + " Sipariş Ekranı";
            UrunleriGetir(); // Bu satırı ekliyoruz ki ürünler listelensin
            SiparisleriGoster();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            
            try
            {
                baglanti.Open();

                // 1. Ürün bilgilerini al
                SqlCommand komutUrun = new SqlCommand("SELECT UrunID, Fiyat FROM Urunler WHERE UrunAd=@p1", baglanti);
                komutUrun.Parameters.AddWithValue("@p1", cmbUrunler.Text);
                SqlDataReader dr = komutUrun.ExecuteReader();
                int urunID = 0;
                decimal birimFiyat = 0;
                if (dr.Read())
                {
                    urunID = Convert.ToInt32(dr["UrunID"]);
                    birimFiyat = Convert.ToDecimal(dr["Fiyat"]);
                }
                dr.Close();

                // Masa numarasını al
                string sadeceRakam = masaIsmi.Replace("Masa ", "");

                // Sipariş eklerken MasaID'yi ve Durum=0 (Ödenmedi) bilgisini ekliyoruz
                SqlCommand komutSiparisOlustur = new SqlCommand("INSERT INTO Siparisler (Tarih, MasaID, Durum) OUTPUT INSERTED.SiparisID VALUES (GETDATE(), @mID, 0)", baglanti);
                komutSiparisOlustur.Parameters.AddWithValue("@mID", sadeceRakam);
                int yeniSiparisID = (int)komutSiparisOlustur.ExecuteScalar();

                // 3. ŞİMDİ DETAYI EKLE (Artık bir üst kaydımız var)
                SqlCommand komutDetay = new SqlCommand("INSERT INTO SiparisDetaylari (SiparisID, UrunID, Adet, BirimFiyat) VALUES (@s1, @s2, @s3, @s4)", baglanti);
                komutDetay.Parameters.AddWithValue("@s1", yeniSiparisID);
                komutDetay.Parameters.AddWithValue("@s2", urunID);
                komutDetay.Parameters.AddWithValue("@s3", nmrAdet.Value);
                komutDetay.Parameters.AddWithValue("@s4", birimFiyat);

                komutDetay.ExecuteNonQuery();
                // "Masa 1" içindeki "1" rakamını çeker

                SqlCommand komutDurumGuncelle = new SqlCommand("UPDATE Masalar SET Durum='Dolu' WHERE MasaNo=@m1", baglanti);
                komutDurumGuncelle.Parameters.AddWithValue("@m1", sadeceRakam);
                komutDurumGuncelle.ExecuteNonQuery();

                baglanti.Close();
                SiparisleriGoster();
                // Açık olan Masalar formunu bul ve rengini değiştir
                FormMasalar frmMasalar = (FormMasalar)Application.OpenForms["FormMasalar"];
                if (frmMasalar != null)
                {
                    // Hangi masadan geldiysek o butonu bulup kırmızı yapıyoruz
                    Control[] controls = frmMasalar.Controls.Find("btn" + masaIsmi.Replace(" ", ""), true);
                    if (controls.Length > 0)
                    {
                        controls[0].BackColor = Color.Red;
                    }
                }

                MessageBox.Show("Sipariş sisteme başarıyla işlendi!");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Sistemsel Hata: " + hata.Message);
                if (baglanti.State == System.Data.ConnectionState.Open) baglanti.Close();
            }
        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            
            DialogResult onay = MessageBox.Show("Ödeme alındı mı? Masa boşaltılacak.", "Ödeme Onayı", MessageBoxButtons.YesNo);

            if (onay == DialogResult.Yes)
            {
                baglanti.Open();

                // 1. SQL'deki Masalar tablosunu tekrar "Boş" yapıyoruz (Senin tablandaki gibi: Boş)
                string sadeceRakam = masaIsmi.Replace("Masa ", "");
                SqlCommand komutBosalt = new SqlCommand("UPDATE Masalar SET Durum='Boş' WHERE MasaNo=@m1", baglanti);
                komutBosalt.Parameters.AddWithValue("@m1", sadeceRakam);
                komutBosalt.ExecuteNonQuery();
                // Ödenmiş olan siparişi Durum=1 (Kapalı) yaparak arşivle
                SqlCommand komutSiparisKapat = new SqlCommand("UPDATE Siparisler SET Durum=1 WHERE MasaID=@mID AND Durum=0", baglanti);
                komutSiparisKapat.Parameters.AddWithValue("@mID", sadeceRakam);
                komutSiparisKapat.ExecuteNonQuery();

                baglanti.Close();

                // 2. Görsel olarak Masalar formundaki butonu yeşil yapalım
                FormMasalar frmMasalar = (FormMasalar)Application.OpenForms["FormMasalar"];
                if (frmMasalar != null)
                {
                    Control[] controls = frmMasalar.Controls.Find("btnMasa" + sadeceRakam, true);
                    if (controls.Length > 0) controls[0].BackColor = Color.Green;
                }

                MessageBox.Show("Ödeme alındı. Masa şu an Boş.");
                this.Close(); // Sipariş ekranını kapat
            }
        }

        private void dgvSiparisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Seçilen satırdaki satış ID'sini ve adet bilgisini alıyoruz
            // Not: SQL sorgunda SatisID'yi de çektiğinden emin olmalısın
            lblSatisID.Text = dgvSiparisler.CurrentRow.Cells["SatisID"].Value.ToString();
            nmrAdet.Value = Convert.ToDecimal(dgvSiparisler.CurrentRow.Cells["Adet"].Value);
            cmbUrunler.Text = dgvSiparisler.CurrentRow.Cells["UrunAd"].Value.ToString();
        }

        private void btnSiparisSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblSatisID.Text)) return;

            baglanti.Open();
            SqlCommand komutSil = new SqlCommand("DELETE FROM SiparisDetaylari WHERE SatisID=@p1", baglanti);
            komutSil.Parameters.AddWithValue("@p1", lblSatisID.Text);
            komutSil.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Sipariş satırı silindi.");
            SiparisleriGoster(); // Tabloyu ve toplamı yeniler
        }

        private void btnSiparisGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblSatisID.Text)) return;

            baglanti.Open();
            SqlCommand komutGuncelle = new SqlCommand("UPDATE SiparisDetaylari SET Adet=@p1 WHERE SatisID=@p2", baglanti);
            komutGuncelle.Parameters.AddWithValue("@p1", nmrAdet.Value);
            komutGuncelle.Parameters.AddWithValue("@p2", lblSatisID.Text);
            komutGuncelle.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Sipariş adedi güncellendi.");
            SiparisleriGoster();
        }
    }
}
