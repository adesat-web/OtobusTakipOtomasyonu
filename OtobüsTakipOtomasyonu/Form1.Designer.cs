namespace OtobüsTakipOtomasyonu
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            listView1 = new ListView();
            Müşteri = new ColumnHeader();
            Telefon = new ColumnHeader();
            Cinsiyet = new ColumnHeader();
            Otobüs = new ColumnHeader();
            Koltuk = new ColumnHeader();
            Nereden = new ColumnHeader();
            Nereye = new ColumnHeader();
            Tarih = new ColumnHeader();
            Fiyat = new ColumnHeader();
            cmbOto = new ComboBox();
            cmbNereden = new ComboBox();
            cmbNereye = new ComboBox();
            nudFiyat = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            gbIstikamet = new GroupBox();
            dtpTarih = new DateTimePicker();
            btnKaydet = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            contextMenuStrip2 = new ContextMenuStrip(components);
            rezerveEtToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip3 = new ContextMenuStrip(components);
            rezerveEtToolStripMenuItem1 = new ToolStripMenuItem();
            contextMenuStrip4 = new ContextMenuStrip(components);
            rezerveEtToolStripMenuItem2 = new ToolStripMenuItem();
            contextMenuStrip5 = new ContextMenuStrip(components);
            rezerveEtToolStripMenuItem3 = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            gbIstikamet.SuspendLayout();
            contextMenuStrip2.SuspendLayout();
            contextMenuStrip3.SuspendLayout();
            contextMenuStrip4.SuspendLayout();
            contextMenuStrip5.SuspendLayout();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.BackColor = SystemColors.Window;
            listView1.Columns.AddRange(new ColumnHeader[] { Müşteri, Telefon, Cinsiyet, Otobüs, Koltuk, Nereden, Nereye, Tarih, Fiyat });
            listView1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            listView1.GridLines = true;
            listView1.LabelEdit = true;
            listView1.Location = new Point(576, 29);
            listView1.Name = "listView1";
            listView1.Size = new Size(681, 498);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // Müşteri
            // 
            Müşteri.Text = "Müşteri";
            Müşteri.Width = 80;
            // 
            // Telefon
            // 
            Telefon.Text = "Telefon";
            Telefon.Width = 80;
            // 
            // Cinsiyet
            // 
            Cinsiyet.Text = "Cinsiyet";
            Cinsiyet.Width = 80;
            // 
            // Otobüs
            // 
            Otobüs.Text = "Otobüs";
            Otobüs.Width = 80;
            // 
            // Koltuk
            // 
            Koltuk.Text = "Koltuk";
            Koltuk.Width = 80;
            // 
            // Nereden
            // 
            Nereden.Text = "Nereden";
            Nereden.Width = 80;
            // 
            // Nereye
            // 
            Nereye.Text = "Nereye";
            Nereye.Width = 80;
            // 
            // Tarih
            // 
            Tarih.Text = "Tarih";
            // 
            // Fiyat
            // 
            Fiyat.Text = "Fiyat";
            // 
            // cmbOto
            // 
            cmbOto.AccessibleRole = AccessibleRole.None;
            cmbOto.BackColor = SystemColors.ActiveBorder;
            cmbOto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOto.FormattingEnabled = true;
            cmbOto.Items.AddRange(new object[] { "Metro", "Pamukkale", "Kale", "AS Turizm", "Düzce Güven" });
            cmbOto.Location = new Point(366, 85);
            cmbOto.Name = "cmbOto";
            cmbOto.Size = new Size(151, 28);
            cmbOto.TabIndex = 1;
            cmbOto.SelectedIndexChanged += cmbOto_SelectedIndexChanged;
            // 
            // cmbNereden
            // 
            cmbNereden.BackColor = SystemColors.ActiveBorder;
            cmbNereden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereden.FormattingEnabled = true;
            cmbNereden.Items.AddRange(new object[] { "İstanbul", "Ankara", "Düzce", "Sakarya", "Zonguldak" });
            cmbNereden.Location = new Point(93, 33);
            cmbNereden.Name = "cmbNereden";
            cmbNereden.Size = new Size(151, 28);
            cmbNereden.TabIndex = 2;
            // 
            // cmbNereye
            // 
            cmbNereye.BackColor = SystemColors.ActiveBorder;
            cmbNereye.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNereye.FormattingEnabled = true;
            cmbNereye.Items.AddRange(new object[] { "İstanbul", "Ankara", "Düzce", "Sakarya", "Zonguldak" });
            cmbNereye.Location = new Point(93, 91);
            cmbNereye.Name = "cmbNereye";
            cmbNereye.Size = new Size(151, 28);
            cmbNereye.TabIndex = 3;
            // 
            // nudFiyat
            // 
            nudFiyat.BackColor = SystemColors.ButtonHighlight;
            nudFiyat.Location = new Point(366, 312);
            nudFiyat.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(150, 27);
            nudFiyat.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(244, 93);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 5;
            label1.Text = "Otobüs Seçiniz";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(13, 41);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 6;
            label2.Text = "Nereden";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(23, 99);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 7;
            label3.Text = "Nereye";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(311, 265);
            label4.Name = "label4";
            label4.Size = new Size(44, 20);
            label4.TabIndex = 8;
            label4.Text = "Tarih";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(312, 319);
            label5.Name = "label5";
            label5.Size = new Size(43, 20);
            label5.TabIndex = 9;
            label5.Text = "Fiyat";
            // 
            // gbIstikamet
            // 
            gbIstikamet.Controls.Add(cmbNereye);
            gbIstikamet.Controls.Add(cmbNereden);
            gbIstikamet.Controls.Add(label2);
            gbIstikamet.Controls.Add(label3);
            gbIstikamet.Location = new Point(276, 116);
            gbIstikamet.Name = "gbIstikamet";
            gbIstikamet.Size = new Size(241, 125);
            gbIstikamet.TabIndex = 10;
            gbIstikamet.TabStop = false;
            gbIstikamet.Text = "İSTİKAMET";
            // 
            // dtpTarih
            // 
            dtpTarih.CalendarForeColor = SystemColors.ActiveBorder;
            dtpTarih.CalendarMonthBackground = SystemColors.ActiveBorder;
            dtpTarih.CalendarTitleBackColor = SystemColors.ActiveBorder;
            dtpTarih.CalendarTitleForeColor = SystemColors.ActiveBorder;
            dtpTarih.CalendarTrailingForeColor = SystemColors.ActiveBorder;
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(366, 258);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(150, 27);
            dtpTarih.TabIndex = 0;
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.Location = new Point(366, 366);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(118, 37);
            btnKaydet.TabIndex = 11;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.ImageScalingSize = new Size(20, 20);
            contextMenuStrip2.Items.AddRange(new ToolStripItem[] { rezerveEtToolStripMenuItem });
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(148, 28);
            // 
            // rezerveEtToolStripMenuItem
            // 
            rezerveEtToolStripMenuItem.Name = "rezerveEtToolStripMenuItem";
            rezerveEtToolStripMenuItem.Size = new Size(147, 24);
            rezerveEtToolStripMenuItem.Text = "Rezerve Et";
            // 
            // contextMenuStrip3
            // 
            contextMenuStrip3.ImageScalingSize = new Size(20, 20);
            contextMenuStrip3.Items.AddRange(new ToolStripItem[] { rezerveEtToolStripMenuItem1 });
            contextMenuStrip3.Name = "contextMenuStrip3";
            contextMenuStrip3.Size = new Size(70, 26);
            // 
            // rezerveEtToolStripMenuItem1
            // 
            rezerveEtToolStripMenuItem1.Name = "rezerveEtToolStripMenuItem1";
            rezerveEtToolStripMenuItem1.Size = new Size(69, 22);
            // 
            // contextMenuStrip4
            // 
            contextMenuStrip4.ImageScalingSize = new Size(20, 20);
            contextMenuStrip4.Items.AddRange(new ToolStripItem[] { rezerveEtToolStripMenuItem2 });
            contextMenuStrip4.Name = "contextMenuStrip4";
            contextMenuStrip4.Size = new Size(70, 26);
            // 
            // rezerveEtToolStripMenuItem2
            // 
            rezerveEtToolStripMenuItem2.Name = "rezerveEtToolStripMenuItem2";
            rezerveEtToolStripMenuItem2.Size = new Size(69, 22);
            // 
            // contextMenuStrip5
            // 
            contextMenuStrip5.ImageScalingSize = new Size(20, 20);
            contextMenuStrip5.Items.AddRange(new ToolStripItem[] { rezerveEtToolStripMenuItem3 });
            contextMenuStrip5.Name = "contextMenuStrip5";
            contextMenuStrip5.Size = new Size(148, 28);
            // 
            // rezerveEtToolStripMenuItem3
            // 
            rezerveEtToolStripMenuItem3.Name = "rezerveEtToolStripMenuItem3";
            rezerveEtToolStripMenuItem3.Size = new Size(147, 24);
            rezerveEtToolStripMenuItem3.Text = "Rezerve Et";
            rezerveEtToolStripMenuItem3.Click += rezerveEtToolStripMenuItem3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1303, 619);
            Controls.Add(btnKaydet);
            Controls.Add(dtpTarih);
            Controls.Add(gbIstikamet);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(nudFiyat);
            Controls.Add(cmbOto);
            Controls.Add(listView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            gbIstikamet.ResumeLayout(false);
            gbIstikamet.PerformLayout();
            contextMenuStrip2.ResumeLayout(false);
            contextMenuStrip3.ResumeLayout(false);
            contextMenuStrip4.ResumeLayout(false);
            contextMenuStrip5.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listView1;
        private ComboBox cmbOto;
        private ComboBox cmbNereden;
        private ComboBox cmbNereye;
        private NumericUpDown nudFiyat;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private GroupBox gbIstikamet;
        private DateTimePicker dtpTarih;
        private Button btnKaydet;
        private ContextMenuStrip contextMenuStrip1;
        private ContextMenuStrip contextMenuStrip2;
        private ToolStripMenuItem rezerveEtToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip3;
        private ToolStripMenuItem rezerveEtToolStripMenuItem1;
        private ContextMenuStrip contextMenuStrip4;
        private ToolStripMenuItem rezerveEtToolStripMenuItem2;
        private ContextMenuStrip contextMenuStrip5;
        private ToolStripMenuItem rezerveEtToolStripMenuItem3;
        private ColumnHeader Müşteri;
        private ColumnHeader Telefon;
        private ColumnHeader Cinsiyet;
        private ColumnHeader Otobüs;
        private ColumnHeader Koltuk;
        private ColumnHeader Nereden;
        private ColumnHeader Nereye;
        private ColumnHeader Tarih;
        private ColumnHeader Fiyat;
    }
}
