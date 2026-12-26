namespace WebPonuka
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.grpVstupy = new System.Windows.Forms.GroupBox();
            this.grpVysledok = new System.Windows.Forms.GroupBox();
            this.lblKlient = new System.Windows.Forms.Label();
            this.txtKlient = new System.Windows.Forms.TextBox();
            this.lblTyp = new System.Windows.Forms.Label();
            this.cmbTyp = new System.Windows.Forms.ComboBox();
            this.lblStranky = new System.Windows.Forms.Label();
            this.nudStranky = new System.Windows.Forms.NumericUpDown();
            this.lblDoplnky = new System.Windows.Forms.Label();
            this.clbDoplnky = new System.Windows.Forms.CheckedListBox();
            this.lblRozp = new System.Windows.Forms.Label();
            this.nudRozpocet = new System.Windows.Forms.NumericUpDown();
            this.lblZlava = new System.Windows.Forms.Label();
            this.nudZlava = new System.Windows.Forms.NumericUpDown();
            this.lblTerm = new System.Windows.Forms.Label();
            this.dtpTermin = new System.Windows.Forms.DateTimePicker();
            this.lblHodiny = new System.Windows.Forms.Label();
            this.nudHodiny = new System.Windows.Forms.NumericUpDown();
            this.chkVikend = new System.Windows.Forms.CheckBox();
            this.btnVypocitaj = new System.Windows.Forms.Button();
            this.btnVymaz = new System.Windows.Forms.Button();
            this.dgvPolozky = new System.Windows.Forms.DataGridView();
            this.lblCena = new System.Windows.Forms.Label();
            this.lblPouzite = new System.Windows.Forms.Label();
            this.pbRozpocet = new System.Windows.Forms.ProgressBar();
            this.lblRozpocet = new System.Windows.Forms.Label();
            this.lblTermin = new System.Windows.Forms.Label();
            this.btnUloz = new System.Windows.Forms.Button();
            this.lblStav = new System.Windows.Forms.Label();
            this.colPolozka = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHodiny = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.grpVstupy.SuspendLayout();
            this.grpVysledok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStranky)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRozpocet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudZlava)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHodiny)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPolozky)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // grpVstupy
            // 
            this.grpVstupy.Controls.Add(this.lblKlient);
            this.grpVstupy.Controls.Add(this.txtKlient);
            this.grpVstupy.Controls.Add(this.lblTyp);
            this.grpVstupy.Controls.Add(this.cmbTyp);
            this.grpVstupy.Controls.Add(this.lblStranky);
            this.grpVstupy.Controls.Add(this.nudStranky);
            this.grpVstupy.Controls.Add(this.lblDoplnky);
            this.grpVstupy.Controls.Add(this.clbDoplnky);
            this.grpVstupy.Controls.Add(this.lblRozp);
            this.grpVstupy.Controls.Add(this.nudRozpocet);
            this.grpVstupy.Controls.Add(this.lblZlava);
            this.grpVstupy.Controls.Add(this.nudZlava);
            this.grpVstupy.Controls.Add(this.lblTerm);
            this.grpVstupy.Controls.Add(this.dtpTermin);
            this.grpVstupy.Controls.Add(this.lblHodiny);
            this.grpVstupy.Controls.Add(this.nudHodiny);
            this.grpVstupy.Controls.Add(this.chkVikend);
            this.grpVstupy.Controls.Add(this.btnVypocitaj);
            this.grpVstupy.Controls.Add(this.btnVymaz);
            this.grpVstupy.Location = new System.Drawing.Point(12, 12);
            this.grpVstupy.Name = "grpVstupy";
            this.grpVstupy.Size = new System.Drawing.Size(375, 530);
            this.grpVstupy.TabIndex = 0;
            this.grpVstupy.Text = "Údaje o zákazke";
            // 
            // grpVysledok
            // 
            this.grpVysledok.Controls.Add(this.dgvPolozky);
            this.grpVysledok.Controls.Add(this.lblCena);
            this.grpVysledok.Controls.Add(this.lblPouzite);
            this.grpVysledok.Controls.Add(this.pbRozpocet);
            this.grpVysledok.Controls.Add(this.lblRozpocet);
            this.grpVysledok.Controls.Add(this.lblTermin);
            this.grpVysledok.Controls.Add(this.btnUloz);
            this.grpVysledok.Location = new System.Drawing.Point(400, 12);
            this.grpVysledok.Name = "grpVysledok";
            this.grpVysledok.Size = new System.Drawing.Size(470, 530);
            this.grpVysledok.TabIndex = 1;
            this.grpVysledok.Text = "Ponuka";
            // 
            // lblKlient
            // 
            this.lblKlient.Location = new System.Drawing.Point(15, 33);
            this.lblKlient.Name = "lblKlient";
            this.lblKlient.TabIndex = 0;
            this.lblKlient.AutoSize = true;
            this.lblKlient.Text = "Meno klienta:";
            // 
            // txtKlient
            // 
            this.txtKlient.Location = new System.Drawing.Point(170, 30);
            this.txtKlient.Name = "txtKlient";
            this.txtKlient.Size = new System.Drawing.Size(170, 25);
            this.txtKlient.TabIndex = 1;
            this.txtKlient.MaxLength = 50;
            this.txtKlient.TextChanged += new System.EventHandler(this.vstup_Zmena);
            // 
            // lblTyp
            // 
            this.lblTyp.Location = new System.Drawing.Point(15, 68);
            this.lblTyp.Name = "lblTyp";
            this.lblTyp.TabIndex = 2;
            this.lblTyp.AutoSize = true;
            this.lblTyp.Text = "Typ webu:";
            // 
            // cmbTyp
            // 
            this.cmbTyp.Location = new System.Drawing.Point(170, 65);
            this.cmbTyp.Name = "cmbTyp";
            this.cmbTyp.Size = new System.Drawing.Size(170, 25);
            this.cmbTyp.TabIndex = 3;
            this.cmbTyp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTyp.SelectedIndexChanged += new System.EventHandler(this.vstup_Zmena);
            // 
            // lblStranky
            // 
            this.lblStranky.Location = new System.Drawing.Point(15, 103);
            this.lblStranky.Name = "lblStranky";
            this.lblStranky.TabIndex = 4;
            this.lblStranky.AutoSize = true;
            this.lblStranky.Text = "Počet podstránok:";
            // 
            // nudStranky
            // 
            this.nudStranky.Location = new System.Drawing.Point(170, 100);
            this.nudStranky.Name = "nudStranky";
            this.nudStranky.Size = new System.Drawing.Size(170, 25);
            this.nudStranky.TabIndex = 5;
            this.nudStranky.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudStranky.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudStranky.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudStranky.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudStranky.ValueChanged += new System.EventHandler(this.vstup_Zmena);
            // 
            // lblDoplnky
            // 
            this.lblDoplnky.Location = new System.Drawing.Point(15, 138);
            this.lblDoplnky.Name = "lblDoplnky";
            this.lblDoplnky.TabIndex = 6;
            this.lblDoplnky.AutoSize = true;
            this.lblDoplnky.Text = "Doplnky:";
            // 
            // clbDoplnky
            // 
            this.clbDoplnky.Location = new System.Drawing.Point(15, 160);
            this.clbDoplnky.Name = "clbDoplnky";
            this.clbDoplnky.Size = new System.Drawing.Size(325, 130);
            this.clbDoplnky.TabIndex = 7;
            this.clbDoplnky.CheckOnClick = true;
            this.clbDoplnky.IntegralHeight = false;
            this.clbDoplnky.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbDoplnky_ItemCheck);
            // 
            // lblRozp
            // 
            this.lblRozp.Location = new System.Drawing.Point(15, 308);
            this.lblRozp.Name = "lblRozp";
            this.lblRozp.TabIndex = 8;
            this.lblRozp.AutoSize = true;
            this.lblRozp.Text = "Rozpočet klienta (€):";
            // 
            // nudRozpocet
            // 
            this.nudRozpocet.Location = new System.Drawing.Point(170, 305);
            this.nudRozpocet.Name = "nudRozpocet";
            this.nudRozpocet.Size = new System.Drawing.Size(170, 25);
            this.nudRozpocet.TabIndex = 9;
            this.nudRozpocet.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudRozpocet.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            this.nudRozpocet.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudRozpocet.Value = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudRozpocet.ValueChanged += new System.EventHandler(this.vstup_Zmena);
            // 
            // lblZlava
            // 
            this.lblZlava.Location = new System.Drawing.Point(15, 343);
            this.lblZlava.Name = "lblZlava";
            this.lblZlava.TabIndex = 10;
            this.lblZlava.AutoSize = true;
            this.lblZlava.Text = "Zľava (%):";
            // 
            // nudZlava
            // 
            this.nudZlava.Location = new System.Drawing.Point(170, 340);
            this.nudZlava.Name = "nudZlava";
            this.nudZlava.Size = new System.Drawing.Size(170, 25);
            this.nudZlava.TabIndex = 11;
            this.nudZlava.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudZlava.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudZlava.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudZlava.Value = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudZlava.ValueChanged += new System.EventHandler(this.vstup_Zmena);
            // 
            // lblTerm
            // 
            this.lblTerm.Location = new System.Drawing.Point(15, 378);
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.TabIndex = 12;
            this.lblTerm.AutoSize = true;
            this.lblTerm.Text = "Termín odovzdania:";
            // 
            // dtpTermin
            // 
            this.dtpTermin.Location = new System.Drawing.Point(170, 375);
            this.dtpTermin.Name = "dtpTermin";
            this.dtpTermin.Size = new System.Drawing.Size(170, 25);
            this.dtpTermin.TabIndex = 13;
            this.dtpTermin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTermin.ValueChanged += new System.EventHandler(this.vstup_Zmena);
            // 
            // lblHodiny
            // 
            this.lblHodiny.Location = new System.Drawing.Point(15, 413);
            this.lblHodiny.Name = "lblHodiny";
            this.lblHodiny.TabIndex = 14;
            this.lblHodiny.AutoSize = true;
            this.lblHodiny.Text = "Hodín práce denne:";
            // 
            // nudHodiny
            // 
            this.nudHodiny.Location = new System.Drawing.Point(170, 410);
            this.nudHodiny.Name = "nudHodiny";
            this.nudHodiny.Size = new System.Drawing.Size(170, 25);
            this.nudHodiny.TabIndex = 15;
            this.nudHodiny.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudHodiny.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            this.nudHodiny.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudHodiny.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.nudHodiny.ValueChanged += new System.EventHandler(this.vstup_Zmena);
            // 
            // chkVikend
            // 
            this.chkVikend.Location = new System.Drawing.Point(170, 443);
            this.chkVikend.Name = "chkVikend";
            this.chkVikend.TabIndex = 16;
            this.chkVikend.AutoSize = true;
            this.chkVikend.Text = "Pracujem aj cez víkend";
            this.chkVikend.UseVisualStyleBackColor = true;
            this.chkVikend.CheckedChanged += new System.EventHandler(this.vstup_Zmena);
            // 
            // btnVypocitaj
            // 
            this.btnVypocitaj.Location = new System.Drawing.Point(15, 480);
            this.btnVypocitaj.Name = "btnVypocitaj";
            this.btnVypocitaj.Size = new System.Drawing.Size(205, 35);
            this.btnVypocitaj.TabIndex = 17;
            this.btnVypocitaj.Text = "Vypočítať";
            this.btnVypocitaj.UseVisualStyleBackColor = true;
            this.btnVypocitaj.Click += new System.EventHandler(this.btnVypocitaj_Click);
            // 
            // btnVymaz
            // 
            this.btnVymaz.Location = new System.Drawing.Point(230, 480);
            this.btnVymaz.Name = "btnVymaz";
            this.btnVymaz.Size = new System.Drawing.Size(110, 35);
            this.btnVymaz.TabIndex = 18;
            this.btnVymaz.Text = "Vymazať";
            this.btnVymaz.UseVisualStyleBackColor = true;
            this.btnVymaz.Click += new System.EventHandler(this.btnVymaz_Click);
            // 
            // dgvPolozky
            // 
            this.dgvPolozky.Location = new System.Drawing.Point(15, 30);
            this.dgvPolozky.Name = "dgvPolozky";
            this.dgvPolozky.Size = new System.Drawing.Size(440, 265);
            this.dgvPolozky.TabIndex = 0;
            this.dgvPolozky.AllowUserToAddRows = false;
            this.dgvPolozky.AllowUserToDeleteRows = false;
            this.dgvPolozky.AllowUserToResizeRows = false;
            this.dgvPolozky.ReadOnly = true;
            this.dgvPolozky.RowHeadersVisible = false;
            this.dgvPolozky.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvPolozky.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPolozky.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPolozky.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPolozka,
            this.colHodiny,
            this.colCena});
            // 
            // lblCena
            // 
            this.lblCena.Location = new System.Drawing.Point(12, 305);
            this.lblCena.Name = "lblCena";
            this.lblCena.Size = new System.Drawing.Size(440, 32);
            this.lblCena.TabIndex = 1;
            this.lblCena.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblCena.Text = "Cena spolu: -";
            // 
            // lblPouzite
            // 
            this.lblPouzite.Location = new System.Drawing.Point(15, 348);
            this.lblPouzite.Name = "lblPouzite";
            this.lblPouzite.TabIndex = 2;
            this.lblPouzite.AutoSize = true;
            this.lblPouzite.Text = "Využitie rozpočtu klienta:";
            // 
            // pbRozpocet
            // 
            this.pbRozpocet.Location = new System.Drawing.Point(15, 370);
            this.pbRozpocet.Name = "pbRozpocet";
            this.pbRozpocet.Size = new System.Drawing.Size(440, 20);
            this.pbRozpocet.TabIndex = 3;
            // 
            // lblRozpocet
            // 
            this.lblRozpocet.Location = new System.Drawing.Point(12, 395);
            this.lblRozpocet.Name = "lblRozpocet";
            this.lblRozpocet.Size = new System.Drawing.Size(440, 22);
            this.lblRozpocet.TabIndex = 4;
            // 
            // lblTermin
            // 
            this.lblTermin.Location = new System.Drawing.Point(12, 428);
            this.lblTermin.Name = "lblTermin";
            this.lblTermin.Size = new System.Drawing.Size(440, 40);
            this.lblTermin.TabIndex = 5;
            // 
            // btnUloz
            // 
            this.btnUloz.Location = new System.Drawing.Point(15, 480);
            this.btnUloz.Name = "btnUloz";
            this.btnUloz.Size = new System.Drawing.Size(440, 35);
            this.btnUloz.TabIndex = 6;
            this.btnUloz.Enabled = false;
            this.btnUloz.Text = "Uložiť ponuku";
            this.btnUloz.UseVisualStyleBackColor = true;
            this.btnUloz.Click += new System.EventHandler(this.btnUloz_Click);
            // 
            // lblStav
            // 
            this.lblStav.Location = new System.Drawing.Point(12, 550);
            this.lblStav.Name = "lblStav";
            this.lblStav.Size = new System.Drawing.Size(858, 22);
            this.lblStav.TabIndex = 2;
            // 
            // colPolozka
            // 
            this.colPolozka.HeaderText = "Položka";
            this.colPolozka.Name = "colPolozka";
            this.colPolozka.ReadOnly = true;
            this.colPolozka.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPolozka.Width = 230;
            // 
            // colHodiny
            // 
            this.colHodiny.HeaderText = "Hodiny";
            this.colHodiny.Name = "colHodiny";
            this.colHodiny.ReadOnly = true;
            this.colHodiny.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colHodiny.Width = 90;
            // 
            // colCena
            // 
            this.colCena.HeaderText = "Cena (€)";
            this.colCena.Name = "colCena";
            this.colCena.ReadOnly = true;
            this.colCena.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCena.Width = 100;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "txt";
            this.saveFileDialog1.Filter = "Textový súbor (*.txt)|*.txt";
            // 
            // Form1
            // 
            this.AcceptButton = this.btnVypocitaj;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(884, 580);
            this.Controls.Add(this.grpVstupy);
            this.Controls.Add(this.grpVysledok);
            this.Controls.Add(this.lblStav);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WebPonuka - cenová ponuka na web";
            this.grpVstupy.ResumeLayout(false);
            this.grpVstupy.PerformLayout();
            this.grpVysledok.ResumeLayout(false);
            this.grpVysledok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStranky)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRozpocet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudZlava)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHodiny)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPolozky)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpVstupy;
        private System.Windows.Forms.GroupBox grpVysledok;
        private System.Windows.Forms.Label lblKlient;
        private System.Windows.Forms.TextBox txtKlient;
        private System.Windows.Forms.Label lblTyp;
        private System.Windows.Forms.ComboBox cmbTyp;
        private System.Windows.Forms.Label lblStranky;
        private System.Windows.Forms.NumericUpDown nudStranky;
        private System.Windows.Forms.Label lblDoplnky;
        private System.Windows.Forms.CheckedListBox clbDoplnky;
        private System.Windows.Forms.Label lblRozp;
        private System.Windows.Forms.NumericUpDown nudRozpocet;
        private System.Windows.Forms.Label lblZlava;
        private System.Windows.Forms.NumericUpDown nudZlava;
        private System.Windows.Forms.Label lblTerm;
        private System.Windows.Forms.DateTimePicker dtpTermin;
        private System.Windows.Forms.Label lblHodiny;
        private System.Windows.Forms.NumericUpDown nudHodiny;
        private System.Windows.Forms.CheckBox chkVikend;
        private System.Windows.Forms.Button btnVypocitaj;
        private System.Windows.Forms.Button btnVymaz;
        private System.Windows.Forms.DataGridView dgvPolozky;
        private System.Windows.Forms.Label lblCena;
        private System.Windows.Forms.Label lblPouzite;
        private System.Windows.Forms.ProgressBar pbRozpocet;
        private System.Windows.Forms.Label lblRozpocet;
        private System.Windows.Forms.Label lblTermin;
        private System.Windows.Forms.Button btnUloz;
        private System.Windows.Forms.Label lblStav;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPolozka;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHodiny;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCena;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}
