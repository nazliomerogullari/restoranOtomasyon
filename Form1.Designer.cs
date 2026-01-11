namespace RestoranSistemi
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Kategoriler = new System.Windows.Forms.Button();
            this.Ürünler = new System.Windows.Forms.Button();
            this.Masalar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Kategoriler
            // 
            this.Kategoriler.Location = new System.Drawing.Point(-1, -3);
            this.Kategoriler.Name = "Kategoriler";
            this.Kategoriler.Size = new System.Drawing.Size(281, 66);
            this.Kategoriler.TabIndex = 1;
            this.Kategoriler.Text = "Kategoriler";
            this.Kategoriler.UseVisualStyleBackColor = true;
            this.Kategoriler.Click += new System.EventHandler(this.Kategoriler_Click);
            // 
            // Ürünler
            // 
            this.Ürünler.Location = new System.Drawing.Point(277, -2);
            this.Ürünler.Name = "Ürünler";
            this.Ürünler.Size = new System.Drawing.Size(275, 65);
            this.Ürünler.TabIndex = 2;
            this.Ürünler.Text = "Ürünler";
            this.Ürünler.UseVisualStyleBackColor = true;
            this.Ürünler.Click += new System.EventHandler(this.Ürünler_Click);
            // 
            // Masalar
            // 
            this.Masalar.Location = new System.Drawing.Point(545, -3);
            this.Masalar.Name = "Masalar";
            this.Masalar.Size = new System.Drawing.Size(289, 63);
            this.Masalar.TabIndex = 3;
            this.Masalar.Text = "Masalar";
            this.Masalar.UseVisualStyleBackColor = true;
            this.Masalar.Click += new System.EventHandler(this.Masalar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(831, 569);
            this.Controls.Add(this.Masalar);
            this.Controls.Add(this.Ürünler);
            this.Controls.Add(this.Kategoriler);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Kategoriler;
        private System.Windows.Forms.Button Ürünler;
        private System.Windows.Forms.Button Masalar;
    }
}

