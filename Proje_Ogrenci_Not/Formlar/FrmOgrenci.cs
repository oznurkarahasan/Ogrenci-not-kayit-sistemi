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
using Proje_Ogrenci_Not.Entity;

namespace Proje_Ogrenci_Not.Formlar
{
    public partial class FrmOgrenci : Form
    {
        public FrmOgrenci()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-TT4EBD7\\SQLEXPRESS;Initial Catalog=OgrenciNot;Integrated Security=True;Encrypt=False");

        OgrenciNotEntities db = new OgrenciNotEntities();
        void listele()
        {
            var degerler = from x in db.TBL_Ogrenci
                           select new
                           {
                               x.OgrenciID,
                               x.OgrenciAd,
                               x.OgrenciSoyad,
                               x.OgrenciNumara,
                               x.OgrenciMail,
                               x.OgrenciSifre,
                               x.OgrenciResim,
                               //x.OgrenciD_Tarihi,
                               x.TBL_Bolum.BolumAd,
                               x.OgrenciBolum,
                               x.Ogrenci_durum,
                           };
            //dataGridView1.DataSource = degerler.ToList();
            //sadece durumu true olan verileri gösterme
            dataGridView1.DataSource = degerler.Where(x => x.Ogrenci_durum==true).ToList();

        }

        private void FrmOgrenci_Load(object sender, EventArgs e)
        {
            listele();
            dataGridView1.Columns["OgrenciBolum"].Visible = false;
            dataGridView1.Columns["Ogrenci_durum"].Visible = false;

            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from TBL_Bolum", baglanti);
            SqlDataAdapter da = new SqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox1.ValueMember = "BolumID"; // arka tarafta calışcak
            comboBox1.DisplayMember = "BolumAd"; //kullanıcaya gözükcek
            comboBox1.DataSource = dt;

        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            listele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txtID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtAd.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtNo.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtSifre.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            txtMail.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtResim.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            //var test = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
            //var test2 = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
            //var test3 = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
           // txtD_tarihi.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
           //maskedTextBox1.SelectedText = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
            comboBox1.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
            //cell 9 a geçtik çünkü 8 de display var bizim koymamaız gereken value
            //valuemember değeri de 9 da olduğu için cells 9 dedik
            


        }

        private void button1_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var x = db.TBL_Ogrenci.Find(id);
            //benim göndermiş olduğum id ye göre ilgili öğrenciyi bul ve bunu x e ata
            x.Ogrenci_durum = false;
            db.SaveChanges();
            MessageBox.Show("öğrenci başarılı bir şekilde sistemden silindi, silinen öğrencilere pasif öğrenciler listesi " +
                "üzerinden erişim sağlayabilirsiniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var x = db.TBL_Ogrenci.Find(id);
            //benim göndermiş olduğum id ye göre ilgili öğrenciyi bul ve bunu x e ata
            x.OgrenciAd = txtAd.Text;
            x.OgrenciSoyad = txtSoyad.Text;
            x.OgrenciNumara = txtNo.Text;
            x.OgrenciSifre = txtSifre.Text;
            x.OgrenciMail = txtMail.Text;
            x.OgrenciResim = txtResim.Text;
            x.OgrenciBolum = int.Parse(comboBox1.SelectedValue.ToString());
            db.SaveChanges();
            MessageBox.Show("öğrenci başarılı bir şekilde sistemden güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            listele();
        }

        private void btn_resimsec_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            txtResim.Text = openFileDialog1.FileName;
        }
    }
}
