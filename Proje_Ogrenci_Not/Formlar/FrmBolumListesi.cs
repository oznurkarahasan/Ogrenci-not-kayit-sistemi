using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proje_Ogrenci_Not.Entity; //entity klasöründen gelen
namespace Proje_Ogrenci_Not.Formlar
{
    public partial class FrmBolumListesi : Form
    {
        public FrmBolumListesi()
        {
            InitializeComponent();
        }
        OgrenciNotEntities db = new OgrenciNotEntities();  //entity nesnesi

        private void FrmBolumListesi_Load(object sender, EventArgs e)
        {
            var degerler = from x in db.TBL_Bolum //datagridviewde istediğimiz sütunlar
                           select new
                           {
                               x.BolumID,
                               x.BolumAd,
                           };
            dataGridView1.DataSource = degerler.ToList();
            //dataGridView1.DataSource = db.TBL_Bolum.ToList();
            //bolum tablosundaki degerleri bize liste formatında getir
        }
    }
}
