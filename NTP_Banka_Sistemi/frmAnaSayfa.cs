using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NTP_Banka_Sistemi
{
    public partial class frmAnaSayfa : Form
    {
        public frmAnaSayfa()
        {
            InitializeComponent();
        }

        private void müşteriEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Ekle musteri_ekle = new M_Musteri_Ekle();
            musteri_ekle.MdiParent = this;
            musteri_ekle.Show();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void müşteriSilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Sil musteri_sil = new M_Musteri_Sil();
            musteri_sil.MdiParent = this;
            musteri_sil.Show();
        }

        private void müşteriListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Listele musteri_Listele = new M_Musteri_Listele();
            musteri_Listele.MdiParent = this;
            musteri_Listele.Show();
        }

        private void işlemAraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            I_islem_Ara islem_Ara = new I_islem_Ara();
            islem_Ara.MdiParent = this;
            islem_Ara.Show();
        }

        private void müşteriGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Guncelle musteri_Guncelle = new M_Musteri_Guncelle();
            musteri_Guncelle.MdiParent = this;
            musteri_Guncelle.Show();
        }

        private void müşteriAraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Ara musteri_Ara = new M_Musteri_Ara();
            musteri_Ara.MdiParent = this;
            musteri_Ara.Show();
        }

        private void işlemListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            I_islem_Listele islem_listele = new I_islem_Listele();
            islem_listele.MdiParent = this;
            islem_listele.Show();
        }

        private void transferListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PT_Transfer_Listele Transfer_Listele = new PT_Transfer_Listele();
            Transfer_Listele.MdiParent = this;
            Transfer_Listele.Show();
        }

        private void transferAraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PT_Transfer_Ara transfer_Ara = new PT_Transfer_Ara();
            transfer_Ara.MdiParent = this;
            transfer_Ara.Show();
        }

        private void kartEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            K_Kart_Ekle kart_Ekle = new K_Kart_Ekle();
            kart_Ekle.MdiParent = this;
            kart_Ekle.Show();
        }

        private void kartSilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            K_Kart_Sil kart_sil = new K_Kart_Sil();
            kart_sil.MdiParent = this;
            kart_sil.Show();
        }

        private void kartGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            K_Kart_Guncelle kart_guncelle = new K_Kart_Guncelle();
            kart_guncelle.MdiParent = this;
            kart_guncelle.Show();
        }

        private void kartListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            K_Kart_Listele kart_listele = new K_Kart_Listele();
            kart_listele.MdiParent = this;
            kart_listele.Show();
        }

        private void kartAraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            K_Kart_Ara kart_ara = new K_Kart_Ara();
            kart_ara.MdiParent = this;
            kart_ara.Show();
        }
    }
}
