using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OtelOtomasyon
{
    public partial class RezervasyonForm : Form
    {
        
        MusterilerDbContext db = new MusterilerDbContext();

        public RezervasyonForm()
        {
            InitializeComponent();
        }

        private void RezervasyonForm_Load(object sender, EventArgs e)
        {
            ComboDoldur();
            Listele();
        }

        public void Listele()
        {
            try
            {
                var rezervasyonlar = db.Rezervasyonlar.Select(x => new
                {
                    x.RezID,
                    Müşteri = x.Musteriler.Ad + " " + x.Musteriler.Soyad,
                    Oda = x.Oda.OdaNo, 
                    Tarih = x.GirisTarihi
                }).ToList();

                dgv_Rezervasyonlar.DataSource = rezervasyonlar;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme Hatası: " + ex.Message);
            }
        }

        public void ComboDoldur()
        {
            var musteriler = db.Musteriler.Select(x => new { x.MusteriID, AdSoyad = x.Ad + " " + x.Soyad }).ToList();
            cmb_Musteri.DataSource = musteriler;
            cmb_Musteri.DisplayMember = "AdSoyad";
            cmb_Musteri.ValueMember = "MusteriID"; 

            
            var odalar = db.Odalar.Select(x => new { x.OdaID, x.OdaNo }).ToList();
            cmb_Oda.DataSource = odalar;
            cmb_Oda.DisplayMember = "OdaNo";
            cmb_Oda.ValueMember = "OdaID";
        }

        private void btn_Listele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btn_Ekle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmb_Musteri.SelectedValue == null || cmb_Oda.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen müşteri ve oda seçiniz!");
                    return;
                }

                Rezervasyon yeniKayit = new Rezervasyon();

                yeniKayit.MusteriID = Convert.ToInt32(cmb_Musteri.SelectedValue);
                yeniKayit.OdaID = Convert.ToInt32(cmb_Oda.SelectedValue);
                yeniKayit.GirisTarihi = DateTime.Now;

           
                yeniKayit.PersonelID = 6;

                db.Rezervasyonlar.Add(yeniKayit);
                db.SaveChanges();

                MessageBox.Show("Rezervasyon başarıyla eklendi!");

                Listele();
            }
            catch (Exception ex)
            {
          
                string mesaj = ex.InnerException != null ? ex.InnerException.InnerException.Message : ex.Message;
                MessageBox.Show("Veritabanı Hatası: " + mesaj);
            }
        }

        private void btn_AnaForm_Click(object sender, EventArgs e)
        {
            Form1 anaForm = new Form1();
            anaForm.Show();
            this.Hide();
        }

        private void btn_Sil_Click(object sender, EventArgs e)
        {
         
            if (dgv_Rezervasyonlar.CurrentRow != null)
            {
                DialogResult onay = MessageBox.Show("Bu rezervasyonu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    try
                    {
                        int secilenRezID = Convert.ToInt32(dgv_Rezervasyonlar.CurrentRow.Cells["RezID"].Value);

                        var silinecekKayit = db.Rezervasyonlar.FirstOrDefault(x => x.RezID == secilenRezID);

                        if (silinecekKayit != null)
                        {
                            db.Rezervasyonlar.Remove(silinecekKayit);
                            db.SaveChanges(); 

                            MessageBox.Show("Rezervasyon başarıyla silindi.");
                            Listele(); 
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz rezervasyonu tablodan seçin!");
            }
        }

        private void rb_EnPahaliOda_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_EnPahaliOda.Checked)
            {
                try
                {

                    var enPahali = db.Odalar
                        .OrderByDescending(x => x.Fiyat)
                        .Select(x => new { x.OdaNo, x.Fiyat })
                        .FirstOrDefault();

                    if (enPahali != null)
                    {
                        lbl_Sonuc.Text = "En Pahalı Oda: " + enPahali.OdaNo + " - Fiyat: " + enPahali.Fiyat + " TL";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İstatistik hatası: " + ex.Message);
                }
            }
        }

        private void rb_ToplamRezervasyon_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_ToplamRezervasyon.Checked)
            {
                try
                {
                
                    int adet = db.Rezervasyonlar.Count();
                    lbl_Sonuc.Text = "Sistemdeki Toplam Rezervasyon: " + adet;
                }
                catch (Exception ex)
                {
                    lbl_Sonuc.Text = "Hata: " + ex.Message;
                }
            }
        }

        private void rb_EnCokTercihEdilen_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_EnCokTercihEdilen.Checked)
            {
                try
                {
                  
                    var populer = db.Rezervasyonlar
                        .GroupBy(x => x.Oda.OdaNo) 
                        .Select(g => new
                        {
                            OdaNo = g.Key,
                            KullanimSayisi = g.Count()
                        })
                        .OrderByDescending(x => x.KullanimSayisi) 
                        .FirstOrDefault();

                    if (populer != null)
                    {
                        lbl_Sonuc.Text = $"En Çok Tercih Edilen: Oda {populer.OdaNo} ({populer.KullanimSayisi} kez)";
                    }
                    else
                    {
                        lbl_Sonuc.Text = "Henüz rezervasyon kaydı bulunmuyor.";
                    }
                }
                catch (Exception ex)
                {
                    lbl_Sonuc.Text = "Hata: " + ex.Message;
                }
            }
        }
    }
}