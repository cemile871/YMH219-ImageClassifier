using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private PictureBox pictureBox = new PictureBox();

        private Button btnSec = new Button();
        private Button btnTahmin = new Button();
        private Button btnEgit = new Button();

        private Label lblBaslik = new Label();
        private Label lblSonuc = new Label();
        private Label lblGuven = new Label();
        private Label lblDurum = new Label();

        private string secilenGoruntu = "";

        private readonly string modelYolu = Path.Combine(
            AppContext.BaseDirectory, "model.zip");

        public Form1()
        {
            InitializeComponent();
            ArayuzHazirla();
        }

        private void ArayuzHazirla()
        {
            Text = "ML.NET Görüntü Sınıflandırma";
            ClientSize = new Size(800, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 11);

            lblBaslik.Text = "GÖRÜNTÜ SINIFLANDIRMA";
            lblBaslik.Font = new Font(
                "Segoe UI", 22, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 58, 95);
            lblBaslik.SetBounds(20, 20, 550, 50);
            lblBaslik.TextAlign =
                ContentAlignment.MiddleCenter;

            btnEgit.Text = "Modeli Eğit";
            btnEgit.SetBounds(590, 25, 180, 40);
            btnEgit.BackColor = Color.FromArgb(124, 58, 237);
            btnEgit.ForeColor = Color.White;
            btnEgit.FlatStyle = FlatStyle.Flat;
            btnEgit.FlatAppearance.BorderSize = 0;
            btnEgit.Cursor = Cursors.Hand;
            btnEgit.Click += BtnEgit_Click;

            pictureBox.SetBounds(150, 90, 500, 320);
            pictureBox.BackColor = Color.White;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;

            btnSec.Text = "Görüntü Seç";
            btnSec.SetBounds(150, 430, 240, 45);
            btnSec.BackColor = Color.FromArgb(37, 99, 235);
            btnSec.ForeColor = Color.White;
            btnSec.FlatStyle = FlatStyle.Flat;
            btnSec.FlatAppearance.BorderSize = 0;
            btnSec.Cursor = Cursors.Hand;
            btnSec.Click += BtnSec_Click;

            btnTahmin.Text = "Tahmin Et";
            btnTahmin.SetBounds(410, 430, 240, 45);
            btnTahmin.BackColor = Color.FromArgb(22, 163, 74);
            btnTahmin.ForeColor = Color.White;
            btnTahmin.FlatStyle = FlatStyle.Flat;
            btnTahmin.FlatAppearance.BorderSize = 0;
            btnTahmin.Cursor = Cursors.Hand;
            btnTahmin.Enabled = false;
            btnTahmin.Click += BtnTahmin_Click;

            lblSonuc.Text = "Tahmin: Henüz yapılmadı";
            lblSonuc.SetBounds(30, 490, 740, 40);
            lblSonuc.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);
            lblSonuc.TextAlign =
                ContentAlignment.MiddleCenter;
            lblSonuc.ForeColor =
                Color.FromArgb(30, 58, 95);

            lblGuven.Text = "Güven skoru: -";
            lblGuven.SetBounds(30, 535, 740, 35);
            lblGuven.TextAlign =
                ContentAlignment.MiddleCenter;

            lblDurum.SetBounds(30, 590, 740, 30);
            lblDurum.TextAlign =
                ContentAlignment.MiddleCenter;
            lblDurum.ForeColor = Color.Gray;

            lblDurum.Text = File.Exists(modelYolu)
                ? "Model hazır. Lütfen bir görüntü seçiniz."
                : "Önce Modeli Eğit butonuna basınız.";

            Controls.AddRange(new Control[]
            {
                lblBaslik,
                btnEgit,
                pictureBox,
                btnSec,
                btnTahmin,
                lblSonuc,
                lblGuven,
                lblDurum
            });
        }

        private void BtnSec_Click(object? sender, EventArgs e)
        {
            using var dosyaSec = new OpenFileDialog();

            dosyaSec.Title = "Bir görüntü seçiniz";
            dosyaSec.Filter =
                "Görüntü Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (dosyaSec.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using var resim =
                    Image.FromFile(dosyaSec.FileName);

                var yeniResim = new Bitmap(resim);

                pictureBox.Image?.Dispose();
                pictureBox.Image = yeniResim;

                secilenGoruntu = dosyaSec.FileName;

                lblSonuc.Text = "Tahmin: Henüz yapılmadı";
                lblGuven.Text = "Güven skoru: -";

                lblDurum.Text = "Görüntü başarıyla seçildi.";
                lblDurum.ForeColor = Color.Green;

                btnTahmin.Enabled = true;
            }
            catch (Exception ex)
            {
                secilenGoruntu = "";
                pictureBox.Image?.Dispose();
                pictureBox.Image = null;
                btnTahmin.Enabled = false;

                lblSonuc.Text = "Tahmin: -";
                lblGuven.Text = "Güven skoru: -";

                lblDurum.Text = "Görüntü açılamadı.";
                lblDurum.ForeColor = Color.Red;

                MessageBox.Show(
                    ex.Message,
                    "Görüntü Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void BtnTahmin_Click(
            object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(secilenGoruntu))
            {
                MessageBox.Show("Lütfen bir görüntü seçiniz.");
                return;
            }

            btnTahmin.Enabled = false;
            btnSec.Enabled = false;
            btnEgit.Enabled = false;

            lblDurum.Text = "Görüntü analiz ediliyor...";
            lblDurum.ForeColor = Color.DarkOrange;

            try
            {
                ModelTahmin tahmin = new ModelTahmin();

                var sonuc = await Task.Run(() =>
                    tahmin.TahminEt(
                        modelYolu, secilenGoruntu));

                string kategori = sonuc.Kategori == "Kopek"
                    ? "Köpek"
                    : sonuc.Kategori;

                lblSonuc.Text = "Tahmin: " + kategori;

                if (sonuc.Score.Length > 0)
                {
                    float guven = sonuc.Score.Max() * 100;

                    lblGuven.Text =
                        $"Güven skoru: %{guven:F2}";
                }
                else
                {
                    lblGuven.Text = "Güven skoru: -";
                }

                lblDurum.Text =
                    "Tahmin başarıyla tamamlandı.";

                lblDurum.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                lblSonuc.Text = "Tahmin: -";
                lblGuven.Text = "Güven skoru: -";

                lblDurum.Text = "Tahmin yapılamadı.";
                lblDurum.ForeColor = Color.Red;

                MessageBox.Show(
                    ex.Message,
                    "Tahmin Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnTahmin.Enabled = true;
                btnSec.Enabled = true;
                btnEgit.Enabled = true;
            }
        }

        private async void BtnEgit_Click(
            object? sender, EventArgs e)
        {
            using var secici = new FolderBrowserDialog();

            secici.Description = "Dataset klasörünü seçiniz.";

            if (secici.ShowDialog() != DialogResult.OK)
                return;

            string veriYolu = secici.SelectedPath;

            btnEgit.Enabled = false;
            btnSec.Enabled = false;
            btnTahmin.Enabled = false;

            lblDurum.Text = "Model eğitiliyor...";
            lblDurum.ForeColor = Color.DarkOrange;

            try
            {
                await Task.Run(() =>
                {
                    ModelEgitici egitici = new ModelEgitici();

                    egitici.Egit(veriYolu, modelYolu);
                });

                lblDurum.Text =
                    "Model başarıyla eğitildi.";

                lblDurum.ForeColor = Color.Green;

                MessageBox.Show(
                    "Model başarıyla kaydedildi!\n" + modelYolu,
                    "Eğitim tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Model eğitilemedi.";
                lblDurum.ForeColor = Color.Red;

                MessageBox.Show(
                    ex.Message,
                    "Eğitim Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnEgit.Enabled = true;
                btnSec.Enabled = true;

                btnTahmin.Enabled =
                    !string.IsNullOrEmpty(secilenGoruntu);
            }
        }
    }
}