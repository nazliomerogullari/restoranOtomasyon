using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; // SQL komutlarını çalıştırmamıza yarar
using System.Windows.Forms;

namespace RestoranSistemi
{
    public partial class Form1 : Form
    {
        // BILGISAYAR_ADIN kısmına SSMS açılırken gelen Server Name'i yazmalısın (Örn: NAZLI\SQLEXPRESS)
        SqlConnection baglanti = new SqlConnection("Data Source=NAZL\\SQLEXPRESS;Initial Catalog=RestoranDB;Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                MessageBox.Show("Veritabanı Bağlantısı Başarılı!");
                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message);
            }
        }

        private void Kategoriler_Click(object sender, EventArgs e)
        {
            FormKategoriler frm = new FormKategoriler();
            frm.Show(); // Kategoriler penceresini açar
        }

        private void Ürünler_Click(object sender, EventArgs e)
        {
            FormUrunler frm = new FormUrunler();
            frm.Show();
        }

        private void Masalar_Click(object sender, EventArgs e)
        {
            FormMasalar frm = new FormMasalar();
            frm.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
