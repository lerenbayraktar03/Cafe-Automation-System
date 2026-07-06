namespace KafeStokTakip
{
    partial class FrmAdminPanel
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
            dgvStoklar = new DataGridView();
            dgvSatıslar = new DataGridView();
            dgvKritikStok = new DataGridView();
            btnHammaddeYonetimi = new Button();
            btnRecete = new Button();
            btnRapor = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStoklar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSatıslar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKritikStok).BeginInit();
            SuspendLayout();
            // 
            // dgvStoklar
            // 
            dgvStoklar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStoklar.Location = new Point(12, 42);
            dgvStoklar.Name = "dgvStoklar";
            dgvStoklar.RowHeadersWidth = 51;
            dgvStoklar.Size = new Size(300, 188);
            dgvStoklar.TabIndex = 2;
            // 
            // dgvSatıslar
            // 
            dgvSatıslar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSatıslar.Location = new Point(488, 42);
            dgvSatıslar.Name = "dgvSatıslar";
            dgvSatıslar.RowHeadersWidth = 51;
            dgvSatıslar.Size = new Size(300, 188);
            dgvSatıslar.TabIndex = 4;
            // 
            // dgvKritikStok
            // 
            dgvKritikStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKritikStok.Location = new Point(248, 250);
            dgvKritikStok.Name = "dgvKritikStok";
            dgvKritikStok.RowHeadersWidth = 51;
            dgvKritikStok.Size = new Size(300, 188);
            dgvKritikStok.TabIndex = 5;
            // 
            // btnHammaddeYonetimi
            // 
            btnHammaddeYonetimi.Location = new Point(65, 291);
            btnHammaddeYonetimi.Name = "btnHammaddeYonetimi";
            btnHammaddeYonetimi.Size = new Size(122, 29);
            btnHammaddeYonetimi.TabIndex = 7;
            btnHammaddeYonetimi.Text = "Hammadde Yönetimi";
            btnHammaddeYonetimi.UseVisualStyleBackColor = true;
            btnHammaddeYonetimi.Click += button1_Click;
            // 
            // btnRecete
            // 
            btnRecete.Location = new Point(78, 350);
            btnRecete.Name = "btnRecete";
            btnRecete.Size = new Size(94, 29);
            btnRecete.TabIndex = 8;
            btnRecete.Text = "Reçete Yönetimi";
            btnRecete.UseVisualStyleBackColor = true;
            btnRecete.Click += btnRecete_Click;
            // 
            // btnRapor
            // 
            btnRapor.Location = new Point(622, 330);
            btnRapor.Name = "btnRapor";
            btnRapor.Size = new Size(94, 29);
            btnRapor.TabIndex = 9;
            btnRapor.Text = "Detay Rapor";
            btnRapor.UseVisualStyleBackColor = true;
            btnRapor.Click += btnRapor_Click;
            // 
            // FrmAdminPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRapor);
            Controls.Add(btnRecete);
            Controls.Add(btnHammaddeYonetimi);
            Controls.Add(dgvKritikStok);
            Controls.Add(dgvSatıslar);
            Controls.Add(dgvStoklar);
            Name = "FrmAdminPanel";
            Text = "FrmAdminPanel";
            Load += FrmAdminPanel_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStoklar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSatıslar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKritikStok).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvStoklar;
        private DataGridView dgvSatıslar;
        private DataGridView dgvKritikStok;
        private Button btnHammaddeYonetimi;
        private Button btnRecete;
        private Button btnRapor;
    }
}