using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NTP_Banka_Sistemi
{
    public partial class K_Kart_Ekle : Form
    {
        public K_Kart_Ekle()
        {
            InitializeComponent();
        }
        OleDbConnection con;
        OleDbCommand cmd;
        OleDbDataAdapter da;
        DataSet ds;

        void Listele()
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Banka_Sistemi.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "SELECT ID, KartNumarasi as [Kart Nuamrası], Sifre as [Şifre], Ad as [İsim], Soyad, TCNO as [TC Kimlik Numarası], OlusturmaTarihi as [Oluşturma Tarihi] FROM TBL_Kartlar";
            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();


            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "TBL_Kartlar");

            dataGridView1.DataSource = ds.Tables["TBL_Kartlar"];

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Width = 250;
            dataGridView1.Columns[2].Width = 100;
            dataGridView1.Columns[3].Width = 150;
            dataGridView1.Columns[4].Width = 150;
            dataGridView1.Columns[5].Width = 150;
            dataGridView1.Columns[6].Width = 150;

            if (con.State == ConnectionState.Open) con.Close();

        }

        void DataGridRenk()
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Yellow;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.Black;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Bisque;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Beige;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtMusteriAdi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMusteriTC_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtMusteriSoyadi_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Banka_Sistemi.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "INSERT INTO TBL_Kartlar(KartNumarasi, Sifre, Ad, Soyad, TCNO, OlusturmaTarihi) VALUES(@KartNumarasi, @Sifre, @Ad, @Soyad, @TCNO, @OlusturmaTarihi)";

            cmd = new OleDbCommand(sorgu, con);

            cmd.Parameters.AddWithValue("@KartNumarasi", txtKartNumarasi.Text);
            cmd.Parameters.AddWithValue("@Sifre", txtSifre.Text);
            cmd.Parameters.AddWithValue("@Ad", txtMusteriAdi.Text);
            cmd.Parameters.AddWithValue("@Soyad", txtMusteriSoyadi.Text);
            cmd.Parameters.AddWithValue("@TCNO", txtMusteriTC.Text);
            cmd.Parameters.AddWithValue("@OlusturmaTarihi", txtTarih.Text);

            DialogResult cevap = MessageBox.Show("Kart eklemek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                if (con.State == ConnectionState.Closed) { con.Open(); }
                cmd.ExecuteNonQuery();
                MessageBox.Show("Kayıt işlemi tamamlandı", "Kaydet");
                Listele();
            }
            else
            {
                MessageBox.Show("Kayıt işlemi iptal edildi", "Uyarı");
            }
            con.Close();
        }

        private void K_Kart_Ekle_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }
    }
}
