using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Proje_Ogrenci_Not.Entity;

namespace Proje_Ogrenci_Not.Formlar
{
    public partial class FrmOgrenciKayit : Form
    {
        public FrmOgrenciKayit()
        {
            InitializeComponent();
        }
        OgrenciNotEntities db = new OgrenciNotEntities();
        //Data Source=DESKTOP-TT4EBD7\SQLEXPRESS;Initial Catalog=OgrenciNot;Integrated Security=True;Encrypt=False
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-TT4EBD7\\SQLEXPRESS;Initial Catalog=OgrenciNot;Integrated Security=True;Encrypt=False");
        private void label1_Click(object sender, EventArgs e)
        {

        }
        
        private void FrmOgrenciKayit_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from TBL_Bolum", baglanti);
            SqlDataAdapter da = new SqlDataAdapter(komut); 
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox1.ValueMember = "BolumID"; // arka tarafta calışcak
            comboBox1.DisplayMember = "BolumAd"; //kullanıcaya gözükcek
            comboBox1.DataSource = dt;

        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            //textBox1.Text = comboBox1.SelectedValue.ToString();

            if(txtSifre.Text == txtSifre2.Text)
            {
                TBL_Ogrenci t = new TBL_Ogrenci(); //öğrenci nesnesi oluşturuldu
                t.OgrenciAd = txtAd.Text;
                t.OgrenciSoyad = txtSoyad.Text;
                t.OgrenciNumara = maskedTextBox1.Text;
                t.OgrenciMail = txtMail.Text;
                t.OgrenciResim = txtResim.Text;
                t.OgrenciSifre = txtSifre.Text;
                //t.OgrenciD_Tarihi = DateTime.Parse(masktxtdt.Text);
                t.OgrenciBolum = int.Parse(comboBox1.SelectedValue.ToString());

                db.TBL_Ogrenci.Add(t);
                db.SaveChanges();
                MessageBox.Show("Öğrenci bilgileri sisteme başarılı bir şekilde kaydedildi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Lütfen şifreleri birbiri ile aynı olacak şekilde girin", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Stop);
 
            }

        }

        private void btn_resimsec_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            txtResim.Text = openFileDialog1.FileName;
        }
    }
}
