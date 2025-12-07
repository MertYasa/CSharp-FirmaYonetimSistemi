using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GorsleProglama_2.Odev
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        SqlConnection baglan = new SqlConnection("Data Source=YUSUFMERT\\SQLEXPRESS; Initial Catalog=Şirketim;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(textBox1.Text)|| string.IsNullOrEmpty(textBox2.Text)|| string.IsNullOrEmpty(textBox3.Text)|| string.IsNullOrEmpty(textBox4.Text) || !(radioButton1.Checked || radioButton2.Checked) )
                {
                    MessageBox.Show("Tüm alanlar zorunludur!","Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
               else if (textBox1.Text.Length != 11 || textBox2.Text.Length != 8)
                {
                    MessageBox.Show("TC No 11 haneden ve Sicil No 8 haneden oluşmalı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            
                else if (radioButton1.Checked)
                {
                    baglan.Open();
                    SqlCommand komut = new SqlCommand("Insert into Calisanlar(TC_No, Sicil_No, Ad , Soyad , Cinsiyet) values('" + textBox1.Text + "', '" + textBox2.Text + "', '" + textBox3.Text + "', '" + textBox4.Text + "', '" + radioButton1.Text + "')", baglan);
                    komut.ExecuteNonQuery();
                    baglan.Close();
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    radioButton1.Checked = false;
                    MessageBox.Show("Çalışan başarıyla eklendi");
                }
                else if (radioButton2.Checked)
                {
                    baglan.Open();
                    SqlCommand komut2 = new SqlCommand("Insert into Calisanlar(TC_No, Sicil_No, Ad, Soyad, Cinsiyet) values('" + textBox1.Text + "', '" + textBox2.Text + "', '" + textBox3.Text + "', '" + textBox4.Text + "', '" + radioButton2.Text + "')", baglan);
                    komut2.ExecuteNonQuery();
                    baglan.Close();
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    radioButton2.Checked = false;
                    MessageBox.Show("Çalışan başarıyla eklendi");
                }
            }
            catch
            {
                MessageBox.Show("Lütfen tüm alanları doğru bir şekilde doldurunuz", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 frm2 = new Form3();
            frm2.Show();
            this.Hide();
        }
    }
}
