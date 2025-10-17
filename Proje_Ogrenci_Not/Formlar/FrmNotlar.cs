using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proje_Ogrenci_Not.Entity; 

namespace Proje_Ogrenci_Not.Formlar
{
    public partial class FrmNotlar : Form
    {
        public FrmNotlar()
        {
            InitializeComponent();
        }
        OgrenciNotEntities db = new OgrenciNotEntities();

        private void FrmNotlar_Load(object sender, EventArgs e)
        {
            comboBox1.DisplayMember = "DersAd";
            comboBox1.ValueMember = "DersID";
            comboBox1.DataSource = db.TBL_Dersler.ToList();
            comboBox2.DisplayMember = "DersAd";
            comboBox2.ValueMember = "DersID";
            comboBox2.DataSource = db.TBL_Dersler.ToList();
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            TBL_Notlar t = new TBL_Notlar();
            t.Sinav1 = byte.Parse(txtSinav1.Text);
            t.Sinav2 = byte.Parse(txtSinav2.Text);
            t.Sinav3 = byte.Parse(txtSinav3.Text);
            t.Quiz1 = byte.Parse(txtQuiz1.Text);
            t.Quiz2 = byte.Parse(txtQuiz2.Text);
            t.Proje = byte.Parse(txtProje.Text);
            t.Ders = int.Parse(comboBox1.SelectedValue.ToString());
            t.Ogrenci = int.Parse(textOgrenci.Text);

            db.TBL_Notlar.Add(t);
            db.SaveChanges();
            MessageBox.Show("Öğrenci not bilgisi için sisteme kaydedildi.");
        }

        private void btn_hesapla_Click(object sender, EventArgs e)
        {
            int s1, s2, s3, q1, q2, proje;
            double ortalama;

            s1 = byte.Parse(txtSinav1.Text);
            s2 = byte.Parse(txtSinav2.Text);
            s3 = byte.Parse(txtSinav3.Text);
            q1 = byte.Parse(txtQuiz1.Text);
            q2 = byte.Parse(txtQuiz2.Text);
            proje = byte.Parse(txtProje.Text);
            ortalama = (s1 + s2 + s3 + q1 + q2 + proje)/6;
            txtOrta.Text = ortalama.ToString();



        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            //dataGridView1.DataSource = db.View_1.ToList();
            dataGridView1.DataSource = db.Notlar();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            var degerler = from x in db.TBL_Notlar
                           select new
                           {
                               x.NotID,
                               x.TBL_Dersler.DersAd,
                               x.TBL_Ogrenci.OgrenciAd,
                               x.TBL_Ogrenci.OgrenciSoyad,
                               x.Sinav1,
                               x.Sinav2,
                               x.Sinav3,
                               x.Quiz1,
                               x.Quiz2,
                               x.Proje,
                               x.Ortalama,
                               x.Ders,
                               
                           };
            int d = int.Parse(comboBox2.SelectedValue.ToString());
            dataGridView1.DataSource = degerler.Where(y=> y.Ders ==d).ToList();//comboboxtan gelen degerler derse eşit mi linq ile
            dataGridView1.Columns["Ders"].Visible = false; //ders kısmını gösterme
        }

        private void btn_ara_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBL_Notlar
                           select new
                           {
                               x.NotID,
                               x.TBL_Dersler.DersAd,
                               x.TBL_Ogrenci.OgrenciAd,
                               x.TBL_Ogrenci.OgrenciSoyad,
                               x.Sinav1,
                               x.Sinav2,
                               x.Sinav3,
                               x.Quiz1,
                               x.Quiz2,
                               x.Proje,
                               x.Ortalama,
                               x.Ogrenci,

                           };
            int i = int.Parse(txtno.Text);
            dataGridView1.DataSource = degerler.Where(y => y.Ogrenci == i).ToList();//comboboxtan gelen degerler derse eşit mi linq ile
            dataGridView1.Columns["Ogrenci"].Visible = false; //ders kısmını gösterme
        }

        private void btn_noileara_Click(object sender, EventArgs e)
        {
            string no = txtno.Text;
            var deger = db.TBL_Ogrenci.Where(x => x.OgrenciNumara == no).Select(y => y.OgrenciID).FirstOrDefault();
            //txtID.Text = deger.ToString(); //degerde öğrenci tablosundaki id tutuluyor
                                           //deger ismindeki değişkenin içine öğrenci nosu 97430 olan öğrenciyi getircez

            var notlar = from x in db.TBL_Notlar
                         select new
                         {
                             x.NotID,
                             x.TBL_Dersler.DersAd,
                             x.TBL_Ogrenci.OgrenciAd,
                             x.TBL_Ogrenci.OgrenciSoyad,
                             x.Sinav1,
                             x.Sinav2,
                             x.Sinav3,
                             x.Quiz1,
                             x.Quiz2,
                             x.Proje,
                             x.Ortalama,
                             x.Ogrenci,
                         };
            dataGridView1.DataSource = notlar.Where(z => z.Ogrenci == deger).ToList();
            dataGridView1.Columns["Ogrenci"].Visible = false;
            //notlar tablosundadaki ogrenci sutunana değerden gelen eşit olmalı degerde ogrenci ıd var
            //sınav notları

        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var x = db.TBL_Notlar.Find(id);
            //benim göndermiş olduğum id ye göre ilgili öğrenciyi bul ve bunu x e ata
            x.Sinav1 = int.Parse(txtSinav1.Text);
            x.Sinav2 = int.Parse(txtSinav2.Text);
            x.Sinav3 = int.Parse(txtSinav3.Text);
            x.Quiz1 = int.Parse(txtQuiz1.Text);
            x.Quiz2 = int.Parse(txtQuiz2.Text);
            x.Proje = int.Parse(txtProje.Text);
            x.Ortalama = decimal.Parse(txtOrta.Text);
            db.SaveChanges();
            MessageBox.Show("öğrenci notları başarılı bir şekilde güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
           

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtSinav1.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtSinav2.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            txtSinav3.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            txtQuiz1.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
            txtQuiz2.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
            txtProje.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
            //txtOrta.Text = dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();

            //comboBox1.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
        }
    }
}
