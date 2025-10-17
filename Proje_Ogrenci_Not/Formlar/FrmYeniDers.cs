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
    public partial class FrmYeniDers : Form
    {
        public FrmYeniDers()
        {
            InitializeComponent();
        }
        OgrenciNotEntities db = new OgrenciNotEntities();

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            TBL_Dersler t = new TBL_Dersler();
            t.DersAd = txtDersAd.Text;
            db.TBL_Dersler.Add(t);
            db.SaveChanges();
            MessageBox.Show("ders kayıt işlemi başarılı bir şekilde gerçekleşti.","Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
