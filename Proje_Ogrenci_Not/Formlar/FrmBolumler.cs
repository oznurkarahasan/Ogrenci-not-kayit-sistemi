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
    public partial class FrmBolumler : Form
    {
        public FrmBolumler()
        {
            InitializeComponent();
        }
        OgrenciNotEntities db = new OgrenciNotEntities();
        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            if(txtBolumAd.Text == "")
            {
                errorProvider1.SetError(txtBolumAd, "Bölüm adı boş geçilemez");
                //hangi txtbox uzerinde çalışacak imleç üzerine geldiğinde ne yazcak
            }
            else
            {
                TBL_Bolum t = new TBL_Bolum();
                t.BolumAd = txtBolumAd.Text;
                db.TBL_Bolum.Add(t);
                db.SaveChanges();
                MessageBox.Show("Bölüm ekleme işlemi başarılı olarak gerçekleşti" , "Bilgi" , MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
