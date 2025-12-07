using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GorsleProglama_2.Odev
{
    public partial class Form7 : Form
    {
        SqlConnection baglan = new SqlConnection("Data Source=YUSUFMERT\\SQLEXPRESS; Initial Catalog=Şirketim;Integrated Security=True");
       
        public Form7()
        {
            InitializeComponent();
        }
        private int alanBoyut;
        private int okX, okY;
        private int KomutSayisi = 0;
        private string okYonu;
        private void button1_Click(object sender, EventArgs e)
        {
            alanBoyut = Convert.ToInt32(textBox1.Text);
            okX = Convert.ToInt32(textBox2.Text);
            okY = Convert.ToInt32(textBox3.Text);
            okYonu = comboBox1.SelectedItem.ToString();
                baglan.Open();
                using (var komut = new SqlCommand("Insert Into Robot (Hareket_Sırası, X_Konumu, Y_Konumu, Yön, Alan) Values (@KomutSayisi, @X, @Y, @Yon, @AlanBoyut)", baglan))
                {
                    komut.Parameters.AddWithValue("@KomutSayisi", KomutSayisi);
                    komut.Parameters.AddWithValue("@X", okX);
                    komut.Parameters.AddWithValue("@Y", okY);
                    komut.Parameters.AddWithValue("@Yon", okYonu);
                    komut.Parameters.AddWithValue("@AlanBoyut", alanBoyut);
                    komut.ExecuteNonQuery();
                }
                baglan.Close();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string komutlar = textBox4.Text;
            char[] komutDizisi = komutlar.ToCharArray();
            foreach (char komut in komutDizisi)
            {
                if (komut == 'L')
                    SolaDon();
                else if (komut == 'R')
                    SagaDon();
                else if (komut == 'M')
                    IleriGit();
                else
                    MessageBox.Show("Lütfen doğru komutları giriniz\n L - R - M", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            KomutSayisi = listView1.Items.Count + 1;
            ListViewItem item = new ListViewItem(new[] { KomutSayisi.ToString(), okX.ToString(), okY.ToString()  });
            listView1.Items.Add(item);
            label7.Text = okX.ToString()+" "+ okY.ToString();
                baglan.Open();
                using (var komut = new SqlCommand("Insert Into Robot (Hareket_Sırası, X_Konumu, Y_Konumu, Yön, Alan) Values (@KomutSayisi, @X, @Y, @Yon, @AlanBoyut)", baglan))
                {
                    komut.Parameters.AddWithValue("@KomutSayisi", KomutSayisi);
                    komut.Parameters.AddWithValue("@X", okX);
                    komut.Parameters.AddWithValue("@Y", okY);
                    komut.Parameters.AddWithValue("@Yon", okYonu);
                    komut.Parameters.AddWithValue("@AlanBoyut", alanBoyut);
                    komut.ExecuteNonQuery();
                }
                baglan.Close();
        }
        private void SolaDon()
        {
            if (okYonu == "K")
                okYonu = "B";
            else if (okYonu == "B")
                okYonu = "G";
            else if (okYonu == "G")
                okYonu = "D";
            else if (okYonu == "D")
                okYonu = "K";
          
        }
        private void SagaDon()
        {
            if (okYonu == "K")
                okYonu = "D";
            else if (okYonu == "D")
                okYonu = "G";
            else if (okYonu == "G")
                okYonu = "B";
            else if (okYonu == "B")
                okYonu = "K";
            
        }
        private void IleriGit()
        {
            if (okYonu == "K" && okY < alanBoyut)
                okY++;
            else if (okYonu == "G" && okY > 0)
                okY--;
            else if (okYonu == "D" && okX < alanBoyut)
                okX++;
            else if (okYonu == "B" && okX > 0)
                okX--;
            else  {
                MessageBox.Show("Koordinat üzerinde sınırları aştınız","Uyarı", MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form6 frm2 = new Form6();
            frm2.Show();
            this.Hide();
        }
    }
   
}
