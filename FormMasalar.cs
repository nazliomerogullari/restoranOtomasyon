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
    public partial class FormMasalar : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=NAZL\\SQLEXPRESS;Initial Catalog=RestoranDB;Integrated Security=True");
        public FormMasalar()
        {

            InitializeComponent();
        }
        void MasaDurumlariniGetir()
        {
            if (baglanti.State == ConnectionState.Closed) baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT MasaNo, Durum FROM Masalar", baglanti);
            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                string masaNo = dr["MasaNo"].ToString();
                string durum = dr["Durum"].ToString();

                // DÜZELTME: "btnMasa" + "1" = "btnMasa1"
                Control[] btn = this.Controls.Find("btnMasa" + masaNo, true);

                if (btn.Length > 0)
                {
                    // DÜZELTME: SQL'deki "Dolu" kelimesine ve büyük/küçük harfe duyarlı kontrol
                    if (durum.Trim() == "Dolu")
                    {
                        btn[0].BackColor = Color.Red;
                    }
                    else
                    {
                        btn[0].BackColor = Color.Green;
                    }
                }
            }
            dr.Close();
            baglanti.Close();
        }

        private void btnMasa1_Click(object sender, EventArgs e)
        {
            FormSiparis frm = new FormSiparis();
            frm.masaIsmi = "Masa 1"; // Form açılmadan önce hangi masa olduğunu söylüyoruz
            frm.Show();
        }

        private void btnMasa2_Click(object sender, EventArgs e)
        {
            FormSiparis frm = new FormSiparis();
            frm.masaIsmi = "Masa 2"; // Form açılmadan önce hangi masa olduğunu söylüyoruz
            frm.Show();
        }

        private void btnMasa3_Click(object sender, EventArgs e)
        {
            FormSiparis frm = new FormSiparis();
            frm.masaIsmi = "Masa 3"; // Form açılmadan önce hangi masa olduğunu söylüyoruz
            frm.Show();
        }

        private void btnMasa4_Click(object sender, EventArgs e)
        {
            FormSiparis frm = new FormSiparis();
            frm.masaIsmi = "Masa 4"; // Form açılmadan önce hangi masa olduğunu söylüyoruz
            frm.Show();
        }

        private void btnMasa5_Click(object sender, EventArgs e)
        {
            FormSiparis frm = new FormSiparis();
            frm.masaIsmi = "Masa 5"; // Form açılmadan önce hangi masa olduğunu söylüyoruz
            frm.Show();
        }

        private void btnMasa6_Click(object sender, EventArgs e)
        {
            FormSiparis frm = new FormSiparis();
            frm.masaIsmi = "Masa 6"; // Form açılmadan önce hangi masa olduğunu söylüyoruz
            frm.Show();
        }

        private void FormMasalar_Load(object sender, EventArgs e)
        {
           
            MasaDurumlariniGetir();
        }
    }
}
