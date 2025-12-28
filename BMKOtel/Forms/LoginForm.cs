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
      //  private object txtPassword;

        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnGiris_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();

            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;


            if (kullaniciAdi == "admin" && sifre == "123456")
            {
                MessageBox.Show("Giriş başarılı");


                if (kullaniciAdi == "Bella" && sifre == "98765")
                {
                    MessageBox.Show("Giriş başarılı");


               //     MainForm mainForm = new MainForm();
               // mainForm.Show();
               // this.Hide();
            }
            else
            {
                // MessageBox.Show("Yanlış kullanıcı adı veya şifre tekrar deneyin");
            }
                if (kullaniciAdi == "yonetici" && sifre == "853666")
                {
                    MessageBox.Show("Giriş başarılı");
                }
                else
                {
                    //MessageBox.Show("Yanlış kullanıcı adı veya şifre tekrar deneyin");
                }
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kayıt olma formu açılacak!");

        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
          // if (txtPassword.Text == "admin123") // veya veritabanı kontrolü
            {
               // this.Hide(); // Login formunu gizle

              //  MainForm mainForm = new MainForm();
              //  mainForm.Show(); // Modal olmayan gösterim
                                 // veya: mainForm.ShowDialog(); // Modal gösterim

                // Login formunu kapat
             //   this.Close();
          // }
           // else
          //  {
           //    MessageBox.Show("Hatalı şifre!");
          }

        }
    }
}

