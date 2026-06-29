namespace ToDoList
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
            TextFeld = new TextBox();
            PrioBox = new ComboBox();
            KategorieBox = new ComboBox();
            DatumWaehler = new DateTimePicker();
            KnopfNeu = new Button();
            Tabelle = new DataGridView();
            NotizFeld = new TextBox();
            KnopfNotiz = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            KnopfLoeschen = new Button();
            KnopfErledigt = new Button();
            aufgabeBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)Tabelle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)aufgabeBindingSource).BeginInit();
            SuspendLayout();
            // 
            // TextFeld
            // 
            TextFeld.Location = new Point(163, 108);
            TextFeld.Name = "TextFeld";
            TextFeld.Size = new Size(820, 30);
            TextFeld.TabIndex = 0;
            TextFeld.Text = "asf";
            TextFeld.TextChanged += TextFeld_TextChanged;
            // 
            // PrioBox
            // 
            PrioBox.FormattingEnabled = true;
            PrioBox.Items.AddRange(new object[] { "1 - Hoch", "2 - Mittel", "3 - Niedrig" });
            PrioBox.Location = new Point(163, 157);
            PrioBox.Name = "PrioBox";
            PrioBox.Size = new Size(169, 31);
            PrioBox.TabIndex = 1;
            // 
            // KategorieBox
            // 
            KategorieBox.FormattingEnabled = true;
            KategorieBox.Items.AddRange(new object[] { "Lernen", "Hausübung", "Freizeit", "Haushalt", "Einkaufen", "Sonstiges" });
            KategorieBox.Location = new Point(163, 203);
            KategorieBox.Name = "KategorieBox";
            KategorieBox.Size = new Size(169, 31);
            KategorieBox.TabIndex = 2;
            // 
            // DatumWaehler
            // 
            DatumWaehler.Format = DateTimePickerFormat.Short;
            DatumWaehler.Location = new Point(163, 250);
            DatumWaehler.Name = "DatumWaehler";
            DatumWaehler.Size = new Size(281, 30);
            DatumWaehler.TabIndex = 3;
            // 
            // KnopfNeu
            // 
            KnopfNeu.BackColor = Color.Thistle;
            KnopfNeu.Enabled = false;
            KnopfNeu.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            KnopfNeu.Location = new Point(52, 309);
            KnopfNeu.Name = "KnopfNeu";
            KnopfNeu.Size = new Size(932, 45);
            KnopfNeu.TabIndex = 4;
            KnopfNeu.Text = "Speichern";
            KnopfNeu.UseVisualStyleBackColor = false;
            KnopfNeu.Click += KnopfNeu_Click;
            // 
            // Tabelle
            // 
            Tabelle.AccessibleRole = AccessibleRole.PageTabList;
            Tabelle.AllowUserToAddRows = false;
            Tabelle.AllowUserToDeleteRows = false;
            Tabelle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Tabelle.BackgroundColor = Color.LavenderBlush;
            Tabelle.BorderStyle = BorderStyle.None;
            Tabelle.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            Tabelle.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            Tabelle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Tabelle.Location = new Point(52, 435);
            Tabelle.Name = "Tabelle";
            Tabelle.ReadOnly = true;
            Tabelle.RowHeadersWidth = 51;
            Tabelle.Size = new Size(930, 136);
            Tabelle.TabIndex = 5;
            Tabelle.SelectionChanged += Tabelle_SelectionChanged;
            // 
            // NotizFeld
            // 
            NotizFeld.Location = new Point(52, 773);
            NotizFeld.Multiline = true;
            NotizFeld.Name = "NotizFeld";
            NotizFeld.Size = new Size(931, 152);
            NotizFeld.TabIndex = 6;
            // 
            // KnopfNotiz
            // 
            KnopfNotiz.BackColor = Color.Thistle;
            KnopfNotiz.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            KnopfNotiz.Location = new Point(52, 931);
            KnopfNotiz.Name = "KnopfNotiz";
            KnopfNotiz.Size = new Size(197, 33);
            KnopfNotiz.TabIndex = 7;
            KnopfNotiz.Text = "Notiz speichern";
            KnopfNotiz.UseVisualStyleBackColor = false;
            KnopfNotiz.Click += KnopfNotiz_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(347, 23);
            label1.Name = "label1";
            label1.Size = new Size(309, 46);
            label1.TabIndex = 8;
            label1.Text = "Meine To-Do Liste";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(52, 118);
            label2.Name = "label2";
            label2.Size = new Size(84, 23);
            label2.TabIndex = 9;
            label2.Text = "Aufgabe:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(52, 165);
            label3.Name = "label3";
            label3.Size = new Size(82, 23);
            label3.TabIndex = 10;
            label3.Text = "Priorität:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(52, 211);
            label4.Name = "label4";
            label4.Size = new Size(93, 23);
            label4.TabIndex = 11;
            label4.Text = "Kategorie:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(52, 256);
            label5.Name = "label5";
            label5.Size = new Size(70, 23);
            label5.TabIndex = 12;
            label5.Text = "Datum:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(52, 747);
            label6.Name = "label6";
            label6.Size = new Size(296, 23);
            label6.TabIndex = 13;
            label6.Text = "Notizen zur ausgewählten Aufgabe:";
            // 
            // KnopfLoeschen
            // 
            KnopfLoeschen.BackColor = Color.White;
            KnopfLoeschen.FlatStyle = FlatStyle.Popup;
            KnopfLoeschen.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            KnopfLoeschen.ForeColor = Color.Black;
            KnopfLoeschen.Location = new Point(52, 628);
            KnopfLoeschen.Name = "KnopfLoeschen";
            KnopfLoeschen.Size = new Size(159, 33);
            KnopfLoeschen.TabIndex = 14;
            KnopfLoeschen.Text = "Aufgabe Löschen";
            KnopfLoeschen.UseVisualStyleBackColor = false;
            KnopfLoeschen.Click += KnopfLoeschen_Click;
            // 
            // KnopfErledigt
            // 
            KnopfErledigt.BackColor = Color.White;
            KnopfErledigt.FlatStyle = FlatStyle.Popup;
            KnopfErledigt.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            KnopfErledigt.Location = new Point(248, 628);
            KnopfErledigt.Name = "KnopfErledigt";
            KnopfErledigt.Size = new Size(196, 33);
            KnopfErledigt.TabIndex = 15;
            KnopfErledigt.Text = "Als erledigt markieren";
            KnopfErledigt.UseVisualStyleBackColor = false;
            KnopfErledigt.Click += KnopfErledigt_Click;
            // 
            // aufgabeBindingSource
            // 
            aufgabeBindingSource.DataSource = typeof(Aufgabe);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(1034, 991);
            Controls.Add(KnopfErledigt);
            Controls.Add(KnopfLoeschen);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(KnopfNotiz);
            Controls.Add(NotizFeld);
            Controls.Add(Tabelle);
            Controls.Add(KnopfNeu);
            Controls.Add(DatumWaehler);
            Controls.Add(KategorieBox);
            Controls.Add(PrioBox);
            Controls.Add(TextFeld);
            Font = new Font("Segoe UI", 10.2F);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)Tabelle).EndInit();
            ((System.ComponentModel.ISupportInitialize)aufgabeBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextFeld;
        private ComboBox PrioBox;
        private ComboBox KategorieBox;
        private DateTimePicker DatumWaehler;
        private Button KnopfNeu;
        private DataGridView Tabelle;
        private TextBox NotizFeld;
        private Button KnopfNotiz;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button KnopfLoeschen;
        private Button KnopfErledigt;
        private BindingSource aufgabeBindingSource;
    }
}
