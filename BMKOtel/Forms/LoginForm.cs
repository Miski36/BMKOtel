using BMKOtel.Forms;
using System;
using System.Drawing;
using BMKOtel.Business;
using System.Windows.Forms;
using BMKOtel.Data_Access;

namespace BMKOtel.Forms
{
    public partial class LoginForm : Form
    {

        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;

            if (kullaniciAdi == "admin" && sifre == "123456")
            {
                MessageBox.Show("Giriş başarılı!");
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else if (kullaniciAdi == "Bella" && sifre == "98765")
            {
                MessageBox.Show("Giriş başarılı!");
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else if (kullaniciAdi == "yonetici" && sifre == "853666")
            {
                MessageBox.Show("Giriş başarılı!");
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Yanlış kullanıcı adı veya şifre! Tekrar deneyin.");
            }
        }
        private void btnKayit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kayıt olma formu açılacak!");

        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
            {
               
          }

        }
    }
}

