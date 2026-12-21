using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Command_Builder_object_Builder
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Data Source=DESKTOP-C3O61R3\SQLEXPRESS01;Initial Catalog=SchoolDB;Integrated Security=True";

        private SqlDataAdapter adapter;
        private SqlCommandBuilder builder;
        private DataTable dt = new DataTable();
        private int selectedRowIndex = -1;

        public Form1()
        {
            InitializeComponent();
            InitializeConnectionAndAdapter();
        }

        private void InitializeConnectionAndAdapter()
        {
            SqlConnection con = new SqlConnection(connectionString);
            adapter = new SqlDataAdapter("SELECT Id, Name, Age, Course FROM Students", con);

            // SqlCommandBuilder wuxuu si otomaatig ah u dhisaa INSERT, UPDATE, iyo DELETE
            builder = new SqlCommandBuilder(adapter);
            adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dt.Clear();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
                selectedRowIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        // READ
        private void btnRead_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // INSERT
        private void btninsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textname.Text) ||
                !int.TryParse(textage.Text, out int age) ||
                string.IsNullOrWhiteSpace(textcourse.Text))
            {
                MessageBox.Show("Fadlan geli Name, Age (tiro), iyo Course.");
                return;
            }

            try
            {
                DataRow row = dt.NewRow();
                row["Name"] = textname.Text.Trim();
                row["Age"] = age;
                row["Course"] = textcourse.Text.Trim();
                dt.Rows.Add(row);

                adapter.Update(dt);
                LoadData();
                ClearInputs();
                MessageBox.Show("Saved to SQL Server!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert error: " + ex.Message);
            }
        }

        // UPDATE
        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0 || selectedRowIndex >= dt.Rows.Count)
            {
                MessageBox.Show("Ka dooro saf DataGridView-ka.");
                return;
            }

            if (!int.TryParse(textage.Text, out int age))
            {
                MessageBox.Show("Age waa inuu tiro ahaadaa.");
                return;
            }

            try
            {
                DataRow row = dt.Rows[selectedRowIndex];
                row["Name"] = textname.Text.Trim();
                row["Age"] = age;
                row["Course"] = textcourse.Text.Trim();

                adapter.Update(dt);
                LoadData();
                ClearInputs();
                MessageBox.Show("Updated in SQL Server!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
            }
        }

        // DELETE
        private void btndaled_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0 || selectedRowIndex >= dt.Rows.Count)
            {
                MessageBox.Show("Ka dooro saf DataGridView-ka.");
                return;
            }

            try
            {
                dt.Rows[selectedRowIndex].Delete();

                adapter.Update(dt);
                LoadData();
                ClearInputs();
                MessageBox.Show("Deleted from SQL Server!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedRowIndex = e.RowIndex;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            textname.Text = row.Cells["Name"].Value?.ToString();
            textage.Text = row.Cells["Age"].Value?.ToString();
            textcourse.Text = row.Cells["Course"].Value?.ToString();
        }

        private void ClearInputs()
        {
            selectedRowIndex = -1;
            textname.Clear();
            textage.Clear();
            textcourse.Clear();
            textname.Focus();
        }
    }
}