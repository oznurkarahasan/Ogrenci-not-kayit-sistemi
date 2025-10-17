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
    public partial class FrmDersListesi : Form
    {
        public FrmDersListesi()
        {
            InitializeComponent();
        }
        OgrenciNotEntities db = new OgrenciNotEntities();
        private void FrmDersListesi_Load(object sender, EventArgs e)
        {
            var derslistesi = from x in db.TBL_Dersler
                              select new
                              {
                                  x.DersID,
                                  x.DersAd,
                              };
            dataGridView1.DataSource = derslistesi.ToList();
        }
    }
}
