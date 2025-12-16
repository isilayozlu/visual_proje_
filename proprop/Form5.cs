using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace proprop
{
    public partial class Form5 : Form
    {
        private string dbPath = "admin.db"; // Database file path

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBitis.Format = DateTimePickerFormat.Short;

            // Set default date range to last 7 days
            dtpBitis.Value = DateTime.Today;
            dtpBaslangic.Value = DateTime.Today.AddDays(-7);

            // Initialize display labels
            lblToplamCiro.Text = " 0 ₺";
            lblGunlukCiro.Text = " 0 ₺";
            lblAylikCiro.Text = " 0 ₺";

            // "Seçilen Aralık Toplamı" -> İngilizce çeviri
            lblSecilenAralikToplam.Text = "Selected Range Total: 0 ₺";

            LoadRevenueInformation();
        }

        private void btnRaporla_Click_1(object sender, EventArgs e)
        {
            DateTime start = dtpBaslangic.Value.Date;
            DateTime end = dtpBitis.Value.Date;

            ListSalesInGrid(start, end);
            CalculateSelectedRangeTotal(start, end);
            LoadRevenueInformation();
        }


        private void btnTemizle_Click_1(object sender, EventArgs e)
        {
            // Clear the DataGridView
            dgvSatislar.DataSource = null;

            // Reset date pickers
            dtpBitis.Value = DateTime.Today;
            dtpBaslangic.Value = DateTime.Today.AddDays(-7);

            // "Seçilen Aralık Toplamı" -> İngilizce çeviri
            lblSecilenAralikToplam.Text = "Selected Range Total: 0 ₺";

            // Reload overall stats
            LoadRevenueInformation();
        }

        /// <summary>
        /// Lists sales in the DataGridView for the selected date range.
        /// </summary>
        private void ListSalesInGrid(DateTime startDate, DateTime endDate)
        {
            // DETAYLI RAPOR SORGUSU (satisdetaylari temel alınır)
            string query = @"
                SELECT 
                    sd.satisid AS SaleID, 
                    c.adsoyad AS Customer, 
                    s.satistarihi AS Date, 
                    p.ad AS ProductName,       
                    sd.adet AS Quantity,       
                    sd.birimfiyat AS UnitPrice,  
                    s.toplamtutar AS 'Total Amount' 
                FROM satisdetaylari sd
                JOIN satislar s ON sd.satisid = s.id 
                JOIN customers c ON s.musteriid = c.id   
                JOIN products p ON sd.urunid = p.id      
                WHERE 
                substr(s.satistarihi, 7, 4) || '-' ||
                substr(s.satistarihi, 4, 2) || '-' ||
                substr(s.satistarihi, 1, 2)
                BETWEEN @start AND @end
                ORDER BY s.satistarihi DESC, sd.satisid DESC;
            ";

            DataTable salesTable = new DataTable();

            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                try
                {
                    connection.Open();

                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, connection))
                    {
                        // Pass dates in YYYY-MM-DD format for SQLite comparison
                        da.SelectCommand.Parameters.AddWithValue("@start", startDate.ToString("yyyy-MM-dd"));
                        da.SelectCommand.Parameters.AddWithValue("@end", endDate.ToString("yyyy-MM-dd"));
                        da.Fill(salesTable);
                    }

                    dgvSatislar.DataSource = salesTable;

                    // DataGridView'i bulunduğu alana tam sığdırmak için
                    dgvSatislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // *** DETAYLI SÜTUN BAŞLIKLARI (İNGİLİZCE) ***
                    if (dgvSatislar.Columns.Contains("Customer"))
                        dgvSatislar.Columns["Customer"].HeaderText = "Customer Name";

                    if (dgvSatislar.Columns.Contains("Date"))
                        dgvSatislar.Columns["Date"].HeaderText = "Sale Date";

                    if (dgvSatislar.Columns.Contains("ProductName"))
                        dgvSatislar.Columns["ProductName"].HeaderText = "Product Name";

                    if (dgvSatislar.Columns.Contains("Quantity"))
                        dgvSatislar.Columns["Quantity"].HeaderText = "Quantity";

                    if (dgvSatislar.Columns.Contains("UnitPrice"))
                    {
                        dgvSatislar.Columns["UnitPrice"].HeaderText = "Unit Price (₺)";
                        dgvSatislar.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                    }

                    if (dgvSatislar.Columns.Contains("Total Amount"))
                    {
                        dgvSatislar.Columns["Total Amount"].HeaderText = "Total Sale Amount";
                        dgvSatislar.Columns["Total Amount"].DefaultCellStyle.Format = "C2";
                    }

                    if (dgvSatislar.Columns.Contains("SaleID"))
                        dgvSatislar.Columns["SaleID"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while listing sales: " + ex.Message, "Database Error");
                }
            }
        }

        /// <summary>
        /// Calculates and displays the total revenue for the selected date range.
        /// </summary>
        private void CalculateSelectedRangeTotal(DateTime startDate, DateTime endDate)
        {
            string query = @"
                SELECT IFNULL(SUM(toplamtutar),0)
                FROM satislar
                WHERE 
                substr(satistarihi, 7, 4) || '-' ||
                substr(satistarihi, 4, 2) || '-' ||
                substr(satistarihi, 1, 2)
                BETWEEN @start AND @end;
            ";

            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                try
                {
                    connection.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@start", startDate.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@end", endDate.ToString("yyyy-MM-dd"));

                        decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
                        // Sonuç etiketi İngilizce
                        lblSecilenAralikToplam.Text = $"Selected Range Total: {total:N2} ₺";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while calculating total for the selected range: " + ex.Message, "Database Error");
                }
            }
        }

        /// <summary>
        /// Loads and displays overall revenue metrics (Total, Daily, Monthly).
        /// </summary>
        private void LoadRevenueInformation()
        {
            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                try
                {
                    connection.Open();

                    // Expression to convert 'satistarihi' (DD.MM.YYYY ...) to ISO format YYYY-MM-DD
                    string isoDate = "substr(satistarihi, 7, 4) || '-' || substr(satistarihi, 4, 2) || '-' || substr(satistarihi, 1, 2)";

                    // 1) Total Revenue
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "SELECT IFNULL(SUM(toplamtutar),0) FROM satislar;", connection))
                    {
                        decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
                        lblToplamCiro.Text = $"{total:N2} ₺";
                    }

                    // 2) Daily Revenue (Compare ISO date with current date)
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        $"SELECT IFNULL(SUM(toplamtutar),0) FROM satislar WHERE date({isoDate}) = date('now','localtime');",
                        connection))
                    {
                        decimal daily = Convert.ToDecimal(cmd.ExecuteScalar());
                        lblGunlukCiro.Text = $"{daily:N2} ₺";
                    }

                    // 3) Monthly Revenue (Compare YYYY-MM part of ISO date with current month)
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        $"SELECT IFNULL(SUM(toplamtutar),0) FROM satislar WHERE substr({isoDate},1,7) = strftime('%Y-%m','now','localtime');",
                        connection))
                    {
                        decimal monthly = Convert.ToDecimal(cmd.ExecuteScalar());
                        lblAylikCiro.Text = $"{monthly:N2} ₺";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading revenue information: " + ex.Message, "Database Error");
                }
            }
        }

        // Unused event handlers (can be kept as is)
        private void lblToplamCiro_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    }
}