using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Proje_Ogrenci_Not.Formlar
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void btn_girisyap_Click(object sender, EventArgs e)
        {
            //Ado.net kullandık
            SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-TT4EBD7\\SQLEXPRESS;Initial Catalog=OgrenciNot;Integrated Security=True;Encrypt=False");

            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from TBL_Ogrenci where OgrenciNumara=@p1 and OgrenciSifre = @p2",baglanti);
            komut.Parameters.AddWithValue("@p1" ,txtno.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);

            SqlDataReader dr = komut.ExecuteReader(); //komut nesnesi aracılığıyla okuma gerçekleşti

            if(dr.Read())
            {
                //dr okuma gerçekleştiriyorsa, parametreler ifadelerle uyuşuyorsa
                //frm öğrenciden nesne üret ac ve formu gizle aksi durumda mesaj
                FrmOgrenciPanel frm = new FrmOgrenciPanel();
                frm.numara = txtno.Text;
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("numaranız veya şifreniz hatalıdır, lütfen tekrar deneyin", "hata" , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            baglanti.Close();
        }

        private void txtno_TextChanged(object sender, EventArgs e)
        {
            //textno değiştiğinde ne olur
            if(txtno.Text == "00000" && txtSifre.Text == "000")
            {
                FrmHarita harita = new FrmHarita();
                harita.Show();
                this.Hide();
            }
        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {
            if( txtSifre.Text == "000" && txtno.Text == "00000")
            {
                FrmHarita harita = new FrmHarita();
                harita.Show();
                this.Hide();
            }
        }
    }
}
