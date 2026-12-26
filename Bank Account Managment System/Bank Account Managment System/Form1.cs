using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Bank_account_management_ststem
{
    public partial class Form1 : Form
    {
        static string connect =
            @"data source=.\SQLEXPRESS01;Initial Catalog=Accountbanki;integrated security=true";

        public Form1()
        {
            InitializeComponent();
            textAccountID.ReadOnly = true;
            textDatacreated.ReadOnly = true;

            // -= kadib += : si button-ku uusan laba jeer u shaqayn
            Load -= Form1_Load; Load += Form1_Load;
            btnSave.Click -= btnSave_Click; btnSave.Click += btnSave_Click;
            btnUpdate.Click -= btnUpdate_Click; btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click -= btnDelete_Click; btnDelete.Click += btnDelete_Click;
            btnClear.Click -= btnClear_Click; btnClear.Click += btnClear_Click;
            btnTotalcount.Click -= btnTotalcount_Click;
            btnTotalcount.Click += btnTotalcount_Click;
            dataGridView1.CellClick += Grid_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var da = new SqlDataAdapter("select * from Accountsbanki", connect))
                {
                    var table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveRecord("insert into Accountsbanki (Accountname, Deposit) " +
                       "values (@Accountname, @Deposit)", "Waa la kaydiyey.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (textAccountID.Text == "") { MessageBox.Show("Marka hore record dooro."); return; }
            SaveRecord("update Accountsbanki set Accountname = @Accountname, Deposit = @Deposit " +
                       "where AccountID = @AccountID", "Waa la cusboonaysiiyey.");
        }

        private void SaveRecord(string query, string message)
        {
            decimal deposit;
            if (string.IsNullOrWhiteSpace(textAccountname.Text) ||
                !decimal.TryParse(textDeposit.Text, out deposit) || deposit <= 0)
            {
                MessageBox.Show("Geli magaca iyo Deposit ka weyn 0.");
                return;
            }

            Execute(query, message, cmd =>
            {
                cmd.Parameters.AddWithValue("@Accountname", textAccountname.Text.Trim());
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@AccountID", textAccountID.Text);
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (textAccountID.Text == "") { MessageBox.Show("Marka hore record dooro."); return; }
            if (MessageBox.Show("Ma hubtaa?", "Delete", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            Execute("delete from Accountsbanki where AccountID = @AccountID", "Waa la tirtiray.",
                    cmd => cmd.Parameters.AddWithValue("@AccountID", textAccountID.Text));
        }

        private void Execute(string query, string message, Action<SqlCommand> addParameters)
        {
            try
            {
                using (var con = new SqlConnection(connect))
                using (var cmd = new SqlCommand(query, con))
                {
                    addParameters(cmd);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show(message);
                ClearFields();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            if (row.IsNewRow) return;
            textAccountID.Text = row.Cells["AccountID"].Value.ToString();
            textAccountname.Text = row.Cells["Accountname"].Value.ToString();
            textDeposit.Text = row.Cells["Deposit"].Value.ToString();
            textDatacreated.Text = string.Format("{0:yyyy-MM-dd}", row.Cells["DateOfCreateAccount"].Value);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            textAccountID.Clear();
            textAccountname.Clear();
            textDeposit.Clear();
            textDatacreated.Clear();
        }

        private void btnTotalcount_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = new SqlConnection(connect))
                using (var cmd = new SqlCommand("select count(*) from Accountsbanki", con))
                {
                    con.Open();
                    labelTotalaccount.Text = "Total Count: " + cmd.ExecuteScalar();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}