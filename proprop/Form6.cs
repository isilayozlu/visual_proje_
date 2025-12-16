using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Data.SQLite;

namespace proprop
{
    public partial class Form6 : Form
    {
        // Global DataTable: Temporarily holds the cart contents
        private DataTable cartTable = new DataTable();
        private string dbPath = "admin.db"; // Database file path

        public Form6()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        // SECTION 1: HELPER METHODS (Loading, Calculation, Error Check)
        // ------------------------------------------------------------------

        // Fills the Customer ComboBox
        private void LoadCustomers()
        {
            string query = "SELECT id, adsoyad FROM customers ORDER BY adsoyad";

            cmbMusteriSecim.DataSource = null;
            cmbMusteriSecim.Items.Clear();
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
                    if (customerTable.Rows.Count > 0)
                    {
                        cmbMusteriSecim.DataSource = customerTable;
                        cmbMusteriSecim.DisplayMember = "adsoyad";
                        cmbMusteriSecim.ValueMember = "id";
                        cmbMusteriSecim.SelectedIndex = -1; // Empty start selection
                    }
                    else
                    {
                        MessageBox.Show("No customers found in the database.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"CRITICAL ERROR! Could not load customers. Detail: {ex.Message}", "Database Access Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Fills the Product ComboBox
        private void LoadProducts()
        {
            string query = "SELECT id, ad, birimfiyat, stokmiktari FROM products ORDER BY ad";

            cmbUrunSecim.DataSource = null;
            cmbUrunSecim.Items.Clear();
            DataTable productTable = new DataTable();

            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                try
                {
                    connection.Open();
                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, connection))
                    {
                        da.Fill(productTable);
                    }
                    if (productTable.Rows.Count > 0)
                    {
                        cmbUrunSecim.DataSource = productTable;
                        cmbUrunSecim.DisplayMember = "ad";
                        cmbUrunSecim.ValueMember = "id";
                        cmbUrunSecim.SelectedIndex = -1; // Empty start selection
                    }
                    else
                    {
                        MessageBox.Show("No product records found in the product database.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"CRITICAL ERROR! Could not load products. Detail: {ex.Message}", "Database Access Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitializeCartGrid()
        {
            // Define the structure of the Cart DataTable
            cartTable.Columns.Clear();
            cartTable.Columns.Add("ProductID", typeof(int));
            cartTable.Columns.Add("ProductName", typeof(string));
            cartTable.Columns.Add("Quantity", typeof(int));
            cartTable.Columns.Add("Price", typeof(decimal));
            cartTable.Columns.Add("Subtotal", typeof(decimal)); // Alt toplam

            dgvSepet.DataSource = cartTable;

            // *** YENİ EK: Sepet DataGridView'ini sığdır (Fill) ***
            dgvSepet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // ********************************************************

            // Set English headers for the Cart Grid
            if (dgvSepet.Columns.Contains("ProductName"))
                dgvSepet.Columns["ProductName"].HeaderText = "Product Name";
            if (dgvSepet.Columns.Contains("Quantity"))
                dgvSepet.Columns["Quantity"].HeaderText = "Quantity";
            if (dgvSepet.Columns.Contains("Price"))
                dgvSepet.Columns["Price"].HeaderText = "Unit Price";
            if (dgvSepet.Columns.Contains("Subtotal"))
                dgvSepet.Columns["Subtotal"].HeaderText = "Subtotal";


            dgvSepet.Columns["ProductID"].Visible = false;
            dgvSepet.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
            dgvSepet.Columns["Price"].DefaultCellStyle.Format = "C2";

            LoadSalesHistory();
        }

        private void UpdateTotal()
        {
            // Calculates the total amount
            decimal totalAmount = cartTable.AsEnumerable()
                .Sum(row => row.Field<decimal>("Subtotal"));

            // Updates the total amount display (C2 = Currency format)
            txtToplamTutar.Text = totalAmount.ToString("C2");
        }

        // SIMPLIFIED LoadSalesHistory: Shows only Summary
        private void LoadSalesHistory()
        {
            // Simplified query to fetch summary info from sales and customers tables
            string query = @"
                SELECT 
                    s.id AS SaleID, 
                    c.adsoyad AS Customer, 
                    s.satistarihi AS Date, 
                    s.toplamtutar AS 'Total Amount'
                FROM satislar s
                JOIN customers c ON s.musteriid = c.id
                ORDER BY s.satistarihi DESC";

            DataTable salesHistoryTable = new DataTable();

            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                try
                {
                    connection.Open();
                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, connection))
                    {
                        da.Fill(salesHistoryTable);
                    }
                    dgvSatisGecmisi.DataSource = salesHistoryTable;

                    // *** YENİ EK: Satış Geçmişi DataGridView'ini sığdır (Fill) ***
                    dgvSatisGecmisi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    // ********************************************************

                    // Set English headers for Sales History Grid
                    if (dgvSatisGecmisi.Columns.Contains("Customer"))
                        dgvSatisGecmisi.Columns["Customer"].HeaderText = "Customer";
                    if (dgvSatisGecmisi.Columns.Contains("Date"))
                        dgvSatisGecmisi.Columns["Date"].HeaderText = "Date";
                    if (dgvSatisGecmisi.Columns.Contains("Total Amount"))
                        dgvSatisGecmisi.Columns["Total Amount"].HeaderText = "Total Amount";

                    dgvSatisGecmisi.Columns["Total Amount"].DefaultCellStyle.Format = "C2";
                    dgvSatisGecmisi.Columns["SaleID"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading sales history: " + ex.Message, "Database Error");
                }
            }
        }


        // ------------------------------------------------------------------
        // SECTION 2: EVENT HANDLERS (Form Load and Button Clicks)
        // ------------------------------------------------------------------

        private void Form6_Load(object sender, EventArgs e)
        {
            InitializeCartGrid();
            LoadCustomers();
            LoadProducts();

            // 1. Get today's date
            DateTime today = DateTime.Today;

            // 2. Convert the date to a format compatible with the MaskedTextBox's mask
            // "dd/MM/yyyy" format (e.g., 11/12/2025) matches the MaskedTextBox mask.
            string dateString = today.ToString("dd/MM/yyyy");

            // 3. Assign to the MaskedTextBox's Text property
            mskSatisTarihi.Text = dateString;
            UpdateTotal();
        }

        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            // Control 1: Are selections made and is quantity valid? (using txtUrunAdet)
            if (cmbUrunSecim.SelectedValue == null || cmbMusteriSecim.SelectedValue == null || !int.TryParse(txtUrunAdet.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please select a valid customer, product, and enter a quantity greater than 0.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve selected product information
            DataRowView selectedRowView = cmbUrunSecim.SelectedItem as DataRowView;
            if (selectedRowView == null)
            {
                MessageBox.Show("Product selection could not be made. Please select a product from the list.", "Error");
                return;
            }

            DataRow selectedRow = selectedRowView.Row;

            // FIX 1: Retrieve ID (long -> int)
            long productId_long = selectedRow.Field<long>("id");
            int productId = (int)productId_long;

            // FIX 2: Retrieve UNIT PRICE (Double -> Decimal)
            // SQLite often returns REAL/Double for decimal/numeric types
            double unitPrice_double = selectedRow.Field<double>("birimfiyat");
            decimal unitPrice = (decimal)unitPrice_double;

            string productName = selectedRow.Field<string>("ad");

            // FIX 3: Retrieve STOCK QUANTITY (Long -> Int)
            long currentStock_long = selectedRow.Field<long>("stokmiktari");
            int currentStock = (int)currentStock_long;

            // STOCK CHECK
            if (quantity > currentStock)
            {
                MessageBox.Show($"Insufficient stock! Current stock for '{productName}' is: {currentStock} units.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // Update in cart or add new item
            DataRow existingRow = cartTable.AsEnumerable()
                .FirstOrDefault(r => r.Field<int>("ProductID") == productId);

            if (existingRow != null)
            {
                int oldQuantity = existingRow.Field<int>("Quantity");
                int newQuantity = oldQuantity + quantity;

                if (newQuantity > currentStock)
                {
                    MessageBox.Show($"Total quantity in cart ({newQuantity}) cannot exceed stock ({currentStock}).", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                existingRow.SetField("Quantity", newQuantity);
                existingRow.SetField("Subtotal", newQuantity * unitPrice);
            }
            else
            {
                // Add new row
                cartTable.Rows.Add(productId, productName, quantity, unitPrice, quantity * unitPrice);
            }

            txtUrunAdet.Clear();
            UpdateTotal();
        }

        // UPDATED METHOD: Remove quantity from cart (uses txtCikarAdet)
        private void btnSepettenCikar_Click(object sender, EventArgs e)
        {
            // 1. Validation: Product selection (cmbUrunSecim) and removal quantity (txtCikarAdet) check
            if (cmbUrunSecim.SelectedValue == null)
            {
                MessageBox.Show("Please select the product you want to remove from the list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // USE NEW TEXTBOX: txtCikarAdet
            if (!int.TryParse(txtCikarAdet.Text, out int removeQuantity) || removeQuantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity (greater than 0) to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView selectedRowView = cmbUrunSecim.SelectedItem as DataRowView;
            if (selectedRowView == null) return;

            DataRow selectedProductRow = selectedRowView.Row;
            long productId_long = selectedProductRow.Field<long>("id");
            int productId = (int)productId_long;
            string productName = selectedProductRow.Field<string>("ad");

            // Find the product in the cart
            DataRow rowToUpdate = cartTable.AsEnumerable()
                .FirstOrDefault(r => r.Field<int>("ProductID") == productId);

            // 2. Check if product is in cart
            if (rowToUpdate == null)
            {
                MessageBox.Show($"'{productName}' is not found in the cart.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCikarAdet.Clear();
                return;
            }

            // 3. Removal Process
            int currentQuantity = rowToUpdate.Field<int>("Quantity");
            decimal unitPrice = rowToUpdate.Field<decimal>("Price");

            // Overselling check
            if (removeQuantity > currentQuantity)
            {
                MessageBox.Show($"The cart only contains {currentQuantity} units of {productName}. Cannot remove {removeQuantity} units.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCikarAdet.Clear();
                return;
            }

            if (removeQuantity == currentQuantity)
            {
                // Remove the row if all quantity is being removed
                cartTable.Rows.Remove(rowToUpdate);
            }
            else
            {
                // Perform partial removal
                int newQuantity = currentQuantity - removeQuantity;
                rowToUpdate.SetField("Quantity", newQuantity);
                rowToUpdate.SetField("Subtotal", newQuantity * unitPrice);
            }

            txtCikarAdet.Clear();
            UpdateTotal();
        }

        private void btnSatisiTamamla_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0 || cmbMusteriSecim.SelectedValue == null)
            {
                MessageBox.Show("Cart is empty or customer not selected.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = Convert.ToInt32(cmbMusteriSecim.SelectedValue);
            int userId = 1; // Assuming a default UserID
            string saleDate = mskSatisTarihi.Text;
            decimal totalAmount = cartTable.AsEnumerable().Sum(row => row.Field<decimal>("Subtotal"));

            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                connection.Open();
                SQLiteTransaction transaction = connection.BeginTransaction(); // Start Transaction

                try
                {
                    // 1. SAVE SALE SUMMARY and get its ID
                    string saleQuery = "INSERT INTO satislar (musteriid, kullaniciid, satistarihi, toplamtutar) VALUES (@mid, @uid, @date, @total); SELECT last_insert_rowid();";
                    long saleId;
                    using (SQLiteCommand cmd = new SQLiteCommand(saleQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@mid", customerId);
                        cmd.Parameters.AddWithValue("@uid", userId);
                        cmd.Parameters.AddWithValue("@date", saleDate);
                        cmd.Parameters.AddWithValue("@total", totalAmount);
                        saleId = (long)cmd.ExecuteScalar();
                    }

                    // 2. DEDUCT STOCK and SAVE SALE DETAILS
                    string stockDeductionQuery = "UPDATE products SET stokmiktari = stokmiktari - @quantity WHERE id = @productid";
                    string detailInsertionQuery = "INSERT INTO satisdetaylari (satisid, urunid, adet, birimfiyat) VALUES (@sid, @pid, @quantity, @price)";

                    foreach (DataRow row in cartTable.Rows)
                    {
                        int productId = row.Field<int>("ProductID");
                        int quantity = row.Field<int>("Quantity");
                        decimal price = row.Field<decimal>("Price");

                        // Stock Deduction
                        using (SQLiteCommand cmd = new SQLiteCommand(stockDeductionQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@quantity", quantity);
                            cmd.Parameters.AddWithValue("@productid", productId);
                            cmd.ExecuteNonQuery();
                        }

                        // Save Sale Details
                        using (SQLiteCommand cmd = new SQLiteCommand(detailInsertionQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@sid", saleId);
                            cmd.Parameters.AddWithValue("@pid", productId);
                            cmd.Parameters.AddWithValue("@quantity", quantity);
                            // Safe conversion from Decimal to Double (for SQLite REAL type)
                            cmd.Parameters.AddWithValue("@price", (double)price);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit(); // Commit all changes if successful
                    MessageBox.Show("Sale completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 3. CLEANUP AND REFRESH
                    cartTable.Clear();
                    UpdateTotal();
                    LoadProducts();       // Refresh products (to show updated stock)
                    LoadSalesHistory();   // Refresh sales history grid
                }
                catch (Exception ex)
                {
                    transaction.Rollback(); // Rollback if any error occurred
                    MessageBox.Show("An error occurred during the sale process: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}