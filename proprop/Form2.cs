using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proprop
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Form3'ün yeni bir örneğini oluştur
            Form3 yeniForm = new Form3();

            // 2. Form3'ü ekranda göster
            yeniForm.Show();

            // 3. Mevcut formu (bu kodun çalıştığı formu) gizle
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Form3'ün yeni bir örneğini oluştur
            Form4 yeniForm = new Form4();

            // 2. Form3'ü ekranda göster
            yeniForm.Show();

            // 3. Mevcut formu (bu kodun çalıştığı formu) gizle
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Form3'ün yeni bir örneğini oluştur
            Form5 yeniForm = new Form5();

            // 2. Form3'ü ekranda göster
            yeniForm.Show();

            // 3. Mevcut formu (bu kodun çalıştığı formu) gizle
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // 1. Form3'ün yeni bir örneğini oluştur
            Form yeniForm = new Form6();

            // 2. Form3'ü ekranda göster
            yeniForm.Show();

            // 3. Mevcut formu (bu kodun çalıştığı formu) gizle
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
