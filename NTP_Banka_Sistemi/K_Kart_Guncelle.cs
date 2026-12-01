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
    public partial class K_Kart_Guncelle : Form
    {
        public K_Kart_Guncelle()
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

        private void K_Kart_Guncelle_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }

        private void btnKartGuncelle_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Önce kayıt seçiniz!", "Güncelleme Uyarısı");
            }
            else
            {
                DialogResult cvp = MessageBox.Show("Kayıt güncellenecek emin misiniz?", "Güncelleme işlemi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DialogResult.Yes == cvp)
                {
                    con = new OleDbConnection(bagcumlesi);

                    string sorgu = "UPDATE TBL_Kartlar SET " +
                          "Ad = '" + txtMusteriAdi.Text + "', " +
                          "Soyad = '" + txtMusteriSoyadi.Text + "', " +
                          "TCNO = '" + txtMusteriTC.Text + "', " +
                          "OlusturmaTarihi = '" + txtTarih.Text + "', " +
                          "Sifre = '" + txtSifre.Text + "', " + 
                          "KartNumarasi = '" + txtKartNumarasi.Text + "' " +
                          "WHERE ID = " + txtID.Text;

                    cmd = new OleDbCommand(sorgu, con);

                    if (con.State == ConnectionState.Closed) con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    txtID.Clear();
                    txtMusteriAdi.Clear();
                    txtMusteriSoyadi.Clear();
                    txtMusteriTC.Clear();
                    txtSifre.Clear();
                    txtTarih.Clear();
                    txtKartNumarasi.Clear();


                    Listele();
                    MessageBox.Show("Güncelleme işlemi tamamlandı!", "Tamamlandı");
                }
                else
                {
                    MessageBox.Show("Güncelleme iptal edildi.", "İptal");
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtKartNumarasi.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtSifre.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtMusteriAdi.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtMusteriSoyadi.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtMusteriTC.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtTarih.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
        }
    }
}
