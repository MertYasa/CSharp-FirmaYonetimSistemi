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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        private const string ConnectionString = "Data Source=YUSUFMERT\\SQLEXPRESS; Initial Catalog=Şirketim;Integrated Security=True";
        private SqlDataAdapter dataAdapter;
        private DataTable dataTable;
        private void button1_Click(object sender, EventArgs e)
        {
            string tcNo = textBox1.Text;
            string sicilNo = textBox2.Text;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Calisanlar WHERE TC_No = @TcNo AND Sicil_No = @SicilNo";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TcNo", tcNo);
                    command.Parameters.AddWithValue("@SicilNo", sicilNo);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            Form7 frm6 = new Form7();
                            frm6.Show();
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
