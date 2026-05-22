namespace Lab9
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dtpDataZlozenia = new DateTimePicker();
            dtpDataPodpisu = new DateTimePicker();
            dtpDataDecyzji = new DateTimePicker();
            cmbSemestr = new ComboBox();
            cmbStopien = new ComboBox();
            cmbDecyzja = new ComboBox();
            txtKierunek = new TextBox();
            txtPunkty = new TextBox();
            txtUzasadnienie = new TextBox();
            txtSkladKomisji = new TextBox();
            txtNumerAlbumu = new TextBox();
            txtNazwiskoImie = new TextBox();
            txtRok = new TextBox();
            txtPrzedmiot = new TextBox();
            txtProwadzacy = new TextBox();
            btnZapisz = new Button();
            btnOdczytaj = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            SuspendLayout();
            // 
            // dtpDataZlozenia
            // 
            dtpDataZlozenia.Location = new Point(138, 24);
            dtpDataZlozenia.Name = "dtpDataZlozenia";
            dtpDataZlozenia.Size = new Size(283, 27);
            dtpDataZlozenia.TabIndex = 0;
            // 
            // dtpDataPodpisu
            // 
            dtpDataPodpisu.Location = new Point(138, 79);
            dtpDataPodpisu.Name = "dtpDataPodpisu";
            dtpDataPodpisu.Size = new Size(283, 27);
            dtpDataPodpisu.TabIndex = 1;
            // 
            // dtpDataDecyzji
            // 
            dtpDataDecyzji.Location = new Point(138, 130);
            dtpDataDecyzji.Name = "dtpDataDecyzji";
            dtpDataDecyzji.Size = new Size(283, 27);
            dtpDataDecyzji.TabIndex = 2;
            // 
            // cmbSemestr
            // 
            cmbSemestr.FormattingEnabled = true;
            cmbSemestr.Items.AddRange(new object[] { "1", "", "2", "", "3", "", "4", "", "5", "", "6", "", "7", "", "8", "", "9", "", "10" });
            cmbSemestr.Location = new Point(138, 190);
            cmbSemestr.Name = "cmbSemestr";
            cmbSemestr.Size = new Size(151, 28);
            cmbSemestr.TabIndex = 3;
            // 
            // cmbStopien
            // 
            cmbStopien.FormattingEnabled = true;
            cmbStopien.Items.AddRange(new object[] { "I Stopien", "II Stopien" });
            cmbStopien.Location = new Point(138, 244);
            cmbStopien.Name = "cmbStopien";
            cmbStopien.Size = new Size(151, 28);
            cmbStopien.TabIndex = 4;
            // 
            // cmbDecyzja
            // 
            cmbDecyzja.FormattingEnabled = true;
            cmbDecyzja.Items.AddRange(new object[] { "Wyrażam zgodę.", "Nie wyrażam zgody." });
            cmbDecyzja.Location = new Point(138, 300);
            cmbDecyzja.Name = "cmbDecyzja";
            cmbDecyzja.Size = new Size(151, 28);
            cmbDecyzja.TabIndex = 5;
            // 
            // txtKierunek
            // 
            txtKierunek.Location = new Point(618, 120);
            txtKierunek.Name = "txtKierunek";
            txtKierunek.Size = new Size(125, 27);
            txtKierunek.TabIndex = 6;
            // 
            // txtPunkty
            // 
            txtPunkty.Location = new Point(618, 186);
            txtPunkty.Name = "txtPunkty";
            txtPunkty.Size = new Size(125, 27);
            txtPunkty.TabIndex = 7;
            // 
            // txtUzasadnienie
            // 
            txtUzasadnienie.Location = new Point(618, 274);
            txtUzasadnienie.Multiline = true;
            txtUzasadnienie.Name = "txtUzasadnienie";
            txtUzasadnienie.Size = new Size(125, 34);
            txtUzasadnienie.TabIndex = 8;
            // 
            // txtSkladKomisji
            // 
            txtSkladKomisji.Location = new Point(618, 324);
            txtSkladKomisji.Multiline = true;
            txtSkladKomisji.Name = "txtSkladKomisji";
            txtSkladKomisji.Size = new Size(125, 34);
            txtSkladKomisji.TabIndex = 9;
            // 
            // txtNumerAlbumu
            // 
            txtNumerAlbumu.Location = new Point(618, 21);
            txtNumerAlbumu.Name = "txtNumerAlbumu";
            txtNumerAlbumu.Size = new Size(125, 27);
            txtNumerAlbumu.TabIndex = 10;
            // 
            // txtNazwiskoImie
            // 
            txtNazwiskoImie.Location = new Point(618, 54);
            txtNazwiskoImie.Name = "txtNazwiskoImie";
            txtNazwiskoImie.Size = new Size(125, 27);
            txtNazwiskoImie.TabIndex = 11;
            // 
            // txtRok
            // 
            txtRok.Location = new Point(618, 87);
            txtRok.Name = "txtRok";
            txtRok.Size = new Size(125, 27);
            txtRok.TabIndex = 12;
            // 
            // txtPrzedmiot
            // 
            txtPrzedmiot.Location = new Point(618, 153);
            txtPrzedmiot.Name = "txtPrzedmiot";
            txtPrzedmiot.Size = new Size(125, 27);
            txtPrzedmiot.TabIndex = 13;
            // 
            // txtProwadzacy
            // 
            txtProwadzacy.Location = new Point(618, 219);
            txtProwadzacy.Name = "txtProwadzacy";
            txtProwadzacy.Size = new Size(125, 27);
            txtProwadzacy.TabIndex = 14;
            // 
            // btnZapisz
            // 
            btnZapisz.Location = new Point(64, 390);
            btnZapisz.Name = "btnZapisz";
            btnZapisz.Size = new Size(146, 29);
            btnZapisz.TabIndex = 15;
            btnZapisz.Text = "Zapisz do bazy";
            btnZapisz.UseVisualStyleBackColor = true;
            btnZapisz.Click += btnZapisz_Click;
            // 
            // btnOdczytaj
            // 
            btnOdczytaj.Location = new Point(249, 390);
            btnOdczytaj.Name = "btnOdczytaj";
            btnOdczytaj.Size = new Size(136, 29);
            btnOdczytaj.TabIndex = 16;
            btnOdczytaj.Text = "Odczytaj z bazy";
            btnOdczytaj.UseVisualStyleBackColor = true;
            btnOdczytaj.Click += btnOdczytaj_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 24);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 17;
            label1.Text = "Data złożenia";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 79);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 18;
            label2.Text = "Data podpisu ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 128);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 19;
            label3.Text = "Data decyzji";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 190);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 20;
            label4.Text = "Semestr";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 244);
            label5.Name = "label5";
            label5.Size = new Size(116, 20);
            label5.TabIndex = 21;
            label5.Text = "Stopień studiów";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 300);
            label6.Name = "label6";
            label6.Size = new Size(61, 20);
            label6.TabIndex = 22;
            label6.Text = "Decyzja";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(468, 24);
            label7.Name = "label7";
            label7.Size = new Size(108, 20);
            label7.TabIndex = 23;
            label7.Text = "Numer albumu";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(468, 57);
            label8.Name = "label8";
            label8.Size = new Size(113, 20);
            label8.TabIndex = 24;
            label8.Text = "Nazwisko i imię";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(468, 90);
            label9.Name = "label9";
            label9.Size = new Size(34, 20);
            label9.TabIndex = 25;
            label9.Text = "Rok";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(468, 123);
            label10.Name = "label10";
            label10.Size = new Size(66, 20);
            label10.TabIndex = 26;
            label10.Text = "Kierunek";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(468, 156);
            label11.Name = "label11";
            label11.Size = new Size(77, 20);
            label11.TabIndex = 27;
            label11.Text = "Przedmiot";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(468, 189);
            label12.Name = "label12";
            label12.Size = new Size(52, 20);
            label12.TabIndex = 28;
            label12.Text = "Punkty";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(468, 222);
            label13.Name = "label13";
            label13.Size = new Size(88, 20);
            label13.TabIndex = 29;
            label13.Text = "Prowadzący";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(469, 277);
            label14.Name = "label14";
            label14.Size = new Size(97, 20);
            label14.TabIndex = 30;
            label14.Text = "Uzasadnienie\r\n";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(470, 327);
            label15.Name = "label15";
            label15.Size = new Size(96, 20);
            label15.TabIndex = 31;
            label15.Text = "Skład komisji";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnOdczytaj);
            Controls.Add(btnZapisz);
            Controls.Add(txtProwadzacy);
            Controls.Add(txtPrzedmiot);
            Controls.Add(txtRok);
            Controls.Add(txtNazwiskoImie);
            Controls.Add(txtNumerAlbumu);
            Controls.Add(txtSkladKomisji);
            Controls.Add(txtUzasadnienie);
            Controls.Add(txtPunkty);
            Controls.Add(txtKierunek);
            Controls.Add(cmbDecyzja);
            Controls.Add(cmbStopien);
            Controls.Add(cmbSemestr);
            Controls.Add(dtpDataDecyzji);
            Controls.Add(dtpDataPodpisu);
            Controls.Add(dtpDataZlozenia);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpDataZlozenia;
        private DateTimePicker dtpDataPodpisu;
        private DateTimePicker dtpDataDecyzji;
        private ComboBox cmbSemestr;
        private ComboBox cmbStopien;
        private ComboBox cmbDecyzja;
        private TextBox txtKierunek;
        private TextBox txtPunkty;
        private TextBox txtUzasadnienie;
        private TextBox txtSkladKomisji;
        private TextBox txtNumerAlbumu;
        private TextBox txtNazwiskoImie;
        private TextBox txtRok;
        private TextBox txtPrzedmiot;
        private TextBox txtProwadzacy;
        private Button btnZapisz;
        private Button btnOdczytaj;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
    }
}
