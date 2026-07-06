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
    public partial class GirisEkranı : Form
    {
        public GirisEkranı()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!");
                return;
            }

            try
            {
                DbHelper db = new DbHelper();

                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT KullaniciID, AdSoyad, Rol FROM Kullanicilar WHERE KullaniciAdi = @kAdi AND Sifre = @sifre AND AktifMi = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@kAdi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string rol = dr["Rol"].ToString().Trim().ToLower();
                                

                                string ad = dr["AdSoyad"].ToString();

                                

                                if (rol == "admin")
                                {
                                    FrmAdminPanel frm = new FrmAdminPanel();
                                    frm.Show();
                                }
                                else if (rol == "personel")
                                {
                                    FrmPersonelPanel frm = new FrmPersonelPanel();
                                    frm.Show();
                                }
                                else if (rol == "kasa")
                                {
                                    KasaPanel frm = new KasaPanel();
                                    frm.Show();
                                }

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }



        private void btnYeniKullanıcı_Click(object sender, EventArgs e)
        {

        }

        private void GirisEkranı_Load(object sender, EventArgs e)
        {

        }
    }
}
