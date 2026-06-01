using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OtelOtomasyon;

namespace OtelOtomasyon
{
    public partial class Form1 : Form
    {

        MusterilerDbContext db = new MusterilerDbContext();

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Listele_Click(object sender, EventArgs e)
        {
            try
            {
                using (MusterilerDbContext db = new MusterilerDbContext())
                {
                    dataGridView1.DataSource = db.Musteriler.ToList();

                    int kayitSayisi = db.Musteriler.Count();
                    MessageBox.Show($"İşlem Başarılı. Bulunan Kayıt Sayısı: {kayitSayisi}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (MusterilerDbContext db = new MusterilerDbContext())
                {
                    dataGridView1.DataSource = db.Musteriler.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void btn_Ekle_Click(object sender, EventArgs e)
        {
            try
            {
                using (MusterilerDbContext db = new MusterilerDbContext())
                {
                    Musteriler yeniMusteri = new Musteriler()
                    {
                        Ad = txt_Ad.Text,
                        Soyad = txt_Soyad.Text,
                        TC = txt_TC.Text,
                        Telefon = txt_Telefon.Text
                    };

                    db.Musteriler.Add(yeniMusteri);
                    db.SaveChanges();

                    MessageBox.Show("Yeni Müşteri Başarıyla Eklendi!");

                    
                    btn_Listele.PerformClick();

                   
                    Temizle();
                }
            }
            catch (Exception ex)
            {
               
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }
        private void Temizle()
        {
            txt_Ad.Clear();
            txt_Soyad.Clear();
            txt_TC.Clear();
            txt_Telefon.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    txt_Ad.Text = dataGridView1.CurrentRow.Cells["Ad"].Value.ToString();
                    txt_Soyad.Text = dataGridView1.CurrentRow.Cells["Soyad"].Value.ToString();
                    txt_TC.Text = dataGridView1.CurrentRow.Cells["TC"].Value.ToString();
                    txt_Telefon.Text = dataGridView1.CurrentRow.Cells["Telefon"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void btn_Guncelle_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Müşteri bilgilerini güncellemek istediğinize emin misiniz?", "Güncelleme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    if (dataGridView1.CurrentRow != null)
                    {
                        using (MusterilerDbContext db = new MusterilerDbContext())
                        {
                            int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MusteriID"].Value);
                            var guncellenecekMusteri = db.Musteriler.Find(selectedId);

                            if (guncellenecekMusteri != null)
                            {
                                guncellenecekMusteri.Ad = txt_Ad.Text;
                                guncellenecekMusteri.Soyad = txt_Soyad.Text;
                                guncellenecekMusteri.TC = txt_TC.Text;
                                guncellenecekMusteri.Telefon = txt_Telefon.Text;

                                db.SaveChanges();
                                MessageBox.Show("Müşteri Bilgileri Başarıyla Güncellendi!");
                                btn_Listele.PerformClick();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Lütfen güncellemek istediğiniz müşteriyi listeden seçin.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata = {ex.Message}");
                }
            }

        }

        private void btn_Sil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show(
                    "Silmek istediğinize emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes)
                {
                    if (dataGridView1.CurrentRow != null)
                    {
                        using (MusterilerDbContext db = new MusterilerDbContext())
                        {
                            int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MusteriID"].Value);
                            var silinecekMusteri = db.Musteriler.Find(selectedId);

                            if (silinecekMusteri != null)
                            {
                                db.Musteriler.Remove(silinecekMusteri);
                                db.SaveChanges(); 

                                MessageBox.Show("Müşteri Başarıyla Silindi!");
                                btn_Listele.PerformClick();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Lütfen silmek istediğiniz müşteriyi listeden seçin.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void btn_RezervasyonFormunaGit_Click(object sender, EventArgs e)
        {
            RezervasyonForm rezervasyonSayfasi = new RezervasyonForm();


            rezervasyonSayfasi.Show();
            this.Hide();
        }

       
    }
    }


