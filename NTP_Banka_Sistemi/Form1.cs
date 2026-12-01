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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        OleDbConnection con;
        OleDbCommand cmd;


        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0; Data Source = Banka_Sistemi.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "SELECT * FROM TBL_Admin WHERE kad = @kad and sifre = @sifre";
            cmd = new OleDbCommand(sorgu, con);
            cmd.Parameters.AddWithValue("@kad", txtKullaniciAdi.Text);
            cmd.Parameters.AddWithValue("@sifre", txtParola.Text);

            if (con.State == ConnectionState.Closed) con.Open();

            OleDbDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                frmAnaSayfa frm = new frmAnaSayfa();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
            }
        }
    }
}
