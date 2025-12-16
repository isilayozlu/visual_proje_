using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite; // Necessary for database operations

namespace proprop
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        // SECTION 1: HELPER METHOD (Fills the DataGridView)
        // ------------------------------------------------------------------

        /// <summary>
        /// Fetches all data from the Customers table and loads it into the DataGridView.
        /// </summary>
        private void ListCustomersInGrid()
        {
            string dbPath = "admin.db";
            // Columns: id, adsoyad (Full Name), telefon (Phone), adres (Address)
            string query = "SELECT id, adsoyad, telefon, adres FROM Customers ORDER BY adsoyad";

            DataTable customerTable = new DataTable();

            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                try
                {
                    connection.Open();
                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, connection))
                    {
                        da.Fill(customerTable);
                    }

                    dgvMusteriListesi.DataSource = customerTable;

                    // DataGridView'i bulunduğu alana tam olarak sığdırmak için ayar
                    dgvMusteriListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Setting Column Headers to English
                    if (dgvMusteriListesi.Columns.Contains("adsoyad"))
                        dgvMusteriListesi.Columns["adsoyad"].HeaderText = "Full Name";

                    if (dgvMusteriListesi.Columns.Contains("telefon"))
                        dgvMusteriListesi.Columns["telefon"].HeaderText = "Phone";

                    if (dgvMusteriListesi.Columns.Contains("adres"))
                        dgvMusteriListesi.Columns["adres"].HeaderText = "Address";

                    if (dgvMusteriListesi.Columns.Contains("id"))
                        dgvMusteriListesi.Columns["id"].Visible = false; // Keep ID column hidden
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading customers: " + ex.Message, "Database Error");
                }
            }
        }

        // ------------------------------------------------------------------
        // SECTION 2: EVENT METHODS (Form Load and Button Click)
        // ------------------------------------------------------------------

        private void Form4_Load(object sender, EventArgs e)
        {
            // Fills the DataGridView when the form opens
            ListCustomersInGrid();
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            // Getting input fields
            string fullName = txtAdSoyad.Text.Trim();
            string phone = txtTelefon.Text.Trim();
            string address = txtAdres.Text.Trim();

            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Please fill the Full Name field.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dbPath = "admin.db";
            string query = "INSERT INTO Customers (adsoyad, telefon, adres) VALUES (@adsoyad, @phone, @address)";

            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@adsoyad", fullName);
                        command.Parameters.AddWithValue("@phone", phone);
                        command.Parameters.AddWithValue("@address", address);

                        command.ExecuteNonQuery();
                        MessageBox.Show($"{fullName} successfully saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Clear input fields
                        txtAdSoyad.Clear();
                        txtTelefon.Clear();
                        txtAdres.Clear();

                        // Update the DataGridView to immediately show the new customer
                        ListCustomersInGrid();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while adding the customer: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ------------------------------------------------------------------
        // SECTION 3: UNUSED EVENT METHODS FROM DESIGNER (Do not modify)
        // ------------------------------------------------------------------

        // These methods are generated by Form4.Designer.cs. They can remain empty.
        private void label5_Click(object sender, EventArgs e)
        { }

        private void dgvMusteriListesi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        { }
    }
}