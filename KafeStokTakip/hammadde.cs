using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KafeStokTakip
{
    public partial class hammadde : Form
    {
        TextBox txtHammaddeAdi;
        ComboBox cmbBirim;
        TextBox txtStok;
        TextBox txtKritik;
        TextBox txtFiyat;
        Button btnKaydet;
        DataGridView dgvHammadde;

        public hammadde()
        {
            InitializeComponent();
           
        }

        void HammaddeListele()
        {
            SqlConnection conn = new SqlConnection(
                @"Server=localhost\SQLEXPRESS;Database=KafeOtomasyonDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");

            SqlDataAdapter da =
                new SqlDataAdapter("SELECT * FROM Hammaddeler", conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvHammadde.DataSource = dt;
        }
        private void hammadde_Load(object sender, EventArgs e)
        {

            this.Text = "Hammadde Yönetimi";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 245, 245);

            Label lblBaslik = new Label();
            lblBaslik.Text = "HAMMADDE YÖNETİMİ";
            lblBaslik.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.AutoSize = true;
            this.Controls.Add(lblBaslik);

            Label lblAdi = new Label();
            lblAdi.Text = "Hammadde Adı";
            lblAdi.Location = new Point(30, 90);
            this.Controls.Add(lblAdi);

            txtHammaddeAdi = new TextBox();
            txtHammaddeAdi.Name = "txtHammaddeAdi";
            txtHammaddeAdi.Location = new Point(30, 115);
            txtHammaddeAdi.Size = new Size(220, 30);
            this.Controls.Add(txtHammaddeAdi);

            Label lblBirim = new Label();
            lblBirim.Text = "Birim";
            lblBirim.Location = new Point(280, 90);
            this.Controls.Add(lblBirim);

            cmbBirim = new ComboBox();
            cmbBirim.Name = "cmbBirim";
            cmbBirim.Location = new Point(280, 115);
            cmbBirim.Size = new Size(150, 30);
            cmbBirim.Items.AddRange(new string[]
            {
        "Adet",
        "Gr",
        "Ml",
        "Litre",
        "Top"
            });
            this.Controls.Add(cmbBirim);

            Label lblStok = new Label();
            lblStok.Text = "Stok Miktarı";
            lblStok.Location = new Point(460, 90);
            this.Controls.Add(lblStok);

            txtStok = new TextBox();
            txtStok.Name = "txtStok";
            txtStok.Location = new Point(460, 115);
            txtStok.Size = new Size(150, 30);
            this.Controls.Add(txtStok);

            Label lblKritik = new Label();
            lblKritik.Text = "Kritik Stok";
            lblKritik.Location = new Point(640, 90);
            this.Controls.Add(lblKritik);

            txtKritik = new TextBox();
            txtKritik.Name = "txtKritik";
            txtKritik.Location = new Point(640, 115);
            txtKritik.Size = new Size(150, 30);
            this.Controls.Add(txtKritik);

            Label lblFiyat = new Label();
            lblFiyat.Text = "Alış Fiyatı";
            lblFiyat.Location = new Point(820, 90);
            this.Controls.Add(lblFiyat);

             txtFiyat = new TextBox();
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Location = new Point(820, 115);
            txtFiyat.Size = new Size(150, 30);
            this.Controls.Add(txtFiyat);

            btnKaydet = new Button();
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Text = "KAYDET";
            btnKaydet.Size = new Size(180, 45);
            btnKaydet.Location = new Point(1000, 105);
            btnKaydet.BackColor = Color.FromArgb(0, 120, 215);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnKaydet);

            dgvHammadde = new DataGridView();
            dgvHammadde.Name = "dgvHammadde";
            dgvHammadde.Location = new Point(30, 200);
            dgvHammadde.Size = new Size(1450, 600);
            dgvHammadde.Anchor = AnchorStyles.Top |
                                 AnchorStyles.Bottom |
                                 AnchorStyles.Left |
                                 AnchorStyles.Right;

            dgvHammadde.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHammadde.BackgroundColor = Color.White;
            dgvHammadde.BorderStyle = BorderStyle.None;

            dgvHammadde.EnableHeadersVisualStyles = false;
            dgvHammadde.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 30, 30);
            dgvHammadde.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            this.Controls.Add(dgvHammadde);
            this.Controls.Add(btnKaydet);
            btnKaydet.Click += btnKaydet_Click;
            HammaddeListele();
        }



            private void btnKaydet_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(
                @"Server=localhost\SQLEXPRESS;Database=KafeOtomasyonDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");

            conn.Open();

            SqlCommand cmd = new SqlCommand(@"
    INSERT INTO Hammaddeler
    (HammaddeAdi,Birim,StokMiktari,KritikStok,AlisFiyati,AktifMi)
    VALUES
    (@adi,@birim,@stok,@kritik,@fiyat,1)", conn);

            cmd.Parameters.AddWithValue("@adi", txtHammaddeAdi.Text);
            cmd.Parameters.AddWithValue("@birim", cmbBirim.Text);
            cmd.Parameters.AddWithValue("@stok", txtStok.Text);
            cmd.Parameters.AddWithValue("@kritik", txtKritik.Text);
            cmd.Parameters.AddWithValue("@fiyat", txtFiyat.Text);

            cmd.ExecuteNonQuery();

            conn.Close();
            HammaddeListele();
            txtHammaddeAdi.Clear();
            cmbBirim.SelectedIndex = -1;
            txtStok.Clear();
            txtKritik.Clear();
            txtFiyat.Clear();

            txtHammaddeAdi.Focus();
            MessageBox.Show("Hammadde eklendi.");

           
        }
    }
    }

