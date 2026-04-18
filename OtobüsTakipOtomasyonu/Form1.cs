namespace OtobüsTakipOtomasyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbOto_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbOto.Text)
            {
                case "Metro": KoltukDoldur(8, false); break; //(koltuk sayısı,arka koltuk 4 'lü)
                case "Pamukkale": KoltukDoldur(12, false); break;
                case "Kale": KoltukDoldur(10, true); break;
                case "AS Turizm": KoltukDoldur(6, false); break;
                case "Düzce Güven": KoltukDoldur(4, true); break;
            }
            void KoltukDoldur(int sira, bool arkaBesliMi)
            {
            yavaslat:

                // 🔹 Eski koltukları sil (Kaydet hariç)
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is Button)
                    {
                        Button btn = (Button)ctrl;

                        if (btn.Text == "Kaydet")
                            continue;

                        this.Controls.Remove(ctrl);
                        goto yavaslat;
                    }
                }

                int koltukNo = 1;

                //  Satır döngüsü
                for (int i = 0; i < sira; i++)
                {
                    //  Sütun döngüsü
                    for (int j = 0; j < 5; j++)
                    {
                        // NORMALDE koridor boş
                        if (j == 2)
                        {
                            //  AMA arka 5'li ise SON SIRADA boş bırakma
                            if (arkaBesliMi == true && i == sira - 1)
                            {
                                // koltuk oluşturulacak (continue yok)
                            }
                            else
                            {
                                continue;
                            }
                        }

                        //  Koltuk oluştur
                        Button koltuk = new Button();

                        koltuk.Width = 40;
                        koltuk.Height = 40;

                        koltuk.Left = 5 + (j * 45);
                        koltuk.Top = 30 + (i * 45);

                        koltuk.Text = koltukNo.ToString();
                        koltukNo++;
                       
                        koltuk.ContextMenuStrip = contextMenuStrip5;
                        koltuk.MouseDown += Koltuk_MouseDown;
                        this.Controls.Add(koltuk);
                    }
                }
            }
        }
        Button tiklanan;
        private void Koltuk_MouseDown(object? sender, MouseEventArgs e)
        {
            tiklanan = sender as Button;
        }

        private void rezerveEtToolStripMenuItem3_Click(object sender, EventArgs e)
        {   if(cmbOto.SelectedIndex==-1 || cmbNereden.SelectedIndex==-1 || cmbNereye.SelectedIndex==-1)
            {
                MessageBox.Show("Lütfen gerekli alanları doldurunuz.");
                return;
            }

            KayıtFormu kayıtFormu = new KayıtFormu();
            DialogResult sonuc=kayıtFormu.ShowDialog();
            if(sonuc == DialogResult.OK)
            {   ListViewItem Ivi = new ListViewItem();

                Ivi.Text = string.Format("{0} {1}", kayıtFormu.txtAd.Text, kayıtFormu.txtSoyad.Text);
                Ivi.SubItems.Add(kayıtFormu.msdTxtTel.Text);
                if(kayıtFormu.rdBay.Checked)
                {
                    Ivi.SubItems.Add("Bay");
                    tiklanan.BackColor = Color.Blue;

                }
                if(kayıtFormu.rdBayan.Checked)
                {
                    Ivi.SubItems.Add("Bayan");
                    tiklanan.BackColor = Color.Pink;
                }
                Ivi.SubItems.Add(cmbOto.Text);
                Ivi.SubItems.Add(tiklanan.Text);
                Ivi.SubItems.Add(cmbNereden.Text);
                Ivi.SubItems.Add(cmbNereye.Text);
                Ivi.SubItems.Add(dtpTarih.Text);
                Ivi.SubItems.Add(nudFiyat.Value.ToString());
               
                listView1.Items.Add(Ivi);

            }

        }
    }
}

