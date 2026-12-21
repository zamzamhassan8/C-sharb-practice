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
        private int selectedId = 0;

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

                if (dt.Columns.Contains("Id"))
                    dt.PrimaryKey = new[] { dt.Columns["Id"] };

                dataGridView1.DataSource = dt;
                selectedRowIndex = -1;
                selectedId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        // Helper u dhigma Save(dt => { ... })
        private void Save(Action<DataTable> modifyAction)
        {
            try
            {
                modifyAction(dt);
                int affected = adapter.Update(dt);
                LoadData();
                ClearInputs();
                MessageBox.Show($"Saved to SQL Server! ({affected} saf ayaa la beddelay)");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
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

            Save(table =>
            {
                DataRow row = table.NewRow();
                row["Name"] = textname.Text.Trim();
                row["Age"] = age;
                row["Course"] = textcourse.Text.Trim();
                table.Rows.Add(row);
            });
        }

        // UPDATE
        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Ka dooro saf DataGridView-ka.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textname.Text) ||
                !int.TryParse(textage.Text, out int age) ||
                string.IsNullOrWhiteSpace(textcourse.Text))
            {
                MessageBox.Show("Fadlan geli Name, Age (tiro), iyo Course.");
                return;
            }

            Save(table =>
            {
                DataRow[] rows = table.Select("Id = " + selectedId);
                foreach (DataRow row in rows)
                {
                    row["Name"] = textname.Text.Trim();
                    row["Course"] = textcourse.Text.Trim();
                    row["Age"] = age;
                }

                MessageBox.Show(rows.Length + " saf ayaa la beddelayaa");
            });
        }

        // DELETE
        private void btndaled_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0 || selectedRowIndex >= dt.Rows.Count)
            {
                MessageBox.Show("Ka dooro saf DataGridView-ka.");
                return;
            }

            Save(table =>
            {
                table.Rows[selectedRowIndex].Delete();
            });
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedRowIndex = e.RowIndex;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            if (row.Cells["Id"].Value != null && row.Cells["Id"].Value != DBNull.Value)
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);

            textname.Text = row.Cells["Name"].Value?.ToString();
            textage.Text = row.Cells["Age"].Value?.ToString();
            textcourse.Text = row.Cells["Course"].Value?.ToString();
        }

        private void ClearInputs()
        {
            selectedRowIndex = -1;
            selectedId = 0;
            textname.Clear();
            textage.Clear();
            textcourse.Clear();
            textname.Focus();
        }
    }
}