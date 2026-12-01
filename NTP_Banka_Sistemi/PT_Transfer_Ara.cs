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
    public partial class PT_Transfer_Ara : Form
    {
        public PT_Transfer_Ara()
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
            string sorgu = "SELECT ID, GönderenAd as [Gönderen İsim], GönderenSoyad as [Gönderen Soyad], GönderenTCNO as [Gönderen TC Kimlik], AlıcıAd as [Gönderilen İsim], AlıcıSoyad as [Gönderilen Soyad], AlıcıTCNO as [Gönderilen TC Kimlik], İletilenMiktar as [Miktar], Acıklama as [Açıklama], Tarih, Saat FROM TBL_Para_Transferleri";
            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();


            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "TBL_Para_Transferleri");

            dataGridView1.DataSource = ds.Tables["TBL_Para_Transferleri"];

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Width = 100;
            dataGridView1.Columns[2].Width = 100;
            dataGridView1.Columns[3].Width = 150;
            dataGridView1.Columns[4].Width = 100;
            dataGridView1.Columns[5].Width = 100;
            dataGridView1.Columns[6].Width = 150;
            dataGridView1.Columns[7].Width = 100;
            dataGridView1.Columns[8].Width = 100;
            dataGridView1.Columns[9].Width = 100;
            dataGridView1.Columns[10].Width = 100;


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

        private void PT_Transfer_Ara_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            con = new OleDbConnection(bagcumlesi);

            string sorgu = "SELECT ID, GönderenAd as [Gönderen İsim], GönderenSoyad as [Gönderen Soyad], GönderenTCNO as [Gönderen TC Kimlik], AlıcıAd as [Gönderilen İsim], AlıcıSoyad as [Gönderilen Soyad], AlıcıTCNO as [Gönderilen TC Kimlik], İletilenMiktar as [Miktar], Acıklama as [Açıklama], Tarih, Saat FROM TBL_Para_Transferleri WHERE Tarih LIKE '%" + txtTarih.Text + "%'";

            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();

            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "TBL_Musteriler");

            dataGridView1.DataSource = ds.Tables["TBL_Musteriler"];

            if (con.State == ConnectionState.Open) con.Close();
        }
    }
}
