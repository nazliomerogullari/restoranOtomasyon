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
    public partial class FormKategoriler : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=NAZL\\SQLEXPRESS;Initial Catalog=RestoranDB;Integrated Security=True");
        void KategorileriListele()
        {
            baglanti.Open(); // Veritabanı kapısını aç
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Kategoriler", baglanti); // Verileri çek
            DataTable dt = new DataTable(); // Verileri hafızada tutacak bir tablo oluştur
            da.Fill(dt); // Çekilen verileri bu tabloya doldur
            dgvKategoriler.DataSource = dt; // Formdaki DataGridView'a bu tabloyu bağla
            baglanti.Close(); // Kapıyı kapat
        }
        public FormKategoriler()
        {
            InitializeComponent();
        }

        private void FormKategoriler_Load(object sender, EventArgs e)
        {
            KategorileriListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open(); // Kapıyı açıyoruz

                // SQL'e komutu hazırlıyoruz: "Kategoriler tablosundaki KategoriAd sütununa şu değeri ekle"
                SqlCommand komut = new SqlCommand("INSERT INTO Kategoriler (KategoriAd) VALUES (@p1)", baglanti);

                // Güvenlik için TextBox'taki yazıyı '@p1' adlı parametreye aktarıyoruz
                komut.Parameters.AddWithValue("@p1", txtKategoriAd.Text);

                komut.ExecuteNonQuery(); // Komutu çalıştır (Veriyi gönder)

                baglanti.Close(); // Kapıyı kapatıyoruz

                MessageBox.Show("Kategori başarıyla eklendi!");

                // Tabloyu hemen güncellemek için az önce yazdığımız listeleme makinesini tekrar çağırıyoruz
                KategorileriListele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bir hata oluştu: " + hata.Message);
            }
        }

        private void dgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Tıklanan satırdaki verileri araçlara doldurur
            lblKategoriID.Text = dgvKategoriler.CurrentRow.Cells["KategoriID"].Value.ToString();
            txtKategoriAd.Text = dgvKategoriler.CurrentRow.Cells["KategoriAd"].Value.ToString();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                // SQL Komutu: İsmi TextBox'ta yazan kategoriyi sil
                SqlCommand komut = new SqlCommand("DELETE FROM Kategoriler WHERE KategoriAd=@p1", baglanti);
                komut.Parameters.AddWithValue("@p1", txtKategoriAd.Text);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Kategori silindi.");
                KategorileriListele(); // Tabloyu güncelle
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblKategoriID.Text))
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz kategoriyi tablodan seçin!");
                return;
            }

            baglanti.Open();
            // SQL UPDATE komutu ile sadece seçili ID'yi güncelliyoruz
            SqlCommand komut = new SqlCommand("UPDATE Kategoriler SET KategoriAd=@p1 WHERE KategoriID=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", txtKategoriAd.Text);
            komut.Parameters.AddWithValue("@p2", lblKategoriID.Text);

            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Kategori başarıyla güncellendi.");
            KategorileriListele(); // Tabloyu yenileyen metodun ismi neyse onu çağır
        }
    }
}
