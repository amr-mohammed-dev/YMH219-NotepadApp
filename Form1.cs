using System.Text.Json;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        List<Not> notlar = new List<Not>();
        const string DosyaAdi = "notlar.json";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Yukle();
            ListeyiYenile();
        }

        private void txtBaslik_TextChanged(object sender, EventArgs e)
        {

        }

        private void rtbIcerik_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Başlık boş olamaz!");
                return;
            }

            Not yeni = new Not();
            yeni.Baslik = txtBaslik.Text;
            yeni.Icerik = rtbIcerik.Text;
            yeni.OlusturmaTarihi = DateTime.Now;
            yeni.DuzenlemeTarihi = DateTime.Now;

            notlar.Add(yeni);
            Kaydet();
            ListeyiYenile();
            txtBaslik.Clear();
            rtbIcerik.Clear();
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secili)
            {
                txtBaslik.Text = secili.Baslik;
                rtbIcerik.Text = secili.Icerik;
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not secili)
            {
                MessageBox.Show("Önce bir not seçin!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Başlık boş olamaz!");
                return;
            }

            secili.Baslik = txtBaslik.Text;
            secili.Icerik = rtbIcerik.Text;
            secili.DuzenlemeTarihi = DateTime.Now;

            Kaydet();
            ListeyiYenile();
            MessageBox.Show("Not güncellendi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not secili)
            {
                MessageBox.Show("Önce bir not seçin!");
                return;
            }

            notlar.Remove(secili);
            Kaydet();
            ListeyiYenile();
            txtBaslik.Clear();
            rtbIcerik.Clear();
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not secili)
            {
                MessageBox.Show("Önce bir not seçin!");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
            dialog.FileName = secili.Baslik;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string metin = secili.Baslik + Environment.NewLine
                        + "Oluşturma: " + secili.OlusturmaTarihi + Environment.NewLine
                        + "Düzenleme: " + secili.DuzenlemeTarihi + Environment.NewLine
                        + Environment.NewLine + secili.Icerik;
                    File.WriteAllText(dialog.FileName, metin);
                    MessageBox.Show("Dışa aktarıldı.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dışa aktarma hatası: " + ex.Message);
                }
            }
        }

        private void ListeyiYenile()
        {
            lstNotlar.Items.Clear();
            foreach (Not n in notlar)
                lstNotlar.Items.Add(n);
        }

        private void Kaydet()
        {
            try
            {
                string json = JsonSerializer.Serialize(notlar,
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(DosyaAdi, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }

        private void Yukle()
        {
            try
            {
                if (!File.Exists(DosyaAdi))
                {
                    notlar = new List<Not>();
                    return;
                }

                string json = File.ReadAllText(DosyaAdi);
                notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
            }
            catch (Exception)
            {
                MessageBox.Show("Dosya bozuk, boş liste açıldı.");
                notlar = new List<Not>();
            }
        }
    }
}