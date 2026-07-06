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
    public partial class recete : Form
    {
        ComboBox cmbUrun;
        ComboBox cmbHammadde;
        TextBox txtMiktar;
        Button btnEkle;
        Button btnKaydet;
        DataGridView dgvRecete;
        DataTable dtRecete = new DataTable();
        public recete()
        {
            InitializeComponent();
        }

        private void recete_Load(object sender, EventArgs e)
        {
            this.Text = "Reçete Yönetimi";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 245, 245);

            Label lblBaslik = new Label();
            lblBaslik.Text = "REÇETE YÖNETİMİ";
            lblBaslik.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.AutoSize = true;
            this.Controls.Add(lblBaslik);

            Label lblUrun = new Label();
            lblUrun.Text = "Ürün";
            lblUrun.Location = new Point(30, 90);
            this.Controls.Add(lblUrun);

            cmbUrun = new ComboBox();
            cmbUrun.Location = new Point(30, 115);
            cmbUrun.Size = new Size(220, 30);
            this.Controls.Add(cmbUrun);

            Label lblHammadde = new Label();
            lblHammadde.Text = "Hammadde";
            lblHammadde.Location = new Point(280, 90);
            this.Controls.Add(lblHammadde);

            cmbHammadde = new ComboBox();
            cmbHammadde.Location = new Point(280, 115);
            cmbHammadde.Size = new Size(220, 30);
            this.Controls.Add(cmbHammadde);

            Label lblMiktar = new Label();
            lblMiktar.Text = "Miktar";
            lblMiktar.Location = new Point(530, 90);
            this.Controls.Add(lblMiktar);

            txtMiktar = new TextBox();
            txtMiktar.Location = new Point(530, 115);
            txtMiktar.Size = new Size(120, 30);
            this.Controls.Add(txtMiktar);

            btnEkle = new Button();
            btnEkle.Text = "EKLE";
            btnEkle.Size = new Size(140, 40);
            btnEkle.Location = new Point(700, 108);
            btnEkle.BackColor = Color.Green;
            btnEkle.ForeColor = Color.White;
            btnEkle.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnEkle);

            btnKaydet = new Button();
            btnKaydet.Text = "KAYDET";
            btnKaydet.Size = new Size(180, 40);
            btnKaydet.Location = new Point(860, 108);
            btnKaydet.BackColor = Color.FromArgb(0, 120, 215);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnKaydet);

            dgvRecete = new DataGridView();
            dgvRecete.Location = new Point(30, 200);
            dgvRecete.Size = new Size(1450, 600);
            dgvRecete.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvRecete.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(dgvRecete);

            dtRecete.Columns.Add("UrunID");
            dtRecete.Columns.Add("HammaddeID");
            dtRecete.Columns.Add("Ürün");
            dtRecete.Columns.Add("Hammadde");
            dtRecete.Columns.Add("Miktar");
            dtRecete.Columns.Add("Birim");

            dgvRecete.DataSource = dtRecete;

            UrunGetir();
            HammaddeGetir();

            btnEkle.Click += btnEkle_Click;
            btnKaydet.Click += btnKaydet_Click;
        }
        void UrunGetir()
        {
            SqlConnection conn = new SqlConnection(
                @"Server=localhost\SQLEXPRESS;Database=KafeOtomasyonDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");

            SqlDataAdapter da =
                new SqlDataAdapter("SELECT UrunID,UrunAdi FROM Urunler", conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbUrun.DataSource = dt;
            cmbUrun.DisplayMember = "UrunAdi";
            cmbUrun.ValueMember = "UrunID";
        }
        void HammaddeGetir()
        {
            SqlConnection conn = new SqlConnection(
                @"Server=localhost\SQLEXPRESS;Database=KafeOtomasyonDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");

            SqlDataAdapter da =
                new SqlDataAdapter(
                    "SELECT HammaddeID,HammaddeAdi,Birim FROM Hammaddeler WHERE AktifMi = 1",
                    conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbHammadde.DataSource = dt;
            cmbHammadde.DisplayMember = "HammaddeAdi";
            cmbHammadde.ValueMember = "HammaddeID";
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            DataRow row = dtRecete.NewRow();

            row["UrunID"] = cmbUrun.SelectedValue;
            row["HammaddeID"] = cmbHammadde.SelectedValue;
            row["Ürün"] = cmbUrun.Text;
            row["Hammadde"] = cmbHammadde.Text;
            row["Miktar"] = txtMiktar.Text;

            DataRowView drv = (DataRowView)cmbHammadde.SelectedItem;

            row["Birim"] = drv["Birim"].ToString();

            dtRecete.Rows.Add(row);

            txtMiktar.Clear();
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(
                @"Server=localhost\SQLEXPRESS;Database=KafeOtomasyonDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");

            conn.Open();

            foreach (DataRow row in dtRecete.Rows)
            {
                SqlCommand cmd = new SqlCommand(@"
        INSERT INTO UrunReceteleri
        (UrunID,HammaddeID,Miktar,Birim)
        VALUES
        (@urun,@hammadde,@miktar,@birim)", conn);

                cmd.Parameters.AddWithValue("@urun", row["UrunID"]);
                cmd.Parameters.AddWithValue("@hammadde", row["HammaddeID"]);
                cmd.Parameters.AddWithValue("@miktar", row["Miktar"]);
                cmd.Parameters.AddWithValue("@birim", row["Birim"]);

                cmd.ExecuteNonQuery();
            }

            conn.Close();

            MessageBox.Show("Reçete başarıyla kaydedildi.");

            dtRecete.Rows.Clear();
        }
    }
}
