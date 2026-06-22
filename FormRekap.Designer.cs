namespace ProjectUCP1_LayananDesa
{
    partial class FormRekap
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
            this.cbJenisSurat = new System.Windows.Forms.ComboBox();
            this.txtTahun = new System.Windows.Forms.NumericUpDown();
            this.btnLoad = new System.Windows.Forms.Button();
            this.dgvRekap = new System.Windows.Forms.DataGridView();
            this.btnCetak = new System.Windows.Forms.Button();
            this.JenisSurat = new System.Windows.Forms.Label();
            this.TahunPengajuan = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.txtTahun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRekap)).BeginInit();
            this.SuspendLayout();
            // 
            // cbJenisSurat
            // 
            this.cbJenisSurat.FormattingEnabled = true;
            this.cbJenisSurat.Location = new System.Drawing.Point(104, 63);
            this.cbJenisSurat.Name = "cbJenisSurat";
            this.cbJenisSurat.Size = new System.Drawing.Size(225, 24);
            this.cbJenisSurat.TabIndex = 0;
            // 
            // txtTahun
            // 
            this.txtTahun.Location = new System.Drawing.Point(501, 64);
            this.txtTahun.Maximum = new decimal(new int[] {
            2030,
            0,
            0,
            0});
            this.txtTahun.Minimum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.txtTahun.Name = "txtTahun";
            this.txtTahun.Size = new System.Drawing.Size(120, 22);
            this.txtTahun.TabIndex = 1;
            this.txtTahun.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(699, 53);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(89, 33);
            this.btnLoad.TabIndex = 2;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // dgvRekap
            // 
            this.dgvRekap.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRekap.Location = new System.Drawing.Point(12, 99);
            this.dgvRekap.Name = "dgvRekap";
            this.dgvRekap.RowHeadersWidth = 51;
            this.dgvRekap.RowTemplate.Height = 24;
            this.dgvRekap.Size = new System.Drawing.Size(776, 305);
            this.dgvRekap.TabIndex = 3;
            // 
            // btnCetak
            // 
            this.btnCetak.Location = new System.Drawing.Point(687, 410);
            this.btnCetak.Name = "btnCetak";
            this.btnCetak.Size = new System.Drawing.Size(101, 37);
            this.btnCetak.TabIndex = 4;
            this.btnCetak.Text = "Cetak";
            this.btnCetak.UseVisualStyleBackColor = true;
            this.btnCetak.Click += new System.EventHandler(this.btnCetak_Click);
            // 
            // JenisSurat
            // 
            this.JenisSurat.AutoSize = true;
            this.JenisSurat.Location = new System.Drawing.Point(25, 66);
            this.JenisSurat.Name = "JenisSurat";
            this.JenisSurat.Size = new System.Drawing.Size(73, 16);
            this.JenisSurat.TabIndex = 5;
            this.JenisSurat.Text = "Jenis Surat";
            // 
            // TahunPengajuan
            // 
            this.TahunPengajuan.AutoSize = true;
            this.TahunPengajuan.Location = new System.Drawing.Point(382, 67);
            this.TahunPengajuan.Name = "TahunPengajuan";
            this.TahunPengajuan.Size = new System.Drawing.Size(113, 16);
            this.TahunPengajuan.TabIndex = 6;
            this.TahunPengajuan.Text = "Tahun Pengajuan";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(285, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(228, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "REKAP DATA PENGAJUAN SURAT";
            // 
            // FormRekap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TahunPengajuan);
            this.Controls.Add(this.JenisSurat);
            this.Controls.Add(this.btnCetak);
            this.Controls.Add(this.dgvRekap);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.txtTahun);
            this.Controls.Add(this.cbJenisSurat);
            this.Name = "FormRekap";
            this.Text = "FormRekap";
            this.Load += new System.EventHandler(this.FormRekap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtTahun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRekap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cbJenisSurat;
        private System.Windows.Forms.NumericUpDown txtTahun;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.DataGridView dgvRekap;
        private System.Windows.Forms.Button btnCetak;
        private System.Windows.Forms.Label JenisSurat;
        private System.Windows.Forms.Label TahunPengajuan;
        private System.Windows.Forms.Label label1;
    }
}