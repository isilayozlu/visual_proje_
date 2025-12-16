using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace proprop
{
    public partial class Form3 : Form
    {
        // --- Ürünleri DataGridView'da Listeleyen Ana Metot ---
        private void UrunleriListele()
        {
            string dbYolu = "admin.db";
            // Veritabanındaki sütun adları: id, ad, birimfiyat, stokmiktari
            string sorgu = "SELECT id, ad, birimfiyat, stokmiktari FROM products";
            DataTable urunTablosu = new DataTable();

            using (SQLiteConnection baglanti = new SQLiteConnection($"Data Source={dbYolu};Version=3;"))
            {
                try
                {
                    baglanti.Open();
                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(sorgu, baglanti))
                    {
                        da.Fill(urunTablosu);
                    }
                    dgvUrunler.DataSource = urunTablosu;

                    // ***********************************************
                    // DataGridView Sütun Başlıklarını İngilizce Yapma
                    // ***********************************************

                    if (dgvUrunler.Columns.Count > 0)
                    {
                        // Sütun başlıkları
                        if (dgvUrunler.Columns.Contains("id"))
                            dgvUrunler.Columns["id"].HeaderText = "ID";
                        if (dgvUrunler.Columns.Contains("ad"))
                            dgvUrunler.Columns["ad"].HeaderText = "Product Name";
                        if (dgvUrunler.Columns.Contains("birimfiyat"))
                            dgvUrunler.Columns["birimfiyat"].HeaderText = "Unit Price";
                        if (dgvUrunler.Columns.Contains("stokmiktari"))
                            dgvUrunler.Columns["stokmiktari"].HeaderText = "Stock Quantity";

                        // ✨ DataGridView'ı tam dolduracak şekilde boyutlandırıldı
                        dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error listing products: " + ex.Message, "Database Error");
                }
            }
        }
        private int GetCurrentStock(string urunAdi)
        {
            string dbYolu = "admin.db";
            string sorgu = "SELECT stokmiktari FROM products WHERE ad = @urunAd";
            int mevcutStok = 0;

            using (SQLiteConnection baglanti = new SQLiteConnection($"Data Source={dbYolu};Version=3;"))
            {
                try
                {
                    baglanti.Open();
                    using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@urunAd", urunAdi);
                        object result = komut.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            mevcutStok = Convert.ToInt32(result);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while checking current stock: " + ex.Message, "Error");
                    return -1;
                }
            }
            return mevcutStok;
        }

        // --- ComboBox'ı Ürün Adlarıyla Dolduran Metot ---
        private void ComboBoxUrunleriDoldur()
        {
            string dbYolu = "admin.db";
            string sorgu = "SELECT DISTINCT ad FROM products";

            cmbUrunSec.Items.Clear();

            using (SQLiteConnection baglanti = new SQLiteConnection($"Data Source={dbYolu};Version=3;"))
            {
                try
                {
                    baglanti.Open();
                    using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                    {
                        using (SQLiteDataReader reader = komut.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbUrunSec.Items.Add(reader["ad"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error listing product names: " + ex.Message);
                }
            }
            if (cmbUrunSec.Items.Count > 0)
            {
                cmbUrunSec.SelectedIndex = 0;
            }
        }

        // --- Stok Güncelleme İşlemini Yapan Ana Metot ---
        private void StokGuncelle(string urunAdi, int miktar, string islemTipi)
        {
            string dbYolu = "admin.db";
            string sorgu = $"UPDATE products SET stokmiktari = stokmiktari {islemTipi} @miktar WHERE ad = @urunAd";

            using (SQLiteConnection baglanti = new SQLiteConnection($"Data Source={dbYolu};Version=3;"))
            {
                try
                {
                    baglanti.Open();
                    using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@miktar", miktar);
                        komut.Parameters.AddWithValue("@urunAd", urunAdi);

                        int etkilenenSatir = komut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show($"Stock of product {urunAdi} updated successfully.", "Success");
                            UrunleriListele(); // DataGridView'ı yenile
                        }
                        else
                        {
                            MessageBox.Show("Product not found or operation could not be performed.", "Error");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while updating stock: " + ex.Message, "Database Error");
                }
            }
        }

        // --- Giriş Kontrolü Yapan Yardımcı Metot ---
        private bool GirdiDogrula(out string urunAd, out int miktar)
        {
            urunAd = "";
            miktar = 0;

            if (cmbUrunSec.SelectedItem == null)
            {
                MessageBox.Show("Please select a product from the list first.", "Warning");
                return false;
            }
            urunAd = cmbUrunSec.SelectedItem.ToString();

            if (!int.TryParse(txtAdet.Text, out miktar) || miktar <= 0)
            {
                MessageBox.Show("Please enter a valid and positive quantity.", "Warning");
                return false;
            }
            return true;
        }
        public Form3()
        {
            InitializeComponent();
        }


        private void txtAdet_TextChanged(object sender, EventArgs e)
        {

        }

        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Hoş geldin mesajı kodunuz varsa burasıdır.
            // ...

            // Form açıldığında listeleri doldur
            ComboBoxUrunleriDoldur();
            UrunleriListele();
        }

        private void btnStokEkle_Click(object sender, EventArgs e)
        {
            if (GirdiDogrula(out string urunAdi, out int miktar))
            {
                StokGuncelle(urunAdi, miktar, "+"); // İşlem tipi: Ekleme
            }
        }

        private void btnStokCikar_Click(object sender, EventArgs e)
        {
            // 1. Girdi doğrulamasını yap (urunAdi ve miktar değişkenlerini burada tanımlar)
            if (GirdiDogrula(out string urunAdi, out int miktar))
            {
                // 2. Mevcut stoğu veritabanından çekmek için yeni metodu çağır
                int mevcutStok = GetCurrentStock(urunAdi);

                if (mevcutStok == -1)
                {
                    return; // Hata oluştuysa veya ürün bulunamadıysa durdur
                }

                // 3. KRİTİK KONTROL: İstenen miktar mevcut stoktan büyük mü?
                if (miktar > mevcutStok)
                {
                    MessageBox.Show($"Insufficient stock! Current stock for '{urunAdi}': {mevcutStok} units. You cannot deduct {miktar} units.",
                                    "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return; // İşlemi durdur
                }

                // 4. Stok yeterliyse işlemi gerçekleştir
                StokGuncelle(urunAdi, miktar, "-");
            }
        }

        private void userControl11_Load_1(object sender, EventArgs e)
        {

        }


    }
}