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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        SqlConnection baglan = new SqlConnection("Data Source=YUSUFMERT\\SQLEXPRESS; Initial Catalog=Şirketim;Integrated Security=True");
        private const string ConnectionString = "Data Source=YUSUFMERT\\SQLEXPRESS;Initial Catalog=Şirketim;Integrated Security=True";

        private void button1_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();

            using (SqlConnection baglan = new SqlConnection(ConnectionString))
            {
                baglan.Open();
                SqlCommand komut = new SqlCommand("Select TC_No, Sicil_No, Ad, Soyad, Cinsiyet From Calisanlar Where TC_No = @TcNo", baglan);
                komut.Parameters.AddWithValue("@TcNo", textBox1.Text);

                using (SqlDataReader oku = komut.ExecuteReader())
                {
                    if (oku.HasRows)
                    {
                        while (oku.Read())
                        {
                            ListViewItem item = new ListViewItem(oku["TC_No"].ToString());
                            item.SubItems.Add(oku["Sicil_No"].ToString());
                            item.SubItems.Add(oku["Ad"].ToString());
                            item.SubItems.Add(oku["Soyad"].ToString());
                            item.SubItems.Add(oku["Cinsiyet"].ToString());
                            listView1.Items.Add(item);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Bu şirkette böyle bir çalışan yok!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
        
        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1 != null && listView1.SelectedItems.Count > 0)
            {

                int selectedIndex = listView1.SelectedIndices[0];
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    string sqlQuery = "DELETE FROM Calisanlar WHERE TC_No = @TC_No";
                    using (SqlCommand command = new SqlCommand(sqlQuery, connection))
                    {
                        command.Parameters.AddWithValue("@TC_No", listView1.Items[selectedIndex].SubItems[0].Text);
                        command.ExecuteNonQuery();
                    }
                }
                listView1.Items.RemoveAt(selectedIndex);
                textBox1.Clear();
                MessageBox.Show("Çalışan başırıyla çıkarıldı!");
            }
            else
            {
                MessageBox.Show("Lütfen çalışan seçiniz");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 frm2 = new Form3();
            frm2.Show();
            this.Hide();
        }
    }
}
