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
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            // Yükleme işlemleri
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Uygulamadan çıkış
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e) // Ürün Yönetimi (Form3 varsayımı)
        {
            Form3 yeniForm = new Form3();
            yeniForm.Show();

            // CRITICAL FIX: UserControl'ün içinde bulunduğu Ana Form'u bul ve gizle.
            this.FindForm().Hide();
        }

        private void button2_Click(object sender, EventArgs e) // Müşteri Yönetimi (Form4 varsayımı)
        {
            Form4 yeniForm = new Form4();
            yeniForm.Show();

            // CRITICAL FIX: Ana Form'u gizle.
            this.FindForm().Hide();
        }

        private void button3_Click(object sender, EventArgs e) // Raporlama (Form5 varsayımı)
        {
            Form5 yeniForm = new Form5();
            yeniForm.Show();

            // CRITICAL FIX: Ana Form'u gizle.
            this.FindForm().Hide();
        }

        private void button5_Click(object sender, EventArgs e) // Satış İşlemleri (Form6 varsayımı)
        {
            Form6 yeniForm = new Form6();
            yeniForm.Show();

            // CRITICAL FIX: Ana Form'u gizle.
            this.FindForm().Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // label1 click event'i
        }
    }
}