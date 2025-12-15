using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace IctimaiNeqliyyat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            string[] cities = { "Bakı", "Gəncə", "Sumqayıt", "Lənkəran", "Şəki" };
            comboBox1.Items.AddRange(cities);
            comboBox2.Items.AddRange(cities);
            comboBox3.Items.AddRange(new[] { "Avtobus", "Qatar", "Mikroavtobus" });
        }

        // ================= HESABLA =================
        private void Button1_Click(object? sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null ||
                comboBox2.SelectedItem == null ||
                comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Bütün seçimləri edin!");
                return;
            }

            if (comboBox1.Text == comboBox2.Text)
            {
                MessageBox.Show("Haradan və Haraya eyni ola bilməz!");
                return;
            }

            int price = comboBox3.Text switch
            {
                "Avtobus" => 10,
                "Qatar" => 15,
                "Mikroavtobus" => 8,
                _ => 0
            };

            var random = new Random();

            var routes = new Dictionary<string, (int d1, int d2, int t1, int t2)>
            {
                { "Bakı-Gəncə", (300,350,4,5) },
                { "Gəncə-Bakı", (300,350,4,5) },
                { "Bakı-Sumqayıt", (30,40,1,1) },
                { "Sumqayıt-Bakı", (30,40,1,1) },
                { "Bakı-Lənkəran", (400,450,5,6) },
                { "Lənkəran-Bakı", (400,450,5,6) },
                { "Bakı-Şəki", (250,300,3,4) },
                { "Şəki-Bakı", (250,300,3,4) }
            };

            string key = $"{comboBox1.Text}-{comboBox2.Text}";
            int distance = 0, duration = 0;

            if (routes.ContainsKey(key))
            {
                var r = routes[key];
                distance = random.Next(r.d1, r.d2 + 1);
                duration = random.Next(r.t1, r.t2 + 1);
            }
            else
            {
                // Default dəyərlər city arası kombinasiyalar üçün
                distance = random.Next(50, 450);
                duration = random.Next(1, 7);
            }

            int delay = random.Next(1, 101) <= 85 ? 0 : random.Next(5, 31);
            string status = delay == 0 ? "Vaxtında" : $"{delay} dəq gecikir";

            label1.Text =
                $"Marşrut: {comboBox1.Text} → {comboBox2.Text}\n" +
                $"Tarix / Saat: {dateTimePicker1.Value:dd.MM.yyyy HH:mm}\n" +
                $"Nəqliyyat: {comboBox3.Text}\n" +
                $"Qiymət: {price} AZN\n" +
                $"Məsafə: {distance} km\n" +
                $"Vaxt: {duration} saat\n" +
                $"Status: {status}";
        }

        // ================= BİLET BRONU =================
        private void Button2_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                !maskedTextBox1.MaskCompleted ||
                string.IsNullOrWhiteSpace(textBoxEmail.Text))
            {
                MessageBox.Show("Bütün məlumatları düzgün doldurun!");
                return;
            }

            if (!Regex.IsMatch(textBoxEmail.Text, @"^[\w.%+-]+@gmail\.com$"))
            {
                MessageBox.Show("Gmail formatı yanlışdır!\nexample@gmail.com");
                return;
            }

            MessageBox.Show(
                $"Bilet uğurla bron edildi ✅\n\n" +
                $"Ad: {textBox1.Text}\n" +
                $"Soyad: {textBox3.Text}\n" +
                $"Telefon: {maskedTextBox1.Text}\n" +
                $"Email: {textBoxEmail.Text}"
            );
        }

        private void Button3_Click(object? sender, EventArgs e)
        {
            label1.Text = "";
        }

        // ================= DESIGNER =================
        private ComboBox comboBox1 = null!;
        private ComboBox comboBox2 = null!;
        private ComboBox comboBox3 = null!;
        private DateTimePicker dateTimePicker1 = null!;
        private TextBox textBox1 = null!;
        private TextBox textBox3 = null!;
        private TextBox textBoxEmail = null!;
        private MaskedTextBox maskedTextBox1 = null!;
        private Button button1 = null!;
        private Button button2 = null!;
        private Button button3 = null!;
        private Label label1 = null!;
        private Label label2 = null!;
        private Label label3 = null!;
        private Label label8 = null!;
        private GroupBox groupBox3 = null!;
        private GroupBox groupBox4 = null!;
        private Label label9 = null!;
        private Label label10 = null!;
        private Label label11 = null!;
        private Label label12 = null!;

        private void InitializeComponent()
        {
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            textBox1 = new TextBox();
            textBox3 = new TextBox();
            textBoxEmail = new TextBox();
            maskedTextBox1 = new MaskedTextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label8 = new Label();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();

            SuspendLayout();

            // comboBox1
            comboBox1.Location = new Point(14, 64);
            comboBox1.Size = new Size(121, 28);

            // comboBox2
            comboBox2.Location = new Point(168, 64);
            comboBox2.Size = new Size(121, 28);

            // comboBox3
            comboBox3.Location = new Point(14, 158);
            comboBox3.Size = new Size(121, 28);

            // dateTimePicker1
            dateTimePicker1.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(168, 156);
            dateTimePicker1.Size = new Size(158, 27);

            // textBox1
            textBox1.Location = new Point(6, 64);
            textBox1.PlaceholderText = "Ad";
            textBox1.Size = new Size(100, 27);

            // textBox3
            textBox3.Location = new Point(163, 64);
            textBox3.PlaceholderText = "Soyad";
            textBox3.Size = new Size(100, 27);

            // textBoxEmail
            textBoxEmail.Location = new Point(163, 156);
            textBoxEmail.PlaceholderText = "example@gmail.com";
            textBoxEmail.Size = new Size(147, 27);

            // maskedTextBox1
            maskedTextBox1.Location = new Point(6, 156);
            maskedTextBox1.Mask = "(+994) 00-000-00-00";
            maskedTextBox1.Size = new Size(130, 27);

            // button1
            button1.Location = new Point(59, 356);
            button1.Size = new Size(86, 35);
            button1.Text = "Hesabla";

            // button2
            button2.Location = new Point(787, 559);
            button2.Size = new Size(94, 37);
            button2.Text = "Bilet Bronla";
            button2.BackColor = Color.Lime;

            // button3
            button3.Location = new Point(59, 561);
            button3.Size = new Size(86, 32);
            button3.Text = "Sil";
            button3.BackColor = Color.Red;

            // label1
            label1.Location = new Point(45, 408);
            label1.Size = new Size(850, 131);
            label1.BackColor = Color.WhiteSmoke;
            label1.BorderStyle = BorderStyle.FixedSingle;

            // label2
            label2.Location = new Point(6, 115);
            label2.Size = new Size(100, 23);
            label2.Text = "Telefon";

            // label3
            label3.Location = new Point(163, 115);
            label3.Size = new Size(100, 23);
            label3.Text = "Gmail";

            // label8
            label8.Location = new Point(226, 21);
            label8.Size = new Size(484, 92);
            label8.Font = new Font("Stencil", 16F);
            label8.TextAlign = ContentAlignment.TopCenter;
            label8.Text = "Şəhərlərarası və Rayonlararası Nəqliyyat";

            // groupBox3
            groupBox3.BackColor = Color.WhiteSmoke;
            groupBox3.Location = new Point(45, 129);
            groupBox3.Size = new Size(404, 212);
            groupBox3.Text = "Marşrut seçimi";
            groupBox3.Controls.Add(comboBox1);
            groupBox3.Controls.Add(comboBox2);
            groupBox3.Controls.Add(comboBox3);
            groupBox3.Controls.Add(dateTimePicker1);

            // Labels for groupBox3
            label9.Text = "Haradan"; label9.Location = new Point(14, 30); groupBox3.Controls.Add(label9);
            label10.Text = "Haraya"; label10.Location = new Point(168, 30); groupBox3.Controls.Add(label10);
            label11.Text = "Nəqliyat növü"; label11.Location = new Point(14, 115); groupBox3.Controls.Add(label11);
            label12.Text = "Tarix və saat"; label12.Location = new Point(168, 115); groupBox3.Controls.Add(label12);

            // groupBox4
            groupBox4.BackColor = Color.WhiteSmoke;
            groupBox4.Location = new Point(491, 129);
            groupBox4.Size = new Size(404, 212);
            groupBox4.Text = "Sərnişin məlumatları";
            groupBox4.Controls.Add(textBox1);
            groupBox4.Controls.Add(textBox3);
            groupBox4.Controls.Add(textBoxEmail);
            groupBox4.Controls.Add(maskedTextBox1);
            groupBox4.Controls.Add(label2);
            groupBox4.Controls.Add(label3);

            // Form
            BackColor = Color.FromArgb(128, 255, 255);
            ClientSize = new Size(941, 618);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(label1);
            Controls.Add(label8);
            Text = "İctimai Nəqliyyat";

            ResumeLayout(false);
        }
    }
}
