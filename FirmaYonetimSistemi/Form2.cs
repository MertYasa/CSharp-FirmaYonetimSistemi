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

namespace GorsleProglama_2.Odev
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private const string ConnectionString = "Data Source=YUSUFMERT\\SQLEXPRESS; Initial Catalog=Şirketim;Integrated Security=True";
        private SqlDataAdapter dataAdapter;
        private DataTable dataTable;
        private void button1_Click(object sender, EventArgs e)
        {
            string tcNo = textBox1.Text;
            string sifre = textBox2.Text;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Yöneticiler WHERE TC_No = @TcNo AND Şifre = @Sifre";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TcNo", tcNo);
                    command.Parameters.AddWithValue("@Sifre", sifre);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            Form3 frm2 = new Form3();
                            frm2.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
                        }
                    }
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 frm2 = new Form1();
            frm2.Show();
            this.Hide();
        }
    }
}
