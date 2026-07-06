namespace KafeStokTakip
{
    partial class FrmPersonelPanel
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
            cmbUrun = new ComboBox();
            nudAdet = new NumericUpDown();
            btnSepeteEkle = new Button();
            dgvSepet = new DataGridView();
            btnSiparisiKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSepet).BeginInit();
            SuspendLayout();
            // 
            // cmbUrun
            // 
            cmbUrun.FormattingEnabled = true;
            cmbUrun.Location = new Point(12, 12);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(151, 28);
            cmbUrun.TabIndex = 0;
            cmbUrun.Text = "Ürün";
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(249, 13);
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(150, 27);
            nudAdet.TabIndex = 1;
            // 
            // btnSepeteEkle
            // 
            btnSepeteEkle.Location = new Point(12, 65);
            btnSepeteEkle.Name = "btnSepeteEkle";
            btnSepeteEkle.Size = new Size(94, 29);
            btnSepeteEkle.TabIndex = 2;
            btnSepeteEkle.Text = "Sepete Ekle";
            btnSepeteEkle.UseVisualStyleBackColor = true;
            btnSepeteEkle.Click += btnSepeteEkle_Click;
            // 
            // dgvSepet
            // 
            dgvSepet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSepet.Location = new Point(144, 65);
            dgvSepet.Name = "dgvSepet";
            dgvSepet.RowHeadersWidth = 51;
            dgvSepet.Size = new Size(300, 188);
            dgvSepet.TabIndex = 3;
            // 
            // btnSiparisiKaydet
            // 
            btnSiparisiKaydet.Location = new Point(12, 138);
            btnSiparisiKaydet.Name = "btnSiparisiKaydet";
            btnSiparisiKaydet.Size = new Size(94, 29);
            btnSiparisiKaydet.TabIndex = 4;
            btnSiparisiKaydet.Text = "Kaydet";
            btnSiparisiKaydet.UseVisualStyleBackColor = true;
            btnSiparisiKaydet.Click += btnSiparisiKaydet_Click;
            // 
            // FrmPersonelPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSiparisiKaydet);
            Controls.Add(dgvSepet);
            Controls.Add(btnSepeteEkle);
            Controls.Add(nudAdet);
            Controls.Add(cmbUrun);
            Name = "FrmPersonelPanel";
            Text = "FrmPersonelPanel";
            Load += FrmPersonelPanel_Load;
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSepet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbUrun;
        private NumericUpDown nudAdet;
        private Button btnSepeteEkle;
        private DataGridView dgvSepet;
        private Button btnSiparisiKaydet;
    }
}