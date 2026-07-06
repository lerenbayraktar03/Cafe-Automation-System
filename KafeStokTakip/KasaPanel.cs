using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KafeStokTakip
{
    public partial class KasaPanel : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=KafeOtomasyonDB;Integrated Security=True");

        DataGridView dgvSiparisler;
        DataGridView dgvBekleyen;
        DataGridView dgvDetaylar;
        Button btnOdeme;
        Label lblTitle;
       

        public KasaPanel()
        {
            InitializeComponent();
            this.Load += KasaPanel_Load;
        }

        private void KasaPanel_Load(object sender, EventArgs e)
        {
            BuildUI();
            LayoutUI();
            VerileriGetir();
            BekleyenleriGetir();

            this.Resize += (s, ev) => LayoutUI();
        }
        void BekleyenleriGetir()
        {
            using (SqlConnection conn = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=KafeOtomasyonDB;Integrated Security=True"))
            {
                conn.Open();

                string query = "SELECT * FROM Satislar WHERE Durum = 'Onaylandi'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBekleyen.DataSource = dt;
            }
        }
        void GridStill(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgv.RowHeadersVisible = false;
        }
        private void LayoutUI()
        {
            int margin = 15;
            int topBar = 60;

            lblTitle.Location = new Point(0, 0);
            lblTitle.Size = new Size(this.ClientSize.Width, topBar);

            int usableWidth = this.ClientSize.Width - (margin * 4);
            int gridWidth = usableWidth / 3;
            int gridHeight = this.ClientSize.Height - topBar - 100;

            int y = topBar + 10;

            dgvSiparisler.Location = new Point(margin, y);
            dgvSiparisler.Size = new Size(gridWidth, gridHeight);

            dgvBekleyen.Location = new Point(margin * 2 + gridWidth, y);
            dgvBekleyen.Size = new Size(gridWidth, gridHeight);

            dgvDetaylar.Location = new Point(margin * 3 + gridWidth * 2, y);
            dgvDetaylar.Size = new Size(gridWidth, gridHeight);

            btnOdeme.Size = new Size(180, 45);
            btnOdeme.Location = new Point(
                this.ClientSize.Width - btnOdeme.Width - margin,
                this.ClientSize.Height - btnOdeme.Height - margin
            );
        }
        private void BuildUI()
        {
            this.Controls.Clear();
            this.BackColor = Color.White;

        
            lblTitle = new Label();
            lblTitle.Text = "KASA PANEL";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.FromArgb(45, 45, 48);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

          
            dgvSiparisler = new DataGridView();
            dgvBekleyen = new DataGridView();
            dgvDetaylar = new DataGridView();

            
            btnOdeme = new Button();
            btnOdeme.Text = "Ödeme Al";
            btnOdeme.BackColor = Color.FromArgb(0, 120, 215);
            btnOdeme.ForeColor = Color.White;
            btnOdeme.FlatStyle = FlatStyle.Flat;
            btnOdeme.FlatAppearance.BorderSize = 0;
            btnOdeme.Click += btnOdeme_Click;

          
            GridStill(dgvSiparisler);
            GridStill(dgvBekleyen);
            GridStill(dgvDetaylar);

           
            this.Controls.Add(lblTitle);
            this.Controls.Add(dgvSiparisler);
            this.Controls.Add(dgvBekleyen);
            this.Controls.Add(dgvDetaylar);
            this.Controls.Add(btnOdeme);
        }
        private void btnOdeme_Click(object sender, EventArgs e)
        {
            if (baglanti.State != ConnectionState.Open)
                baglanti.Open();
            if (dgvBekleyen.CurrentRow == null)
            {
                MessageBox.Show("Sipariş seç");
                return;
            }

            int satisID = Convert.ToInt32(dgvBekleyen.CurrentRow.Cells["SatisID"].Value);
            

            SqlCommand cmd = new SqlCommand(
                "UPDATE Satislar SET Durum = 'Odendi' WHERE SatisID = @id",
                baglanti);

            cmd.Parameters.AddWithValue("@id", satisID);

            cmd.ExecuteNonQuery();
            SqlCommand detayCmd = new SqlCommand(
@"SELECT UrunID, Adet
  FROM SatisDetaylari
  WHERE SatisID=@sid", baglanti);

            detayCmd.Parameters.AddWithValue("@sid", satisID);

            SqlDataAdapter da = new SqlDataAdapter(detayCmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
           
            foreach (DataRow urun in dt.Rows)
            {
                int urunID = Convert.ToInt32(urun["UrunID"]);
                decimal adet = Convert.ToDecimal(urun["Adet"]);

                SqlCommand receteCmd = new SqlCommand(
                @"SELECT HammaddeID, Miktar
      FROM UrunReceteleri
      WHERE UrunID=@uid", baglanti);

                receteCmd.Parameters.AddWithValue("@uid", urunID);

                SqlDataAdapter daRecete = new SqlDataAdapter(receteCmd);
                DataTable dtRecete = new DataTable();
                daRecete.Fill(dtRecete);
                foreach (DataRow recete in dtRecete.Rows)
                {
                    int hammaddeID =
                        Convert.ToInt32(recete["HammaddeID"]);

                    decimal kullanilacakMiktar =
                        Convert.ToDecimal(recete["Miktar"]) * adet;

                    SqlCommand stokDus = new SqlCommand(
                    @"UPDATE Hammaddeler
          SET StokMiktari = StokMiktari - @miktar
          WHERE HammaddeID=@hid", baglanti);

                    stokDus.Parameters.AddWithValue("@miktar",
                        kullanilacakMiktar);

                    stokDus.Parameters.AddWithValue("@hid",
                        hammaddeID);
                    stokDus.ExecuteNonQuery();

                    SqlCommand hareketCmd = new SqlCommand(@"
INSERT INTO StokHareketleri
(HammaddeID,HareketTipi,Miktar,Tarih,Aciklama,KullaniciID)
VALUES
(@hid,'Çıkış',@miktar,GETDATE(),'Satış yapıldı',1)
", baglanti);

                    hareketCmd.Parameters.AddWithValue("@hid", hammaddeID);
                    hareketCmd.Parameters.AddWithValue("@miktar", kullanilacakMiktar);

                    hareketCmd.ExecuteNonQuery();
                   

                }
              
            }

            baglanti.Close();
            BekleyenleriGetir();

            MessageBox.Show("Ödeme alındı ");
        
        }
        private void VerileriGetir()
        {
            try
            {
                baglanti.Open();

                SqlDataAdapter da1 = new SqlDataAdapter("SELECT * FROM Satislar", baglanti);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                dgvSiparisler.DataSource = dt1;

                SqlDataAdapter da2 = new SqlDataAdapter("SELECT * FROM Satislar WHERE Durum='Bekliyor'", baglanti);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                dgvBekleyen.DataSource = dt2;

                SqlDataAdapter da3 = new SqlDataAdapter("SELECT * FROM SatisDetaylari", baglanti);
                DataTable dt3 = new DataTable();
                da3.Fill(dt3);
                dgvDetaylar.DataSource = dt3;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
        
    
