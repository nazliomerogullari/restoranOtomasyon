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

    public partial class FormUrunler : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=NAZL\\SQLEXPRESS;Initial Catalog=RestoranDB;Integrated Security=True");
        void KategorileriGetir()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT * FROM Kategoriler", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                // SQL'deki 'KategoriAd' sütunundaki verileri ComboBox'a ekler
                cmbKategori.Items.Add(dr["KategoriAd"].ToString());
            }
            baglanti.Close();
        }
        void UrunleriListele()
{
    baglanti.Open(); //
    // Ürünleri ve bağlı oldukları kategorilerin adlarını beraber çekiyoruz
    string sorgu = "SELECT UrunID, UrunAd, Fiyat, KategoriAd FROM Urunler INNER JOIN Kategoriler ON Urunler.KategoriID = Kategoriler.KategoriID";
    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti); //
    DataTable dt = new DataTable(); //
    da.Fill(dt); //
    dgvUrunler.DataSource = dt; //
    baglanti.Close(); //
}
        public FormUrunler()
        {
            InitializeComponent();
        }

        private void FormUrunler_Load(object sender, EventArgs e)
        {
            KategorileriGetir();
            UrunleriListele();
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open(); //

                // Önce seçilen kategorinin ID'sini SQL'den öğrenmemiz lazım
                SqlCommand komutKategori = new SqlCommand("SELECT KategoriID FROM Kategoriler WHERE KategoriAd=@pKat", baglanti);
                komutKategori.Parameters.AddWithValue("@pKat", cmbKategori.Text);
                int secilenKategoriID = Convert.ToInt32(komutKategori.ExecuteScalar());

                // Şimdi asıl ürün ekleme komutunu yazıyoruz
                SqlCommand komutEkle = new SqlCommand("INSERT INTO Urunler (UrunAd, Fiyat, KategoriID) VALUES (@p1, @p2, @p3)", baglanti);
                komutEkle.Parameters.AddWithValue("@p1", txtUrunAd.Text);
                komutEkle.Parameters.AddWithValue("@p2", decimal.Parse(txtFiyat.Text));
                komutEkle.Parameters.AddWithValue("@p3", secilenKategoriID);

                komutEkle.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Ürün başarıyla eklendi!");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message);
                if (baglanti.State == System.Data.ConnectionState.Open) baglanti.Close();
            }
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Seçili satırdaki verileri kontrollere doldurur
            lblUrunID.Text = dgvUrunler.CurrentRow.Cells["UrunID"].Value.ToString();
            txtUrunAd.Text = dgvUrunler.CurrentRow.Cells["UrunAd"].Value.ToString();
            txtFiyat.Text = dgvUrunler.CurrentRow.Cells["Fiyat"].Value.ToString();
            cmbKategori.Text = dgvUrunler.CurrentRow.Cells["KategoriAd"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblUrunID.Text)) { MessageBox.Show("Lütfen bir ürün seçin!"); return; }

            baglanti.Open();
            // SQL UPDATE komutu ile verileri güncelliyoruz
            SqlCommand komut = new SqlCommand("UPDATE Urunler SET UrunAd=@p1, Fiyat=@p2 WHERE UrunID=@p3", baglanti);
            komut.Parameters.AddWithValue("@p1", txtUrunAd.Text);
            komut.Parameters.AddWithValue("@p2", decimal.Parse(txtFiyat.Text));
            komut.Parameters.AddWithValue("@p3", lblUrunID.Text);

            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Ürün başarıyla güncellendi.");
            UrunleriListele(); // Tabloyu yenileyen metodunuzu çağırın
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblUrunID.Text)) { MessageBox.Show("Lütfen silinecek ürünü seçin!"); return; }

            DialogResult onay = MessageBox.Show("Bu ürünü silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo);

            if (onay == DialogResult.Yes)
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("DELETE FROM Urunler WHERE UrunID=@p1", baglanti);
                komut.Parameters.AddWithValue("@p1", lblUrunID.Text);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Ürün silindi.");
                UrunleriListele();
            }
        }
    }
}
