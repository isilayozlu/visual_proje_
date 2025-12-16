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
using System.IO;

namespace proprop
{
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Giriş Değerlerini Al
            string kullaniciAdi = textBox1.Text.Trim();
            string parola = textBox2.Text;

            // DB Dosya Yolu: admin.db olarak güncelledik
            string dbYolu = "admin.db";

            // Dosya Var Mı Kontrolü
            if (!File.Exists(dbYolu))
            {
                MessageBox.Show("Veritabanı dosyası ('admin.db') bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. SQL Sorgusu
            string sorgu = "SELECT COUNT(*) FROM admin WHERE username = @user AND password = @pass";

            // 3. Veritabanı Bağlantısı ve Kontrol
            using (SQLiteConnection baglanti = new SQLiteConnection($"Data Source={dbYolu};Version=3;"))
            {
                try
                {
                    baglanti.Open();

                    using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                    {
                        // Parametreleri Ekle
                        komut.Parameters.AddWithValue("@user", kullaniciAdi);
                        komut.Parameters.AddWithValue("@pass", parola);

                        int kayitSayisi = Convert.ToInt32(komut.ExecuteScalar());

                        if (kayitSayisi > 0)
                        {
                            // ***** GİRİŞ BAŞARILI OLDUĞUNDA *****
                            MessageBox.Show("Login Successful! You are being redirected to the Administration Panel.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 1. Form 2 nesnesini oluştur
                            Form2 yonetimFormu = new Form2();

                            // 2. Form 2'yi göster
                            yonetimFormu.Show();

                            // 3. Mevcut Form 1'i gizle (veya kapatmak için this.Close() kullanabilirsiniz)
                            this.Hide();
                        }
                        else
                        {
                            // Giriş Başarısız
                            MessageBox.Show("Incorrect Username or Password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_2(object sender, EventArgs e)
        {

        }
    }
}
