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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DbRestorant25BEntities db = new DbRestorant25BEntities();
        private void Form1_Load(object sender, EventArgs e)
        {
            masagoster();
            kategorigoster();
            masarenklendir();
        }

        Button[] masa = new Button[100];
        void masagoster() // masa göster
        {
            flowLayoutPanel1.Controls.Clear();

            for (int i = 1; i < db.TBLMASA.Count(); i++)
            {
                masa[i] = new Button();
                masa[i].Size = new Size(75, 40);
                masa[i].Location = new Point(i * 30 + 20, i * 35 + 30);
                masa[i].Text = i.ToString();
                masa[i].Name = "ms" + i.ToString();
                masa[i].BackColor = Color.White;
                masa[i].ForeColor = Color.Red;
                masa[i].Font = new Font("verdana", 10, FontStyle.Bold);
                flowLayoutPanel1.Controls.Add(masa[i]);
                masa[i].Click += masa_Click;
            }
        }

        private void masa_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            int secilenmasaID = Convert.ToInt32(b.Text);

            lblmasano.Text = secilenmasaID.ToString();

            if (b.BackColor == Color.Green)  //o zaman dolu masadır
            {
                masasiparisgetir(secilenmasaID);
            }
            else
            {
                dataGridView3.DataSource = null;
            }

            dataGridView1.DataSource = null;
        }

        Button[] ktg = new Button[100];

        void kategorigoster()
        {
            flowLayoutPanel2.Controls.Clear();

            var kategoriler = (from x in db.TBLKATEGORI
                               where x.DURUM == true
                               select new
                               {
                                   x.KATEGORIID,
                                   x.KATEGORIADI
                               }).ToList();

            int i = 1;
            foreach (var x in kategoriler)
            {
                ktg[i] = new Button();
                ktg[i].Size = new Size(120, 45);
                ktg[i].Location = new Point(i * 30 + 20, i * 35 + 30);
                ktg[i].Text = x.KATEGORIADI;
                ktg[i].Name = "ktg" + x.KATEGORIID;
                flowLayoutPanel2.Controls.Add(ktg[i]);
                ktg[i].BackColor = Color.Red;
                ktg[i].ForeColor = Color.White;
                ktg[i].Font = new Font("verdana", 10, FontStyle.Bold);
                ktg[i].Click += ktg_Click;
            }
        }

        private void ktg_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            int secilenkategoriID = Convert.ToInt32(b.Name.ToString().Substring(3, b.Name.Length - 3));

            //seçilen kategoriye ait ürünler datagridview de listelensin

            var urunler = (from x in db.TBLURUN
                           where x.DURUM == true && x.KATEGORIID == secilenkategoriID
                           select new
                           {
                               x.URUNID,
                               x.URUNAD,
                               x.FIYAT
                           }).ToList();
            dataGridView1.DataSource = urunler;
            dataGridView1.Font = new Font("verdana", 10, FontStyle.Bold);
            dataGridView1.ForeColor = Color.Green;
            dataGridView1.Columns[0].Width = 50;
            dataGridView1.Columns[2].Width = 75;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Columns[1].HeaderText = "ÜRÜN";
            dataGridView1.Columns[0].HeaderText = "KOD";

        }

        void masarenklendir()
        {
            List<string> dolumasalar = (from x in db.TBLMASA
                                        where x.DURUM == "D" && x.MASAID != 999
                                        select x.MASAID.ToString()).ToList();
            // 1 4 6 vb.

            List<string> bosmasalar = (from x in db.TBLMASA
                                       where x.DURUM == "B" && x.MASAID != 999
                                       select x.MASAID.ToString()).ToList();
            // 2 3 vb.

            List<string> rezerveler = (from x in db.TBLMASA
                                       where x.DURUM == "R" && x.MASAID != 999
                                       select x.MASAID.ToString()).ToList();
            // 8 9 vb.

            if (dolumasalar.Count > 0)
            {
                foreach (var a in dolumasalar)
                {
                    int no = int.Parse(a);
                    masa[no].BackColor = Color.Green;
                    masa[no].ForeColor = Color.White;
                }
            }

            if (bosmasalar.Count > 0)
            {
                foreach (var a in bosmasalar)
                {
                    int no = int.Parse(a);
                    masa[no].BackColor = Color.Red;
                    masa[no].ForeColor = Color.White;
                }
            }

            if (rezerveler.Count > 0)
            {
                foreach (var a in rezerveler)
                {
                    int no = int.Parse(a);
                    masa[no].BackColor = Color.Orange;
                    masa[no].ForeColor = Color.White;
                    masa[no].Text = no + "(R)";
                }
            }
        }


        int sayac = 0;
        bool varmi = false;
        int indis;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //tıkladığımız ürünü listviewe atalım
            if (lblmasano.Text == "0")
            {
                MessageBox.Show("Önce masa seçmelisiniz!!!");
            }
            else
            {
                if (listView1.Items.Count == 0) //atılan ilk ürünse
                {
                    int secilenurun = dataGridView1.SelectedCells[0].RowIndex;

                    sayac = listView1.Items.Count;

                    listView1.Items.Add(dataGridView1.Rows[secilenurun].Cells[1].Value.ToString());//ürünadı

                    listView1.Items[sayac].SubItems.Add(dataGridView1.Rows[secilenurun].Cells[2].Value.ToString());//fiyat

                    listView1.Items[sayac].SubItems.Add(dataGridView1.Rows[secilenurun].Cells[0].Value.ToString());//ID

                    listView1.Items[sayac].SubItems.Add("1");//1

                    sayac++;
                }
                else //adisyondaki ilk ürün değilse atılan ürün kontrol edilecek
                {
                    int secilen = dataGridView1.SelectedCells[0].RowIndex;
                    int secilenurunID = Convert.ToInt32(dataGridView1.Rows[secilen].Cells[0].Value.ToString());

                    //bu ürün daha önce eklenmiş mi

                    for (int i = 0; i < listView1.Items.Count; i++)
                    {
                        if (Convert.ToInt32(listView1.Items[i].SubItems[2].Text) == secilenurunID)
                        {
                            varmi = true;
                            indis = i;
                            break;
                        }
                        else
                        {
                            varmi = false;
                        }
                    }

                    if (varmi == true)     //olan üründen eklendiyse adeti 1 artır
                    {
                        int adet = int.Parse(listView1.Items[indis].SubItems[3].Text);

                        listView1.Items[indis].SubItems[3].Text = "" + (adet + 1);
                    }
                    else  //ilk defa ekleniyorsa
                    {
                        sayac = listView1.Items.Count;


                        listView1.Items.Add(dataGridView1.Rows[secilen].Cells[1].Value.ToString());//ürünadı

                        listView1.Items[sayac].SubItems.Add(dataGridView1.Rows[secilen].Cells[2].Value.ToString());//fiyat

                        listView1.Items[sayac].SubItems.Add(dataGridView1.Rows[secilen].Cells[0].Value.ToString());//ID

                        listView1.Items[sayac].SubItems.Add("1");//1

                        sayac++;
                    }
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (lblmasano.Text != "999")// o zaman masa siparişidir
            {
                //bu masaya ilk siparişte gidebilir ya da öncekilere eklemede yapılabilir

                var masabul = db.TBLMASA.Find(int.Parse(lblmasano.Text));

                if (masabul.DURUM == "B")  //o zaman ilk sipariştir
                {
                    // 1. MASA nın Durumu D olarak güncellenecek

                    masabul.DURUM = "D";
                    db.SaveChanges();

                    // 2. Adisyon Ekle,

                    TBLADISYON ya = new TBLADISYON();
                    ya.SERVISTURNO = 1;
                    ya.PERSONELID = 1;
                    ya.MASAID = masabul.MASAID;
                    ya.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                    ya.DURUM = false;   //ödenmedi anlamında
                    db.TBLADISYON.Add(ya);
                    db.SaveChanges();

                    // 3. Satışlar tablosuna kaydedilmeli

                    int ensonkaydedilenadisyonID = db.TBLADISYON.OrderByDescending(x => x.ADISYONID).FirstOrDefault().ADISYONID;

                    //bu adisyondaki her ürün satış tablosuna ayrı ayrı kaydedilecek

                    if (listView1.Items.Count > 0) //sipariş verildiyse
                    {
                        for (int i = 0; i < listView1.Items.Count; i++)
                        {
                            TBLSATIS ys = new TBLSATIS();
                            ys.ADISYON = ensonkaydedilenadisyonID;
                            ys.URUNID = int.Parse(listView1.Items[i].SubItems[2].Text);
                            ys.MASAID = int.Parse(lblmasano.Text);
                            ys.ADET = int.Parse(listView1.Items[i].SubItems[3].Text);
                            ys.DURUM = true;
                            db.TBLSATIS.Add(ys);
                            db.SaveChanges();
                        }
                        MessageBox.Show(masabul.MASAID + " . Masanın Siparişi Kaydedildi");
                        masarenklendir();
                        listView1.Items.Clear();
                    }

                }

                else if (masabul.DURUM == "D") //siparişler olan adisyona ilave edilecek
                {
                    // önce bu masanın adisyonunu bulalım
                    int masano = int.Parse(lblmasano.Text);

                    var mevcutadisyon = db.TBLADISYON.Where(x => x.MASAID == masano && x.DURUM == false).FirstOrDefault();

                    int mevcutadisyonID = mevcutadisyon.ADISYONID;

                    //listviewdeki yeni siparişler satış tablosuna kaydedilecek

                    if (listView1.Items.Count > 0) //sipariş verildiyse
                    {
                        for (int i = 0; i < listView1.Items.Count; i++)
                        {
                            TBLSATIS ys = new TBLSATIS();
                            ys.ADISYON = mevcutadisyonID;
                            ys.URUNID = int.Parse(listView1.Items[i].SubItems[2].Text);
                            ys.MASAID = int.Parse(lblmasano.Text);
                            ys.ADET = int.Parse(listView1.Items[i].SubItems[3].Text);
                            ys.DURUM = true;
                            db.TBLSATIS.Add(ys);
                            db.SaveChanges();
                        }
                        listView1.Items.Clear();
                        masasiparisgetir(masano);
                    }
                }
            }



            else // paket sipariş ise
            {
                // 1- yeni adisyon açılacak
                TBLADISYON ya = new TBLADISYON();
                ya.SERVISTURNO = 2;
                ya.PERSONELID = 1;
                ya.MASAID = 999;
                ya.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                ya.DURUM = false;
                db.TBLADISYON.Add(ya);
                db.SaveChanges();

                // 2- Bu adisyondaki ürünler satış tablosuna kaydedilmeli. Bunun için son Adisyon kaydının ID sine ihtiyaç var

                var sonadisyon = db.TBLADISYON.OrderByDescending(x => x.ADISYONID).FirstOrDefault();

                int sonAdisyonID = sonadisyon.ADISYONID;

                // şimdi listviewdekileri satış tablosuna kaydedelim

                if (listView1.Items.Count > 0) //sipariş verildiyse
                {
                    for (int i = 0; i < listView1.Items.Count; i++)
                    {
                        TBLSATIS ys = new TBLSATIS();
                        ys.ADISYON = sonAdisyonID;
                        ys.URUNID = int.Parse(listView1.Items[i].SubItems[2].Text);
                        ys.MASAID = int.Parse(lblmasano.Text);
                        ys.ADET = int.Parse(listView1.Items[i].SubItems[3].Text);
                        ys.DURUM = true;
                        db.TBLSATIS.Add(ys);
                        db.SaveChanges();
                    }
                    MessageBox.Show("Paket Siparişiniz Kaydedildi. Lütfen Ödemeye Geçiniz");
                    listView1.Items.Clear();

                    // 3- Bu paket sipariş özeti listelensin

                    var bupakettekisiparisler = (from x in db.TBLSATIS
                                                 where x.ADISYON == sonAdisyonID
                                                 select new
                                                 {
                                                     x.ID,
                                                     x.TBLURUN.URUNAD,
                                                     fiyat = x.TBLURUN.FIYAT,
                                                     x.ADET,
                                                     x.ADISYON,
                                                     Ara_Toplam = x.TBLURUN.FIYAT * x.ADET
                                                 });
                    dataGridView3.DataSource = bupakettekisiparisler.ToList();

                    lblaratoplam.Text = bupakettekisiparisler.Sum(x => x.Ara_Toplam).ToString();

                    lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();

                    lbladisyonID.Text = sonAdisyonID.ToString();
                }
            }
        }

        public void masasiparisgetir(int masano)
        {
            //bu masanın ödenmemiş adisyonu varmı
            var adisyonbul = db.TBLADISYON.Where(x => x.MASAID == masano && x.DURUM == false).FirstOrDefault();

            int buadisyonID = adisyonbul.ADISYONID;

            if (adisyonbul != null) //ödenmemiş adisyon varsa
            {
                //o zaman bu adisyondaki ürünleri listele
                var dahaoncekisiparisleri = (from x in db.TBLSATIS
                                             where x.ADISYON == buadisyonID
                                             select new
                                             {
                                                 x.ID,
                                                 x.TBLURUN.URUNAD,
                                                 fiyat = x.TBLURUN.FIYAT,
                                                 x.ADET,
                                                 x.ADISYON,
                                                 Ara_Toplam = x.TBLURUN.FIYAT * x.ADET
                                             });
                dataGridView3.DataSource = dahaoncekisiparisleri.ToList();

                lblaratoplam.Text = dahaoncekisiparisleri.Sum(x => x.Ara_Toplam).ToString();

                lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
                dataGridView3.Columns[0].Width = 70;
                dataGridView3.Columns[1].Width = 120;

                lbladisyonID.Text= buadisyonID.ToString();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            lblmasano.Text = "999";
        }

        public void hesapode(int odemeturno)
        {
            //1- hesapödeme tablosuna kaydedilecek

            TBLHESAPODEME yh = new TBLHESAPODEME();
            yh.ADISYONID = int.Parse(lbladisyonID.Text);
            yh.ODEMETURID = odemeturno;
            yh.ARATOPLAM=Convert.ToDecimal(lblaratoplam.Text);
            yh.KDVTUTAR = 0;
            yh.INDIRIM = Convert.ToDecimal(textBox1.Text);
            yh.TOPLAMTUTAR=Convert.ToDecimal(lbltoplamfiyat.Text);
            yh.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            yh.MUSTERIID=int.Parse(lblmusterino.Text);
            yh.DURUM = true;
            db.TBLHESAPODEME.Add(yh);
            db.SaveChanges();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //eğer masa sipariş ödeniyorsa
            if (lblmasano.Text!="999")  //MASA SİPARİŞ
            {
                //1- hesapödeme tablosuna kaydet
                hesapode(1);

                // 2-masanın durumu B olarak değişmeli
                int masano = int.Parse(lblmasano.Text);
               
                var masabul=db.TBLMASA.Where(x=>x.MASAID==masano).FirstOrDefault();
                masabul.DURUM = "B";
                db.SaveChanges();

                // 3-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                int adisyonid = int.Parse(lbladisyonID.Text);
                var adisyonbul=db.TBLADISYON.Where(x=>x.ADISYONID==adisyonid).FirstOrDefault();

                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show(lblmasano.Text + ". Masanın Ödemesi Yapıldı!");
            }
            else   //Paket sipariş ise
            {
                //1- hesapödeme tablosuna kaydet
                hesapode(1);

                // 2-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                int adisyonidd = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID ==adisyonidd).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Paket Sipariş Ödemesi Yapıldı!");
            }
            masagoster();
            masarenklendir();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //eğer masa sipariş ödeniyorsa
            if (lblmasano.Text != "999")  //MASA SİPARİŞ
            {
                //1- hesapödeme tablosuna kaydet
                hesapode(2);

                // 2-masanın durumu B olarak değişmeli
                int masano = int.Parse(lblmasano.Text);

                var masabul = db.TBLMASA.Where(x => x.MASAID == masano).FirstOrDefault();
                masabul.DURUM = "B";
                db.SaveChanges();

                // 3-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                int adisyonid = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonid).FirstOrDefault();

                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show(lblmasano.Text + ". Masanın Ödemesi Yapıldı!");
            }
            else   //Paket sipariş ise
            {
                //1- hesapödeme tablosuna kaydet
                hesapode(2);

                // 2-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                int adisyonidd = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonidd).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Paket Sipariş Ödemesi Yapıldı!");
            }
            masagoster();
            masarenklendir();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //eğer masa sipariş ödeniyorsa
            if (lblmasano.Text != "999")  //MASA SİPARİŞ
            {
                //1- hesapödeme tablosuna kaydet
                hesapode(4);

                // 2-masanın durumu B olarak değişmeli
                int masano = int.Parse(lblmasano.Text);

                var masabul = db.TBLMASA.Where(x => x.MASAID == masano).FirstOrDefault();
                masabul.DURUM = "B";
                db.SaveChanges();

                // 3-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                int adisyonid = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonid).FirstOrDefault();

                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show(lblmasano.Text + ". Masanın Ödemesi Yapıldı!");
            }
            else   //Paket sipariş ise
            {
                //1- hesapödeme tablosuna kaydet
                hesapode(4);

                // 2-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                int adisyonidd = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonidd).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Paket Sipariş Ödemesi Yapıldı!");
            }
            masagoster();
            masarenklendir();
        }

        private void sİLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //seçilen satır varmı
            if (listView1.SelectedItems.Count>0)
            {
                //seçili öğeyi al
                ListViewItem secilen = listView1.SelectedItems[0];

                //seçilen öğeyi sil
                listView1.Items.Remove(secilen);
            }
        }

        private void dataGridView3_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.Button==MouseButtons.Right)
                {
                    //bu siparişin TBLSATIŞLAR tablosundan silinmesi gerekir
                    var secilensatirid = dataGridView3.Rows[e.RowIndex].Cells[0].Value;
                    if (secilensatirid!=null)
                    {
                        int id = Convert.ToInt32(secilensatirid);

                        var bulkayit = db.TBLSATIS.Find(id);

                       DialogResult cevap=MessageBox.Show("Bu Kayıt Silinsin mi?","SİPARİŞ SİL",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                        if (cevap==DialogResult.Yes)
                        {
                            db.TBLSATIS.Remove(bulkayit);

                            db.SaveChanges();

                            MessageBox.Show("Kayıt Silindi");

                            masasiparisgetir(Convert.ToInt32(lblmasano.Text));
                        }

                    }

                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //eğer masa sipariş ödeniyorsa
            if (lblmasano.Text != "999")  //MASA SİPARİŞ
            {
                //1- hesapödeme tablosuna kaydet
                decimal odeneceknakit = Convert.ToDecimal(Microsoft.VisualBasic.Interaction.InputBox("Ödenecek nakit miktarını giriniz"));

                //1- hesapödeme tablosuna kaydedilecek

                TBLHESAPODEME yh = new TBLHESAPODEME();
                yh.ADISYONID = int.Parse(lbladisyonID.Text);
                yh.ODEMETURID = 3;
                yh.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
                yh.KDVTUTAR = 0;
                yh.INDIRIM = Convert.ToDecimal(textBox1.Text);
                yh.TOPLAMTUTAR = odeneceknakit;
                yh.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yh.MUSTERIID = int.Parse(lblmusterino.Text);
                yh.DURUM = true;
                db.TBLHESAPODEME.Add(yh);
                db.SaveChanges();

                TBLHESAPODEME yh2 = new TBLHESAPODEME();
                yh2.ADISYONID = int.Parse(lbladisyonID.Text);
                yh2.ODEMETURID = 3;
                yh2.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
                yh2.KDVTUTAR = 0;
                yh2.INDIRIM = Convert.ToDecimal(textBox1.Text);
                yh2.TOPLAMTUTAR = Convert.ToDecimal(lbltoplamfiyat.Text) - odeneceknakit;
                yh2.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yh2.MUSTERIID = int.Parse(lblmusterino.Text);
                yh2.DURUM = true;
                db.TBLHESAPODEME.Add(yh2);
                db.SaveChanges();

                // 2-masanın durumu B olarak değişmeli
                int masano = int.Parse(lblmasano.Text);

                var masabul = db.TBLMASA.Where(x => x.MASAID == masano).FirstOrDefault();
                masabul.DURUM = "B";
                db.SaveChanges();

                // 3-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                int adisyonid = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonid).FirstOrDefault();

                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show(lblmasano.Text + ". Masanın Ödemesi Yapıldı!");
            }
            else   //Paket sipariş ise
            {
                //1- hesapödeme tablosuna kaydet
                decimal odeneceknakit = Convert.ToDecimal(Microsoft.VisualBasic.Interaction.InputBox("Ödenecek nakit miktarını giriniz"));

                //1- hesapödeme tablosuna kaydedilecek

                TBLHESAPODEME yh = new TBLHESAPODEME();
                yh.ADISYONID = int.Parse(lbladisyonID.Text);
                yh.ODEMETURID = 3;
                yh.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
                yh.KDVTUTAR = 0;
                yh.INDIRIM = Convert.ToDecimal(textBox1.Text);
                yh.TOPLAMTUTAR = odeneceknakit;
                yh.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yh.MUSTERIID = int.Parse(lblmusterino.Text);
                yh.DURUM = true;
                db.TBLHESAPODEME.Add(yh);
                db.SaveChanges();

                TBLHESAPODEME yh2 = new TBLHESAPODEME();
                yh2.ADISYONID = int.Parse(lbladisyonID.Text);
                yh2.ODEMETURID = 3;
                yh2.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
                yh2.KDVTUTAR = 0;
                yh2.INDIRIM = Convert.ToDecimal(textBox1.Text);
                yh2.TOPLAMTUTAR = Convert.ToDecimal(lbltoplamfiyat.Text) - odeneceknakit;
                yh2.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yh2.MUSTERIID = int.Parse(lblmusterino.Text);
                yh2.DURUM = true;
                db.TBLHESAPODEME.Add(yh2);
                db.SaveChanges();

                // 2-Adisyonun Durumu True olarak değişmeli(ÖDENDİ)
                int adisyonidd = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonidd).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Paket Sipariş Ödemesi Yapıldı!");
            }
            masagoster();
            masarenklendir();

        }
    }
}
