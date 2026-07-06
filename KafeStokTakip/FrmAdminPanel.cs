using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KafeStokTakip
{
    public partial class FrmAdminPanel : Form
    {
        public FrmAdminPanel()
        {
            InitializeComponent();
            btnRapor.Click += btnRapor_Click;
            btnHammaddeYonetimi.Click += button1_Click;
            btnRecete.Click += btnRecete_Click;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 240, 240);
            ButonStil(btnHammaddeYonetimi);
            ButonStil(btnRecete);
            ButonStil(btnRapor);

            Panel pnlUst = new Panel();
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 70;
            pnlUst.BackColor = Color.FromArgb(45, 45, 48);
            this.Controls.Add(pnlUst);

            Label lblBaslik = new Label();
            lblBaslik.Text = "ADMIN PANEL";
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(20, (pnlUst.Height - lblBaslik.Height) / 2);
            pnlUst.Controls.Add(lblBaslik);

            dgvStoklar.Location = new Point(20, 100);
            dgvStoklar.Size = new Size(700, 350);

            dgvSatıslar.Location = new Point(500, 100);
            dgvSatıslar.Size = new Size(750, 350);

            dgvKritikStok.Location = new Point(20, 420);
            dgvKritikStok.Size = new Size(750, 350);

          

            GridStil(dgvStoklar);
            GridStil(dgvSatıslar);
            GridStil(dgvKritikStok);

            btnRapor.BackColor = Color.FromArgb(0, 120, 215);
            btnRapor.ForeColor = Color.White;
            btnRapor.FlatStyle = FlatStyle.Flat;
            btnRapor.FlatAppearance.BorderSize = 0;
            GridStil(dgvStoklar);
            GridStil(dgvSatıslar);
            GridStil(dgvKritikStok);
            btnHammaddeYonetimi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRecete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            dgvKritikStok.Visible = true;
            dgvKritikStok.BringToFront();
            dgvKritikStok.Refresh();

            Panel pnlAlt = new Panel();
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Height = 80;
            pnlAlt.BackColor = Color.FromArgb(240, 240, 240);
            this.Controls.Add(pnlAlt);

            btnRapor.Parent = pnlAlt;
            btnRapor.Location = new Point(800, 20);
            btnRapor.Size = new Size(170, 45);
            btnRapor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRapor.BringToFront();

            btnHammaddeYonetimi.Parent = pnlAlt;
            btnRecete.Parent = pnlAlt;
            btnRapor.Parent = pnlAlt;

            btnHammaddeYonetimi.Location = new Point(20, 20);
            btnRecete.Location = new Point(20, 45);

            this.Controls.Remove(btnRapor);

            btnRapor = new Button();
            btnRapor.Name = "btnRapor";
            btnRapor.Text = "Detay Rapor";
            btnRapor.Size = new Size(180, 50);
            btnRapor.Location = new Point(this.ClientSize.Width - 220, this.ClientSize.Height - 80);
            btnRapor.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRapor.BackColor = Color.FromArgb(0, 120, 215);
            btnRapor.ForeColor = Color.White;
            btnRapor.FlatStyle = FlatStyle.Flat;
            btnRapor.Click += btnRapor_Click;

            this.Controls.Add(btnRapor);

            this.Controls.Add(btnRapor);
            btnRapor.BringToFront();
        }


        private void ButonStil(Button btn)
        {
            btn.BackColor = Color.FromArgb(0, 120, 215);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        void GridStil(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void FrmAdminPanel_Load(object sender, EventArgs e)
        {
            int genislik = this.ClientSize.Width;

            dgvStoklar.Location = new Point(20, 80);
            dgvStoklar.Size = new Size(genislik / 3 - 30, 320);

            dgvSatıslar.Location = new Point(dgvStoklar.Right + 20, 80);
            dgvSatıslar.Size = new Size(genislik - dgvStoklar.Width - 60, 320);

            dgvKritikStok.Location = new Point(20, 420);
            dgvKritikStok.Size = new Size(genislik - 40, 220);
            StoklariGetir();
            KritikStoklariGetir();
            SatislariGetir();
        }
        private void StoklariGetir()
        {
            DbHelper db = new DbHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "SELECT\r\ns.HareketID,\r\nh.HammaddeAdi,\r\ns.HareketTipi,\r\ns.Miktar,\r\ns.Tarih,\r\ns.Aciklama\r\nFROM StokHareketleri s\r\nINNER JOIN Hammaddeler h\r\nON s.HammaddeID = h.HammaddeID\r\nORDER BY s.HareketID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvStoklar.DataSource = dt;
                dgvStoklar.Columns["HareketID"].HeaderText = "ID";
                dgvStoklar.Columns["HammaddeAdi"].HeaderText = "Hammadde";
                dgvStoklar.Columns["HareketTipi"].HeaderText = "İşlem";
                dgvStoklar.Columns["Miktar"].HeaderText = "Miktar";
                dgvStoklar.Columns["Tarih"].HeaderText = "Tarih";
                dgvStoklar.Columns["Aciklama"].HeaderText = "Açıklama";
            }
        }
        private void KritikStoklariGetir()
        {
            DbHelper db = new DbHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "SELECT UrunID, UrunAdi, StokMiktari FROM Urunler WHERE StokMiktari <= 10";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKritikStok.DataSource = dt;
            }
        }
        private void SatislariGetir()
        {
            DbHelper db = new DbHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM Satislar";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSatıslar.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            hammadde frm = new hammadde();
            frm.Show();

        }

        private void btnRecete_Click(object sender, EventArgs e)
        {
            recete frm = new recete();
            frm.Show();
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
           

            frmRapor raporForm = new frmRapor();
            raporForm.Show();
        }
    }
}

