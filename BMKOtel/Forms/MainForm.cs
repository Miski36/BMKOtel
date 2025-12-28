using BMKOtel.Forms;
using BMKOtel.Business;
using BMKOtel.Entities;
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace BMKOtel.Forms
{
    public partial class MainForm : Form
    {
        private int selectedOdaNo;

        public MainForm()
        {
            try
            {
                InitializeComponent();
                MessageBox.Show("InitializeComponent başarılı!");

                // Kontroller sayısını kontrol et
                MessageBox.Show($"Formda {this.Controls.Count} kontrol var");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}");
            }
        
            // Form yüklendiğinde tarih saat göster
            lblTarihSaat.Text = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss");
            // Tarih saati her saniye güncelle
            Timer timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) =>
            {
                lblTarihSaat.Text = DateTime.Now.ToString("dd MMMM yyyy dddd HH:mm:ss");
            };
            timer.Start();

            // MainForm.cs - CreateTabControl metodunun içinde Müşteri İşlemleri kısmı:

            // === 1. MÜŞTERİ İŞLEMLERİ SEKMESİ ===
            TabPage tabMusteri = new TabPage();
            tabMusteri.Text = "📋 MÜŞTERİ İŞLEMLERİ";
            tabMusteri.BackColor = Color.White;

            // SOL PANEL: Müşteri Bilgileri
            Panel panelMusteriBilgi = new Panel();
            panelMusteriBilgi.Size = new Size(400, 470);
            panelMusteriBilgi.Location = new Point(10, 10);
            panelMusteriBilgi.BorderStyle = BorderStyle.FixedSingle;

            // Panel Başlığı
            Label lblMusteriBaslik = new Label();
            lblMusteriBaslik.Text = "MÜŞTERİ BİLGİLERİ";
            lblMusteriBaslik.Size = new Size(300, 40);
            lblMusteriBaslik.Location = new Point(50, 10);
            lblMusteriBaslik.TextAlign = ContentAlignment.MiddleCenter;
            panelMusteriBilgi.Controls.Add(lblMusteriBaslik);

            int yPos = 60;

            // Kontrolleri CLASS SEVİYESİNDE tanımla (üstte tanımla)
            TextBox txtAd = new TextBox();
            TextBox txtSoyad = new TextBox();
            TextBox txtTC = new TextBox();
            TextBox txtOdaNo = new TextBox();
            TextBox txtFiyat = new TextBox();
            ComboBox cmbOdaTipi = new ComboBox();
            DateTimePicker dtpGiris = new DateTimePicker();
            DateTimePicker dtpCikis = new DateTimePicker();

            // Ad
            Label lblAd = new Label();
            lblAd.Text = "Ad:";
            lblAd.Size = new Size(90, 25);
            lblAd.Location = new Point(20, yPos);
            panelMusteriBilgi.Controls.Add(lblAd);

            txtAd.Name = "txtAd";
            txtAd.Size = new Size(250, 25);
            txtAd.Location = new Point(120, yPos);
            panelMusteriBilgi.Controls.Add(txtAd);

            yPos += 40;

            // Soyad
            Label lblSoyad = new Label();
            lblSoyad.Text = "Soyad:";
            lblSoyad.Size = new Size(90, 25);
            lblSoyad.Location = new Point(20, yPos);
            panelMusteriBilgi.Controls.Add(lblSoyad);

            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(250, 25);
            txtSoyad.Location = new Point(120, yPos);
            panelMusteriBilgi.Controls.Add(txtSoyad);

            yPos += 40;

            // TC
            Label lblTC = new Label();
            lblTC.Text = "TC:";
            lblTC.Size = new Size(90, 25);
            lblTC.Location = new Point(20, yPos);
            panelMusteriBilgi.Controls.Add(lblTC);

            txtTC.Name = "txtTC";
            txtTC.Size = new Size(250, 25);
            txtTC.Location = new Point(120, yPos);
            panelMusteriBilgi.Controls.Add(txtTC);

            yPos += 40;

            // Oda Tipi
            Label lblOdaTipi = new Label();
            lblOdaTipi.Text = "Oda Tipi:";
            lblOdaTipi.Size = new Size(90, 25);
            lblOdaTipi.Location = new Point(20, yPos);
            panelMusteriBilgi.Controls.Add(lblOdaTipi);

            cmbOdaTipi.Name = "cmbOdaTipi";
            cmbOdaTipi.Size = new Size(250, 25);
            cmbOdaTipi.Location = new Point(120, yPos);
            cmbOdaTipi.Items.AddRange(new object[] { "Tek Kişi", "Çift Kişi", "Aile Odası", "Suit" });
            panelMusteriBilgi.Controls.Add(cmbOdaTipi);

            yPos += 40;

            // Oda No
            Label lblOdaNo = new Label();
            lblOdaNo.Text = "Oda No:";
            lblOdaNo.Size = new Size(90, 25);
            lblOdaNo.Location = new Point(20, yPos);
            panelMusteriBilgi.Controls.Add(lblOdaNo);

            txtOdaNo.Name = "txtOdaNo";
            txtOdaNo.Size = new Size(250, 25);
            txtOdaNo.Location = new Point(120, yPos);
            panelMusteriBilgi.Controls.Add(txtOdaNo);

            yPos += 40;

            // Fiyat
            Label lblFiyat = new Label();
            lblFiyat.Text = "Fiyat:";
            lblFiyat.Size = new Size(90, 25);
            lblFiyat.Location = new Point(20, yPos);
            panelMusteriBilgi.Controls.Add(lblFiyat);

            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(250, 25);
            txtFiyat.Location = new Point(120, yPos);
            panelMusteriBilgi.Controls.Add(txtFiyat);

            yPos += 40;

            // Giriş Tarihi
            Label lblGiris = new Label();
            lblGiris.Text = "Giriş Tarihi:";
            lblGiris.Size = new Size(90, 25);
            lblGiris.Location = new Point(20, yPos);
            panelMusteriBilgi.Controls.Add(lblGiris);

            dtpGiris.Name = "dtpGiris";
            dtpGiris.Size = new Size(250, 25);
            dtpGiris.Location = new Point(120, yPos);
            dtpGiris.Value = DateTime.Now;
            panelMusteriBilgi.Controls.Add(dtpGiris);

            yPos += 40;

            // Çıkış Tarihi
            Label lblCikis = new Label();
            lblCikis.Text = "Çıkış Tarihi:";
            lblCikis.Size = new Size(90, 25);
            lblCikis.Location = new Point(20, yPos);
            panelMusteriBilgi.Controls.Add(lblCikis);

            dtpCikis.Name = "dtpCikis";
            dtpCikis.Size = new Size(250, 25);
            dtpCikis.Location = new Point(120, yPos);
            dtpCikis.Value = DateTime.Now.AddDays(1);
            panelMusteriBilgi.Controls.Add(dtpCikis);

            yPos += 50;

            // SAĞ PANEL: Müşteri Listesi (ÖNCE BUNU OLUŞTUR)
            Panel panelMusteriListe = new Panel();
            panelMusteriListe.Size = new Size(700, 470);
            panelMusteriListe.Location = new Point(420, 10);
            panelMusteriListe.BorderStyle = BorderStyle.FixedSingle;

            // DataGridView'i SAĞ PANELE ekle
            DataGridView dgvMusteriler = new DataGridView();
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(670, 400);
            dgvMusteriler.Location = new Point(15, 60);

            // Sütunları ekle
            dgvMusteriler.Columns.Add("Ad", "Ad");
            dgvMusteriler.Columns.Add("Soyad", "Soyad");
            dgvMusteriler.Columns.Add("TC", "TC");
            dgvMusteriler.Columns.Add("OdaTipi", "Oda Tipi");
            dgvMusteriler.Columns.Add("OdaNo", "Oda No");
            dgvMusteriler.Columns.Add("Fiyat", "Fiyat");
            dgvMusteriler.Columns.Add("Giris", "Giriş");
            dgvMusteriler.Columns.Add("Cikis", "Çıkış");




            dgvMusteriler.Rows.Add("Ahmet", "Yılmaz", "12345678901", "Çift Kişi", "101", "500", DateTime.Now.ToShortDateString(), DateTime.Now.AddDays(3).ToShortDateString());
            dgvMusteriler.Rows.Add("Mehmet", "Kaya", "23456789012", "Tek Kişi", "202", "300", DateTime.Now.ToShortDateString(), DateTime.Now.AddDays(2).ToShortDateString());

            panelMusteriListe.Controls.Add(dgvMusteriler);
            tabMusteri.Controls.Add(panelMusteriListe);

            // ŞİMDİ BUTONLARI EKLE

            // Kaydet Butonu
           // Button btnKaydet = new Button();
           // btnKaydet.Name = "btnKaydet";
           // btnKaydet.Text = "Kaydet";
           // btnKaydet.Size = new Size(100, 35);
           // btnKaydet.Location = new Point(50, yPos);
           // btnKaydet.Click += (s, e) =>
            {
                // VALİDASYON KONTROLLERİ
                if (string.IsNullOrEmpty(txtAd.Text))
                {
                    MessageBox.Show("Ad giriniz!");
                    return;
                }

                if (string.IsNullOrEmpty(txtSoyad.Text))
                {
                    MessageBox.Show("Soyad giriniz!");
                    return;
                }

                if (string.IsNullOrEmpty(txtTC.Text) || txtTC.Text.Length != 11)
                {
                    MessageBox.Show("11 haneli TC giriniz!");
                    return;
                }

                if (cmbOdaTipi.SelectedIndex == -1)
                {
                    MessageBox.Show("Oda tipi seçiniz!");
                    return;
                }

                if (string.IsNullOrEmpty(txtOdaNo.Text))
                {
                    MessageBox.Show("Oda no giriniz!");
                    return;
                }

                // Müşteriyi DataGridView'e EKLE
                dgvMusteriler.Rows.Add(
                    txtAd.Text,
                    txtSoyad.Text,
                    txtTC.Text,
                    cmbOdaTipi.SelectedItem.ToString(),
                    txtOdaNo.Text,
                    txtFiyat.Text + " ₺",
                    dtpGiris.Value.ToShortDateString(),
                    dtpCikis.Value.ToShortDateString()
                );

                MessageBox.Show("Müşteri kaydedildi! DataGridView'de görünüyor.");
            };
            panelMusteriBilgi.Controls.Add(btnKaydet);

            // Temizle Butonu
            Button btnTemizle = new Button();
            btnTemizle.Text = "Temizle";
            btnTemizle.Size = new Size(100, 35);
            btnTemizle.Location = new Point(160, yPos);
            btnTemizle.Click += (s, e) =>
            {
                txtAd.Clear();
                txtSoyad.Clear();
                txtTC.Clear();
                txtOdaNo.Clear();
                txtFiyat.Clear();
                cmbOdaTipi.SelectedIndex = -1;
                dtpGiris.Value = DateTime.Now;
                dtpCikis.Value = DateTime.Now.AddDays(1);
                MessageBox.Show("Form temizlendi!");
            };
            panelMusteriBilgi.Controls.Add(btnTemizle);

            // Sil Butonu
            Button btnSil = new Button();
            btnSil.Text = "Sil";
            btnSil.Size = new Size(100, 35);
            btnSil.Location = new Point(270, yPos);
            btnSil.Click += (s, e) =>
            {
                if (dgvMusteriler.SelectedRows.Count > 0)
                {
                    string ad = dgvMusteriler.SelectedRows[0].Cells["Ad"].Value.ToString();
                    string soyad = dgvMusteriler.SelectedRows[0].Cells["Soyad"].Value.ToString();
                    string TC = dgvMusteriler.SelectedRows[0].Cells["TC"].Value.ToString();
                    string OdaTipi = dgvMusteriler.SelectedRows[0].Cells["Oda Tipi"].Value.ToString();
                    string OdaNo = dgvMusteriler.SelectedRows[0].Cells["Oda No"].Value.ToString();
                    string GirişTarihi = dgvMusteriler.SelectedRows[0].Cells["Giriş Tarihi"].Value.ToString();
                    string  ÇıkışTarihi = dgvMusteriler.SelectedRows[0].Cells["Çıkış Tarihi"].Value.ToString();




                    DialogResult result = MessageBox.Show(
                        $"{ad} {soyad} müşterisini silmek istediğinize emin misiniz?",
                        "Silme Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        dgvMusteriler.Rows.Remove(dgvMusteriler.SelectedRows[0]);
                        MessageBox.Show("Müşteri silindi!");
                    }
                }
                else
                {
                    MessageBox.Show("Önce silmek istediğiniz müşteriyi seçin!");
                }
            };
            panelMusteriBilgi.Controls.Add(btnSil);

            // SOL PANELİ SEKMEE EKLE
            tabMusteri.Controls.Add(panelMusteriBilgi);
           //TabPage oluştur
TabPage tabPageMusteri = new TabPage();
            tabPageMusteri.Text = "Müşteri İşlemleri";

            // TabControl'e ekle
            tabControlMain.TabPages.Add(tabPageMusteri);
            // SEKMEEYİ TABCONTROL'E EKLE
            //tabControlMain.TabPages.Add(tabMusteri);
            //this.tabControlMain = tabControl;
        }

        
        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void müşteriListesiToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
           Customer TC = new Customer();
            {
                txtAd.Clear();
                txtSoyad.Clear();
                txtTC.Clear();
                cmbOdaTipi.SelectedIndex = -1;
                int.Parse(txtOdaNo.Text);
                decimal.Parse(txtFiyat.Text);

                //Validasyon
                if (string.IsNullOrEmpty(txtAd.Text))
                {
                    MessageBox.Show("Ad giriniz!");
                    return;
                }

                if (string.IsNullOrEmpty(txtSoyad.Text))
                {
                    MessageBox.Show("Soyad giriniz!");
                    return;
                }

                if (string.IsNullOrEmpty(txtTC.Text) || txtTC.Text.Length != 11)
                {
                    MessageBox.Show("11 haneli TC giriniz!");
                    return;
                }

                if (cmbOdaTipi.SelectedIndex == -1)
                {
                    MessageBox.Show("Oda tipi seçiniz!");
                    return;
                }
            }
        }

                // DataGridView'e ekle

                // var dgv = sender;
                //dgv.Rows.Clear();
                //DataGridView dgvCustomers = dataGridView1;
                //dgvCustomers.Rows.Clear();
                private void MainForm_Load(object sender, EventArgs e)
        {
            // TabPage oluştur
            TabPage tabPageMusteri = new TabPage();
            tabPageMusteri.Text = "Müşteri İşlemleri";

            // TabControl'e ekle
            tabControlMain.TabPages.Add(tabPageMusteri);
        }
       

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTC.Clear();
            txtOdaNo.Clear();
            txtFiyat.Clear();
            cmbOdaTipi.SelectedIndex = -1;
            dtpGiris.Value = DateTime.Now;
            dtpCikis.Value = DateTime.Now.AddDays(1);
        }
        


        private void yeniMüşteriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Yeni müşteri ekleme formu aç
            MessageBox.Show("Yeni müşteri formu açılacak");
        }


        //private void MainForm_Load(object sender, EventArgs e)
       // {

       // }

        private void tabControlMaın_Click(object sender, EventArgs e)
        {

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
            }
            else
            {
                MessageBox.Show("Önce bir müşteri seçin!");
            }
        }
      
        private void LoadRooms()
        {
            throw new NotImplementedException();
        }

        private void btnOdaEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Validasyon
                if (string.IsNullOrWhiteSpace(txtOdaNo.Text))
                {
                    MessageBox.Show("Oda numarası boş olamaz!", "Uyarı");
                    return;
                }

                // Yeni oda oluştur
                Room newRoom = new Room
                {
                    OdaNo = txtOdaNo.Text,
                    OdaTipi = comboBox1.Text,
                    OdaDurumu = cmbOdaDurumu.SelectedItem.ToString() == "Dolu"
                   // OdaDurumu = cmbOdaDurumu.Text == "true"

                };

                // Veritabanına ekle
                bool success = RoomService.AddRooms(newRoom);

                if (success)
                {
                    MessageBox.Show("Oda başarıyla eklendi!", "Başarılı");
                    LoadRooms(); // Listeyi yenile
                    //ClearForm(); // Formu temizle
                }
                else
                {
                    MessageBox.Show("Oda eklenemedi!", "Hata");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Fiyat ve kapasite sayısal değer olmalıdır!", "Hata");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata");
            }
        }

        private void btnOdaGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedOdaNo == 0)
                {
                    MessageBox.Show("Lütfen güncellenecek bir oda seçin!", "Uyarı");
                    return;
                }

                // Güncellenecek oda
                Room room = new Room
                {
                
                    OdaNo = txtOdaNo.Text,
                    OdaTipi = comboBox1.Text,
                    OdaDurumu = cmbOdaDurumu.SelectedItem.ToString() == "Dolu"
                   
                };

                // Güncelle
                bool success = RoomService.UpdateRoom(room);

                if (success)
                {
                    MessageBox.Show("Oda başarıyla güncellendi!", "Başarılı");
                    LoadRooms(); // Listeyi yenile
                   // ClearForm(); // Formu temizle
                    selectedOdaNo = 0;
                }
                else
                {
                    MessageBox.Show("Güncelleme başarısız!", "Hata");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Fiyat ve kapasite sayısal değer olmalıdır!", "Hata");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata");
            }
        }

        private void btnOdaSil_Click(object sender, EventArgs e)
        {
            if(selectedOdaNo == 0)
            {
                MessageBox.Show("Lütfen silinecek bir oda seçin!", "Uyarı");
                return;
            }

            // Onay sorusu
            DialogResult result = MessageBox.Show(
                "Bu odayı silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool success = RoomService.DeleteRoom(selectedOdaNo);

                if (success)
                {
                    MessageBox.Show("Oda başarıyla silindi!", "Başarılı");
                    LoadRooms(); // Listeyi yenile
                    //ClearForm(); // Formu temizle
                    selectedOdaNo = 0;
                }
                else
                {
                    MessageBox.Show("Silme işlemi başarısız!", "Hata");
                }
            }
        }
    }
    }
   

    //  private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
    //{
    //    Application.Exit();
    // }



