using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestorantOtomasyon25B
{
    public partial class FormOdeme : Form
    {
        public FormOdeme()
        {
            InitializeComponent();
        }

        DbRestorant25BEntities db = new DbRestorant25BEntities();
        public int gelenadisyonid;
        public int gelenmasano;
        public decimal gelentutar;
        public decimal odeneceknakit;

        private void FormOdeme_Load(object sender, EventArgs e)
        {
            label5.Text = gelenmasano.ToString();
            label6.Text = gelenadisyonid.ToString();
            label7.Text = gelentutar.ToString();
        }

        private void BNX_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (b.Text == "<") //son karakteri sil
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
            else if (b.Text == "OK")
            {
                odeneceknakit=Convert.ToDecimal(textBox1.Text);

                Form1 f = new Form1();
                f.label19.Text = textBox1.Text;
                f.Show();


                //kayıt işlemi ....hesap ödenecek
                //if (textBox1.Text!=null)
                //{
                //    //eğer masa sipariş ödeniyorsa
                //    if (gelenmasano!= 999)  //MASA SİPARİŞ
                //    {
                //        //1- hesapödeme tablosuna kaydet
                //        hesapode(4);

                //        // 2-masanın durumu B olarak değişmeli
                //        int masano = gelenmasano;

                //        var masabul = db.TBLMASA.Where(x => x.MASAID == masano).FirstOrDefault();
                //        masabul.DURUM = "B";
                //        db.SaveChanges();

                //        // 3-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                //        int adisyonid = gelenadisyonid;
                //        var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonid).FirstOrDefault();

                //        adisyonbul.DURUM = true;
                //        db.SaveChanges();
                //        MessageBox.Show(gelenmasano + ". Masanın Ödemesi Yapıldı!");
                //    }
                //    else   //Paket sipariş ise
                //    {
                //        //1- hesapödeme tablosuna kaydet
                //        hesapode(4);

                //        // 2-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                //        int adisyonidd = gelenadisyonid;
                //        var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonidd).FirstOrDefault();
                //        adisyonbul.DURUM = true;
                //        db.SaveChanges();
                //        MessageBox.Show("Paket Sipariş Ödemesi Yapıldı!");
                //    }
                //    masagoster();
                //    masarenklendir();
                //}

            }
            else
            {
                textBox1.Text = textBox1.Text + b.Text;
            }
        }

        //public void hesapode()
        //{
        //    //1- hesapödeme tablosuna kaydedilecek

        //    TBLHESAPODEME yh = new TBLHESAPODEME();
        //    yh.ADISYONID = gelenadisyonid;
        //    yh.ODEMETURID = 3;
        //    yh.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
        //    yh.KDVTUTAR = 0;
        //    yh.INDIRIM = Convert.ToDecimal(textBox1.Text);
        //    yh.TOPLAMTUTAR = gelentutar;
        //    yh.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
        //    yh.MUSTERIID = int.Parse(lblmusterino.Text);
        //    yh.DURUM = true;
        //    db.TBLHESAPODEME.Add(yh);
        //    db.SaveChanges();
        //}

    }
}
