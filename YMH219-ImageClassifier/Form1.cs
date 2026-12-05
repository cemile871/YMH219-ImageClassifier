using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private PictureBox pictureBox = new PictureBox();
        private Button btnSec = new Button();
        private Button btnTahmin = new Button();
        private Label lblBaslik = new Label();
        private Label lblSonuc = new Label();
        private Label lblGuven = new Label();
        private Label lblDurum = new Label();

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
            lblBaslik.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 58, 95);
            lblBaslik.SetBounds(30, 20, 740, 50);
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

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

            btnTahmin.Text = "Tahmin Et";
            btnTahmin.SetBounds(410, 430, 240, 45);
            btnTahmin.BackColor = Color.FromArgb(22, 163, 74);
            btnTahmin.ForeColor = Color.White;
            btnTahmin.FlatStyle = FlatStyle.Flat;
            btnTahmin.FlatAppearance.BorderSize = 0;
            btnTahmin.Cursor = Cursors.Hand;
            btnTahmin.Enabled = false;

            lblSonuc.Text = "Tahmin: Henüz yapılmadı";
            lblSonuc.SetBounds(30, 490, 740, 40);
            lblSonuc.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblSonuc.TextAlign = ContentAlignment.MiddleCenter;
            lblSonuc.ForeColor = Color.FromArgb(30, 58, 95);

            lblGuven.Text = "Güven skoru: -";
            lblGuven.SetBounds(30, 535, 740, 35);
            lblGuven.TextAlign = ContentAlignment.MiddleCenter;

            lblDurum.Text = "Lütfen bir görüntü seçiniz.";
            lblDurum.SetBounds(30, 590, 740, 30);
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            lblDurum.ForeColor = Color.Gray;

            Controls.AddRange(new Control[]
            {
                lblBaslik,
                pictureBox,
                btnSec,
                btnTahmin,
                lblSonuc,
                lblGuven,
                lblDurum
            });
        }
    }
}