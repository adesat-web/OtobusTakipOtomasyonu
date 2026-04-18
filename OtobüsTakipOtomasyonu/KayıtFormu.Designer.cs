namespace OtobüsTakipOtomasyonu
{
    partial class KayıtFormu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtAd = new TextBox();
            msdTxtTel = new MaskedTextBox();
            txtSoyad = new TextBox();
            label2 = new Label();
            label3 = new Label();
            rdBay = new RadioButton();
            rdBayan = new RadioButton();
            btnIptal = new Button();
            btnTamam = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(129, 59);
            label1.Name = "label1";
            label1.Size = new Size(29, 20);
            label1.TabIndex = 0;
            label1.Text = "Ad";
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtAd.Location = new Point(183, 56);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(180, 27);
            txtAd.TabIndex = 1;
            // 
            // msdTxtTel
            // 
            msdTxtTel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            msdTxtTel.Location = new Point(183, 156);
            msdTxtTel.Mask = "(999) 000-0000";
            msdTxtTel.Name = "msdTxtTel";
            msdTxtTel.Size = new Size(180, 27);
            msdTxtTel.TabIndex = 2;
            // 
            // txtSoyad
            // 
            txtSoyad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtSoyad.Location = new Point(183, 104);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(180, 27);
            txtSoyad.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(107, 111);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 3;
            label2.Text = "Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(99, 163);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 5;
            label3.Text = "Telefon";
            // 
            // rdBay
            // 
            rdBay.AutoSize = true;
            rdBay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdBay.Location = new Point(183, 209);
            rdBay.Name = "rdBay";
            rdBay.Size = new Size(56, 24);
            rdBay.TabIndex = 6;
            rdBay.Text = "Bay";
            rdBay.UseVisualStyleBackColor = true;
            // 
            // rdBayan
            // 
            rdBayan.AutoSize = true;
            rdBayan.Checked = true;
            rdBayan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdBayan.Location = new Point(246, 209);
            rdBayan.Name = "rdBayan";
            rdBayan.Size = new Size(73, 24);
            rdBayan.TabIndex = 7;
            rdBayan.TabStop = true;
            rdBayan.Text = "Bayan";
            rdBayan.UseVisualStyleBackColor = true;
            // 
            // btnIptal
            // 
            btnIptal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIptal.Location = new Point(120, 250);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(117, 39);
            btnIptal.TabIndex = 8;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;
            // 
            // btnTamam
            // 
            btnTamam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTamam.Location = new Point(246, 250);
            btnTamam.Name = "btnTamam";
            btnTamam.Size = new Size(117, 39);
            btnTamam.TabIndex = 9;
            btnTamam.Text = "Tamam";
            btnTamam.UseVisualStyleBackColor = true;
            btnTamam.Click += btnTamam_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(107, 211);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 10;
            label4.Text = "Cinsiyet";
            // 
            // KayıtFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(497, 379);
            Controls.Add(label4);
            Controls.Add(btnTamam);
            Controls.Add(btnIptal);
            Controls.Add(rdBayan);
            Controls.Add(rdBay);
            Controls.Add(label3);
            Controls.Add(txtSoyad);
            Controls.Add(label2);
            Controls.Add(msdTxtTel);
            Controls.Add(txtAd);
            Controls.Add(label1);
            Name = "KayıtFormu";
            Text = "KayıtFormu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnIptal;
        private Button btnTamam;
        private Label label4;
        public TextBox txtAd;
        public MaskedTextBox msdTxtTel;
        public TextBox txtSoyad;
        public RadioButton rdBay;
        public RadioButton rdBayan;
    }
}