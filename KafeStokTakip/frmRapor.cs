using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace KafeStokTakip
{
    public class frmRapor : Form
    {
        DateTimePicker dtBaslangic;
        DateTimePicker dtBitis;
        Button btnRaporGetir;
        DataGridView dataGridView1;
        Label lblToplamCiro;
        Label lblToplamAdet;
        Label lblEnCokSatan;
        ListBox lstGrafik;
        public frmRapor()
        {
            this.Text = "Rapor Ekranı";
            this.WindowState = FormWindowState.Maximized;


            dtBaslangic = new DateTimePicker();
            dtBaslangic.Location = new Point(20, 20);

            dtBitis = new DateTimePicker();
            dtBitis.Location = new Point(200, 20);

         
            btnRaporGetir = new Button();
            btnRaporGetir.Text = "Rapor Getir";
            btnRaporGetir.Location = new Point(400, 20);
            btnRaporGetir.Click += BtnRaporGetir_Click;

           
            dataGridView1 = new DataGridView();
            dataGridView1.Location = new Point(20, 60);
            dataGridView1.Size = new Size(900, 650);
            dataGridView1.AutoSizeColumnsMode =
    DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.RowTemplate.Height = 35;

            lstGrafik = new ListBox();
            lstGrafik.Location = new Point(950, 60);
            lstGrafik.Size = new Size(450, 650);

            this.Controls.Add(lstGrafik);


            lblToplamCiro = new Label();
            lblToplamCiro.Location =
     new Point(20, dataGridView1.Bottom + 20);
            lblToplamCiro.AutoSize = true;
            lblToplamCiro.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            lblToplamAdet = new Label();
            lblToplamAdet.Location =
     new Point(20, dataGridView1.Bottom + 55);
            lblToplamAdet.AutoSize = true;
            lblToplamAdet.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            lblEnCokSatan = new Label();
            lblEnCokSatan.Location =
     new Point(20, dataGridView1.Bottom + 90);
            lblEnCokSatan.AutoSize = true;
            lblEnCokSatan.Font = new Font("Segoe UI", 11, FontStyle.Bold);


            this.Controls.Add(dtBaslangic);
            this.Controls.Add(dtBitis);
            this.Controls.Add(btnRaporGetir);
            this.Controls.Add(dataGridView1);
            this.Controls.Add(lblToplamCiro);
            this.Controls.Add(lblToplamAdet);
            this.Controls.Add(lblEnCokSatan);
        }

        private void BtnRaporGetir_Click(object sender, EventArgs e)
        {
            string connectionString = "Server=localhost\\SQLEXPRESS;Database=KafeOtomasyonDB;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT 
                u.UrunAdi,
                SUM(sd.Adet) AS ToplamAdet,
                SUM(sd.Tutar) AS ToplamTutar,
                MIN(s.Tarih) AS IlkSatisSaati
            FROM SatisDetaylari sd
            INNER JOIN Satislar s ON sd.SatisID = s.SatisID
            INNER JOIN Urunler u ON sd.UrunID = u.UrunID
            WHERE s.Tarih BETWEEN @baslangic AND @bitis
            GROUP BY u.UrunAdi
            ORDER BY ToplamAdet DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@baslangic", dtBaslangic.Value);
                cmd.Parameters.AddWithValue("@bitis", dtBitis.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);


                dataGridView1.DataSource = dt;
                dataGridView1.Columns["UrunAdi"].HeaderText = "Ürün";
                dataGridView1.Columns["ToplamAdet"].HeaderText = "Satılan Adet";
                dataGridView1.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";
                dataGridView1.Columns["IlkSatisSaati"].HeaderText = "İlk Satış Saati";

                dataGridView1.Columns["IlkSatisSaati"].DefaultCellStyle.Format = "HH:mm";
                lstGrafik.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    string urun = row["UrunAdi"].ToString();
                    int adet = Convert.ToInt32(row["ToplamAdet"]);

                   
                    int barUzunluk = adet > 20 ? 20 : adet;

                    string bar = new string('█', barUzunluk);

                    lstGrafik.Items.Add($"{urun}  {bar} ({adet})");
                }

                decimal toplamCiro = 0;
                int toplamAdet = 0;

                foreach (DataRow row in dt.Rows)
                {
                    
                    toplamCiro += Convert.ToDecimal(row["ToplamTutar"]);
                    toplamAdet += Convert.ToInt32(row["ToplamAdet"]);
                }

                lblToplamCiro.Text = "Toplam Ciro: " + toplamCiro.ToString("C");
                lblToplamAdet.Text = "Toplam Adet: " + toplamAdet.ToString();

                if (dt.Rows.Count > 0)
                {
                    lblEnCokSatan.Text = "En Çok Satan: " + dt.Rows[0]["UrunAdi"].ToString();
                }
            }
        }
    }
}
