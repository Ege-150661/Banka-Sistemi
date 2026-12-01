using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;


namespace NTP_Banka_Sistemi
{
    public partial class M_Musteri_Ekle : Form
    {
        public M_Musteri_Ekle()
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
            string sorgu = "SELECT ID, Ad as [İsim], Soyad, TCNO as [Kimlik Numarası], Bakiye, VadeliMi as [Vade Durumu], KMHLimit as [Kredili Mevzuat Hesabı] FROM TBL_Musteriler";
            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();


            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "TBL_Musteriler");

            dataGridView1.DataSource = ds.Tables["TBL_Musteriler"];

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Width = 100;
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

        private void M_Musteri_Ekle_Load(object sender, EventArgs e)
        {
            DataGridRenk();
            Listele();
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Banka_Sistemi.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "INSERT INTO TBL_Musteriler(Ad, Soyad, TCNO, VadeliMi, KMHLimit) VALUES(@Ad, @Soyad, @TCNO, @VadeliMi, @KMHLimit)";

            cmd = new OleDbCommand(sorgu, con);

            cmd.Parameters.AddWithValue("@Ad", txtMusteriAdi.Text);
            cmd.Parameters.AddWithValue("@Soyad", txtMusteriSoyadi.Text);
            cmd.Parameters.AddWithValue("@TCNO", txtMusteriTC.Text);
            cmd.Parameters.AddWithValue("@VadeliMi", txtMusteriVade.Text);
            cmd.Parameters.AddWithValue("@KMHLimit", txtMusteriKMH.Text);

            DialogResult cevap = MessageBox.Show("Müşteri eklemek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
