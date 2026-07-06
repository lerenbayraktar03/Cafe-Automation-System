using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KafeStokTakip
{
    public partial class FrmPersonelPanel : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=KafeOtomasyonDB;Integrated Security=True");
        public FrmPersonelPanel()
        {
            InitializeComponent();
        }

        private void FrmPersonelPanel_Load(object sender, EventArgs e)
        {
            UrunleriGetir();
            dgvSepet.Columns.Add("UrunID", "UrunID");
            dgvSepet.Columns.Add("UrunAdi", "Ürün");
            dgvSepet.Columns.Add("Adet", "Adet");
        }
        void UrunleriGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UrunID, UrunAdi FROM Urunler",
                baglanti);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbUrun.DisplayMember = "UrunAdi";
            cmbUrun.ValueMember = "UrunID";
            cmbUrun.DataSource = dt;
        }

        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            int urunID = Convert.ToInt32(cmbUrun.SelectedValue);
            string urunAdi = cmbUrun.Text;
            int adet = Convert.ToInt32(nudAdet.Value);

            dgvSepet.Rows.Add(urunID, urunAdi, adet);
        }
        
        private void btnSiparisiKaydet_Click(object sender, EventArgs e)
        {

            decimal toplam = 0;

      
            foreach (DataGridViewRow row in dgvSepet.Rows)
            {
                if (row.Cells["UrunID"].Value != null)
                {
                    int urunID = Convert.ToInt32(row.Cells["UrunID"].Value);
                    int adet = Convert.ToInt32(row.Cells["Adet"].Value);

                    SqlCommand fiyatCmd = new SqlCommand("SELECT SatisFiyati FROM Urunler WHERE UrunID = @id", baglanti);
                    fiyatCmd.Parameters.AddWithValue("@id", urunID);

                    baglanti.Open();
                    decimal fiyat = Convert.ToDecimal(fiyatCmd.ExecuteScalar());
                    baglanti.Close();

                    decimal tutar = fiyat * adet;
                    toplam += tutar;
                    
                }
            }

           
            SqlCommand cmdSatis = new SqlCommand(
            "INSERT INTO Satislar (Tarih, KullaniciID, ToplamTutar, Durum) VALUES (@tarih,@kullanici,@toplam,'Onaylandi'); SELECT SCOPE_IDENTITY();",
            baglanti);

            cmdSatis.Parameters.AddWithValue("@tarih", DateTime.Now);
            cmdSatis.Parameters.AddWithValue("@kullanici", 1);
            cmdSatis.Parameters.AddWithValue("@toplam", toplam);

            baglanti.Open();
            int satisID = Convert.ToInt32(cmdSatis.ExecuteScalar());
            baglanti.Close();

            
            foreach (DataGridViewRow row in dgvSepet.Rows)
            {
                if (row.Cells["UrunID"].Value != null)
                {
                    int urunID = Convert.ToInt32(row.Cells["UrunID"].Value);
                    int adet = Convert.ToInt32(row.Cells["Adet"].Value);

                    SqlCommand fiyatCmd = new SqlCommand("SELECT SatisFiyati FROM Urunler WHERE UrunID = @id", baglanti);
                    fiyatCmd.Parameters.AddWithValue("@id", urunID);

                    baglanti.Open();
                    decimal fiyat = Convert.ToDecimal(fiyatCmd.ExecuteScalar());
                    baglanti.Close();

                    decimal tutar = fiyat * adet;

                    SqlCommand cmdDetay = new SqlCommand(
                    "INSERT INTO SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat, Tutar) VALUES (@satis, @urun, @adet, @fiyat, @tutar)",
                    baglanti);

                    cmdDetay.Parameters.AddWithValue("@satis", satisID);
                    cmdDetay.Parameters.AddWithValue("@urun", urunID);
                    cmdDetay.Parameters.AddWithValue("@adet", adet);
                    cmdDetay.Parameters.AddWithValue("@fiyat", fiyat);
                    cmdDetay.Parameters.AddWithValue("@tutar", tutar);

                    baglanti.Open();
                    cmdDetay.ExecuteNonQuery();
                    baglanti.Close();
                }
            }

            MessageBox.Show("Sipariş başarıyla kaydedildi!");
            dgvSepet.Rows.Clear();
            dgvSepet.DataSource = null;
        }
    }
           
    }

