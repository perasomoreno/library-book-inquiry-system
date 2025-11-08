using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kutuphane_uygulamasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string durum="";
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data source=evkutuphane.mdb");
        void listele()
        {
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter("select * from Tablo1", baglanti);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            listele();
        }

        private void BtnListele_Click(object sender, EventArgs e)
        {
            listele();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == false)
            {
                durum = "0";
            }
            try
            {
                
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("insert into Tablo1 (kitapadi,yazar,tur,sayfa,durum) values (@p1,@p2,@p3,@p4,@p5)", baglanti);
            komut.Parameters.AddWithValue("@p1", TxtKitapAdi.Text);
            komut.Parameters.AddWithValue("@p2", TxtYazar.Text);
            komut.Parameters.AddWithValue("@p3", Cmbtur.Text);
            komut.Parameters.AddWithValue("@p4", Txtsyf.Text);
            komut.Parameters.AddWithValue("@p5", durum);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap sisteme kaydedildi.","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
            listele();
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Sayfa sayısı geçerli bir sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            durum = "0";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            durum = "1";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;        

            Txtkitapid.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            TxtKitapAdi.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            TxtYazar.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            Txtsyf.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            Cmbtur.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            if (dataGridView1.Rows[secilen].Cells[5].Value.ToString() == "True")
            {
                radioButton1.Checked = true;
            }





        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("delete from Tablo1 where kitapid=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", Txtkitapid.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap sistemden silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            listele();
            



        }

        private void BtnGüncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("update Tablo1 set kitapadi=@p1,tur=@p2,yazar=@p3,sayfa=@p4,durum=@p5 where kitapid=@p6", baglanti);
            komut.Parameters.AddWithValue("@p1", TxtKitapAdi.Text);
            komut.Parameters.AddWithValue("@p2", Cmbtur.Text);
            komut.Parameters.AddWithValue("@p3", TxtYazar.Text);
            komut.Parameters.AddWithValue("@p4", Txtsyf.Text);
            if (radioButton1.Checked == true) 
            {
                komut.Parameters.AddWithValue("@p5", durum);
            }
           
            komut.Parameters.AddWithValue("p0", Txtkitapid.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            listele();

            
        }

        private void BtnBul_Click(object sender, EventArgs e)
        {
            
            OleDbCommand komut = new OleDbCommand("select * from Tablo1 where kitapadi=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", Txtkitapbul.Text);
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void BtnAra_Click(object sender, EventArgs e)
        {
            
            OleDbCommand komut = new OleDbCommand("select * from Tablo1 where kitapadi like'%"+ Txtkitapbul.Text+"%'", baglanti);
            komut.Parameters.AddWithValue("@p1", Txtkitapbul.Text);
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void Txtsyf_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
    