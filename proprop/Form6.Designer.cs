namespace proprop
{
    partial class Form6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbMusteriSecim = new System.Windows.Forms.ComboBox();
            this.cmbUrunSecim = new System.Windows.Forms.ComboBox();
            this.btnSepeteEkle = new System.Windows.Forms.Button();
            this.btnSepettenCikar = new System.Windows.Forms.Button();
            this.btnSatisiTamamla = new System.Windows.Forms.Button();
            this.txtUrunAdet = new System.Windows.Forms.TextBox();
            this.mskSatisTarihi = new System.Windows.Forms.MaskedTextBox();
            this.dgvSepet = new System.Windows.Forms.DataGridView();
            this.dgvSatisGecmisi = new System.Windows.Forms.DataGridView();
            this.txtToplamTutar = new System.Windows.Forms.TextBox();
            this.txtCikarAdet = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.userControl11 = new proprop.UserControl1();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisGecmisi)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbMusteriSecim
            // 
            this.cmbMusteriSecim.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbMusteriSecim.FormattingEnabled = true;
            this.cmbMusteriSecim.Location = new System.Drawing.Point(309, 30);
            this.cmbMusteriSecim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbMusteriSecim.Name = "cmbMusteriSecim";
            this.cmbMusteriSecim.Size = new System.Drawing.Size(121, 31);
            this.cmbMusteriSecim.TabIndex = 1;
            // 
            // cmbUrunSecim
            // 
            this.cmbUrunSecim.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbUrunSecim.FormattingEnabled = true;
            this.cmbUrunSecim.Location = new System.Drawing.Point(460, 30);
            this.cmbUrunSecim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbUrunSecim.Name = "cmbUrunSecim";
            this.cmbUrunSecim.Size = new System.Drawing.Size(119, 31);
            this.cmbUrunSecim.TabIndex = 2;
            // 
            // btnSepeteEkle
            // 
            this.btnSepeteEkle.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSepeteEkle.Location = new System.Drawing.Point(659, 95);
            this.btnSepeteEkle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSepeteEkle.Name = "btnSepeteEkle";
            this.btnSepeteEkle.Size = new System.Drawing.Size(100, 50);
            this.btnSepeteEkle.TabIndex = 3;
            this.btnSepeteEkle.Text = "Add to Cart";
            this.btnSepeteEkle.UseVisualStyleBackColor = true;
            this.btnSepeteEkle.Click += new System.EventHandler(this.btnSepeteEkle_Click);
            // 
            // btnSepettenCikar
            // 
            this.btnSepettenCikar.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSepettenCikar.Location = new System.Drawing.Point(813, 95);
            this.btnSepettenCikar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSepettenCikar.Name = "btnSepettenCikar";
            this.btnSepettenCikar.Size = new System.Drawing.Size(100, 50);
            this.btnSepettenCikar.TabIndex = 4;
            this.btnSepettenCikar.Text = "Remove from Cart";
            this.btnSepettenCikar.UseVisualStyleBackColor = true;
            this.btnSepettenCikar.Click += new System.EventHandler(this.btnSepettenCikar_Click);
            // 
            // btnSatisiTamamla
            // 
            this.btnSatisiTamamla.Font = new System.Drawing.Font("Yu Gothic UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSatisiTamamla.Location = new System.Drawing.Point(1216, 32);
            this.btnSatisiTamamla.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSatisiTamamla.Name = "btnSatisiTamamla";
            this.btnSatisiTamamla.Size = new System.Drawing.Size(120, 50);
            this.btnSatisiTamamla.TabIndex = 5;
            this.btnSatisiTamamla.Text = "Complete Purchase";
            this.btnSatisiTamamla.UseVisualStyleBackColor = true;
            this.btnSatisiTamamla.Click += new System.EventHandler(this.btnSatisiTamamla_Click);
            // 
            // txtUrunAdet
            // 
            this.txtUrunAdet.Location = new System.Drawing.Point(659, 38);
            this.txtUrunAdet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUrunAdet.Name = "txtUrunAdet";
            this.txtUrunAdet.Size = new System.Drawing.Size(100, 22);
            this.txtUrunAdet.TabIndex = 6;
            // 
            // mskSatisTarihi
            // 
            this.mskSatisTarihi.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mskSatisTarihi.Location = new System.Drawing.Point(312, 109);
            this.mskSatisTarihi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mskSatisTarihi.Mask = "00/00/0000";
            this.mskSatisTarihi.Name = "mskSatisTarihi";
            this.mskSatisTarihi.Size = new System.Drawing.Size(118, 25);
            this.mskSatisTarihi.TabIndex = 7;
            this.mskSatisTarihi.ValidatingType = typeof(System.DateTime);
            // 
            // dgvSepet
            // 
            this.dgvSepet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSepet.Location = new System.Drawing.Point(311, 191);
            this.dgvSepet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvSepet.Name = "dgvSepet";
            this.dgvSepet.RowHeadersWidth = 51;
            this.dgvSepet.RowTemplate.Height = 24;
            this.dgvSepet.Size = new System.Drawing.Size(1005, 212);
            this.dgvSepet.TabIndex = 8;
            // 
            // dgvSatisGecmisi
            // 
            this.dgvSatisGecmisi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSatisGecmisi.Location = new System.Drawing.Point(312, 453);
            this.dgvSatisGecmisi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvSatisGecmisi.Name = "dgvSatisGecmisi";
            this.dgvSatisGecmisi.RowHeadersWidth = 51;
            this.dgvSatisGecmisi.RowTemplate.Height = 24;
            this.dgvSatisGecmisi.Size = new System.Drawing.Size(1004, 224);
            this.dgvSatisGecmisi.TabIndex = 9;
            // 
            // txtToplamTutar
            // 
            this.txtToplamTutar.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtToplamTutar.Location = new System.Drawing.Point(1038, 46);
            this.txtToplamTutar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtToplamTutar.Name = "txtToplamTutar";
            this.txtToplamTutar.Size = new System.Drawing.Size(139, 25);
            this.txtToplamTutar.TabIndex = 10;
            // 
            // txtCikarAdet
            // 
            this.txtCikarAdet.Location = new System.Drawing.Point(813, 38);
            this.txtCikarAdet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCikarAdet.Name = "txtCikarAdet";
            this.txtCikarAdet.Size = new System.Drawing.Size(100, 22);
            this.txtCikarAdet.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(312, 418);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 23);
            this.label1.TabIndex = 12;
            this.label1.Text = "Sales History";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Yu Gothic UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(312, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 23);
            this.label2.TabIndex = 13;
            this.label2.Text = "Cart";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(653, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 20);
            this.label3.TabIndex = 14;
            this.label3.Text = "Quantity to Add";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(795, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "Quantity to Remove";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(308, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "Date";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(1034, 11);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 20);
            this.label6.TabIndex = 17;
            this.label6.Text = "Total Price";
            // 
            // userControl11
            // 
            this.userControl11.BackColor = System.Drawing.Color.LightGray;
            this.userControl11.Location = new System.Drawing.Point(15, 95);
            this.userControl11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.userControl11.Name = "userControl11";
            this.userControl11.Size = new System.Drawing.Size(265, 468);
            this.userControl11.TabIndex = 0;
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1363, 690);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCikarAdet);
            this.Controls.Add(this.txtToplamTutar);
            this.Controls.Add(this.dgvSatisGecmisi);
            this.Controls.Add(this.dgvSepet);
            this.Controls.Add(this.mskSatisTarihi);
            this.Controls.Add(this.txtUrunAdet);
            this.Controls.Add(this.btnSatisiTamamla);
            this.Controls.Add(this.btnSepettenCikar);
            this.Controls.Add(this.btnSepeteEkle);
            this.Controls.Add(this.cmbUrunSecim);
            this.Controls.Add(this.cmbMusteriSecim);
            this.Controls.Add(this.userControl11);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form6";
            this.Text = "ECOHOME";
            this.Load += new System.EventHandler(this.Form6_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisGecmisi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UserControl1 userControl11;
        private System.Windows.Forms.ComboBox cmbMusteriSecim;
        private System.Windows.Forms.ComboBox cmbUrunSecim;
        private System.Windows.Forms.Button btnSepeteEkle;
        private System.Windows.Forms.Button btnSepettenCikar;
        private System.Windows.Forms.Button btnSatisiTamamla;
        private System.Windows.Forms.TextBox txtUrunAdet;
        private System.Windows.Forms.MaskedTextBox mskSatisTarihi;
        private System.Windows.Forms.DataGridView dgvSepet;
        private System.Windows.Forms.DataGridView dgvSatisGecmisi;
        private System.Windows.Forms.TextBox txtToplamTutar;
        private System.Windows.Forms.TextBox txtCikarAdet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}