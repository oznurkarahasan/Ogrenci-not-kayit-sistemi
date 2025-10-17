using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje_Ogrenci_Not.Formlar
{
    public partial class FrmHarita : Form
    {
        public FrmHarita()
        {
            InitializeComponent();
        }

        private void pnlDersListesi_Click(object sender, EventArgs e)
        {
            FrmDersListesi frm = new FrmDersListesi();
            frm.Show();
        }

        private void pnlOgrenci_Click(object sender, EventArgs e)
        {
            FrmOgrenci frm = new FrmOgrenci();
            frm.Show();
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            FrmBolumListesi frm = new FrmBolumListesi();
            frm.Show();
        }

        private void pnlOgrencikayit_Click(object sender, EventArgs e)
        {
            FrmOgrenciKayit frm = new FrmOgrenciKayit();
            frm.Show();

        }

        private void pnlNotlar_Click(object sender, EventArgs e)
        {
            FrmNotlar frm = new FrmNotlar();
            frm.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        { }

        private void panel8_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Öğrenci Akademisyen sınav not kayıt sistemimize hoşgeldiniz", "Yardım Penceresi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void frmyeniders_Click(object sender, EventArgs e)
        {
            FrmYeniDers frm = new FrmYeniDers();
            frm.Show();

        }

        private void pnlYenibölüm_Click(object sender, EventArgs e)
        {
            FrmBolumler frm = new FrmBolumler();
            frm.Show();
        }

        private void pnlcikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
