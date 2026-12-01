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
    public partial class K_Kart_Ara : Form
    {
        public K_Kart_Ara()
        {
            InitializeComponent();
        }
        OleDbConnection con;
        OleDbCommand cmd;
        OleDbDataAdapter da;
        DataSet ds;

        string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Banka_Sistemi.accdb";

        void Listele()
        {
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
            dataGridView1.Columns[3].Width = 100;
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

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void K_Kart_Ara_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            con = new OleDbConnection(bagcumlesi);

            string sorgu = "SELECT ID, KartNumarasi as [Kart Nuamrası], Sifre as [Şifre], Ad as [İsim], Soyad, TCNO as [TC Kimlik Numarası], OlusturmaTarihi as [Oluşturma Tarihi] FROM TBL_Kartlar WHERE KartNumarasi LIKE '%" + txtKartNumarasi.Text + "%'";

            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();

            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "TBL_Kartlar");

            dataGridView1.DataSource = ds.Tables["TBL_Kartlar"];

            if (con.State == ConnectionState.Open) con.Close();
        }
    }
}
