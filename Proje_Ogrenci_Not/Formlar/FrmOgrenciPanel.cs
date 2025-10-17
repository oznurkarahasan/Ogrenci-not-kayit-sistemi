using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proje_Ogrenci_Not;
using Proje_Ogrenci_Not.Entity;

namespace Proje_Ogrenci_Not.Formlar
{
    public partial class FrmOgrenciPanel : Form
    {
        public FrmOgrenciPanel()
        {
            InitializeComponent();
        }
        public string numara; //numara public yapıldığı için diğer classlardan da ulaşılabilir
        OgrenciNotEntities db = new OgrenciNotEntities();
        int ogrenciid;
        private void FrmOgrenciPanel_Load(object sender, EventArgs e)
        {
            txtNo.Text = numara;
            txtAd.Text = db.TBL_Ogrenci.Where(x => x.OgrenciNumara == numara).Select(y => y.OgrenciAd).FirstOrDefault();
            txtSoyad.Text = db.TBL_Ogrenci.Where(x => x.OgrenciNumara == numara).Select(y => y.OgrenciSoyad).FirstOrDefault();
            txtNo.Text = db.TBL_Ogrenci.Where(x => x.OgrenciNumara == numara).Select(y => y.OgrenciNumara).FirstOrDefault();
            txtMail.Text = db.TBL_Ogrenci.Where(x => x.OgrenciNumara == numara).Select(y => y.OgrenciMail).FirstOrDefault();
            txtSifre.Text = db.TBL_Ogrenci.Where(x => x.OgrenciNumara == numara).Select(y => y.OgrenciSifre).FirstOrDefault();
            txtBolum.Text = db.TBL_Ogrenci.Where(x => x.OgrenciNumara == numara).Select(y => y.OgrenciBolum).FirstOrDefault().ToString();
            
            ogrenciid = db.TBL_Ogrenci.Where(x=>x.OgrenciNumara == numara).Select(y=>y.OgrenciID).FirstOrDefault();
            var sinavnotlari = (from x in db.TBL_Notlar 
                                select new
                                {
                                    x.TBL_Dersler.DersAd,
                                    x.Sinav1,
                                    x.Sinav2,
                                    x.Sinav3,
                                    x.Quiz1,
                                    x.Quiz2,
                                    x.Proje,
                                    x.Ortalama,
                                    x.Ogrenci
                                }).Where(y=>y.Ogrenci == ogrenciid ).ToList();
            dataGridView1.DataSource = sinavnotlari;
        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            if (txtyenisifre.Text == txtsifretekrar.Text)
            {

                var deger = db.TBL_Ogrenci.Find(ogrenciid);
                deger.OgrenciSifre = txtyenisifre.Text;  // deger id değerine dahip öğrenci bilgilerini tutuyor.
                db.SaveChanges();
                MessageBox.Show("şifre değiştirme işlemi başarılı bir şekilde gerçekleşti");
            }
            else
            {
                MessageBox.Show("girdiğiniz yeni şifreler birbiriyle uyuşmuyor.");
            }
        }
    }
}
