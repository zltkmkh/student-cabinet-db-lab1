using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentCabinetApp
{
    public partial class QueryEdit : Form
    {
        private const string ConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=StudentCabinetDB;Integrated Security=True";

        public QueryEdit()
        {
            InitializeComponent();
        }

        private void btnDoSql_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlconn = new SqlConnection(ConnectionString))
                {
                    sqlconn.Open();
                    using (SqlDataAdapter oda = new SqlDataAdapter(TestInput.Text, sqlconn))
                    {
                        DataTable dt = new DataTable();
                        oda.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка виконання запиту: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            TestInput.Clear();
            TestInput.Text = "SELECT ";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}