namespace NTP_Banka_Sistemi
{
    partial class frmAnaSayfa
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.çıkışToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşterilerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriEkleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriSilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriListeleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriGüncelleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriAraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kartToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kartEkleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kartSilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kartGüncelleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kartListeleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kartAraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.işlemlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.işlemAraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.işlemListeleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.paraTransferleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transferListeleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transferAraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem,
            this.müşterilerToolStripMenuItem,
            this.kartToolStripMenuItem,
            this.işlemlerToolStripMenuItem,
            this.paraTransferleriToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(869, 27);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyaToolStripMenuItem
            // 
            this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.çıkışToolStripMenuItem});
            this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(59, 23);
            this.dosyaToolStripMenuItem.Text = "Dosya";
            // 
            // çıkışToolStripMenuItem
            // 
            this.çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            this.çıkışToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.çıkışToolStripMenuItem.Size = new System.Drawing.Size(157, 24);
            this.çıkışToolStripMenuItem.Text = "Çıkış";
            this.çıkışToolStripMenuItem.Click += new System.EventHandler(this.çıkışToolStripMenuItem_Click);
            // 
            // müşterilerToolStripMenuItem
            // 
            this.müşterilerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.müşteriEkleToolStripMenuItem,
            this.müşteriSilToolStripMenuItem,
            this.müşteriListeleToolStripMenuItem,
            this.müşteriGüncelleToolStripMenuItem,
            this.müşteriAraToolStripMenuItem});
            this.müşterilerToolStripMenuItem.Name = "müşterilerToolStripMenuItem";
            this.müşterilerToolStripMenuItem.Size = new System.Drawing.Size(83, 23);
            this.müşterilerToolStripMenuItem.Text = "Müşteriler";
            // 
            // müşteriEkleToolStripMenuItem
            // 
            this.müşteriEkleToolStripMenuItem.Name = "müşteriEkleToolStripMenuItem";
            this.müşteriEkleToolStripMenuItem.Size = new System.Drawing.Size(181, 24);
            this.müşteriEkleToolStripMenuItem.Text = "Müşteri Ekle";
            this.müşteriEkleToolStripMenuItem.Click += new System.EventHandler(this.müşteriEkleToolStripMenuItem_Click);
            // 
            // müşteriSilToolStripMenuItem
            // 
            this.müşteriSilToolStripMenuItem.Name = "müşteriSilToolStripMenuItem";
            this.müşteriSilToolStripMenuItem.Size = new System.Drawing.Size(181, 24);
            this.müşteriSilToolStripMenuItem.Text = "Müşteri Sil";
            this.müşteriSilToolStripMenuItem.Click += new System.EventHandler(this.müşteriSilToolStripMenuItem_Click);
            // 
            // müşteriListeleToolStripMenuItem
            // 
            this.müşteriListeleToolStripMenuItem.Name = "müşteriListeleToolStripMenuItem";
            this.müşteriListeleToolStripMenuItem.Size = new System.Drawing.Size(181, 24);
            this.müşteriListeleToolStripMenuItem.Text = "Müşteri Listele";
            this.müşteriListeleToolStripMenuItem.Click += new System.EventHandler(this.müşteriListeleToolStripMenuItem_Click);
            // 
            // müşteriGüncelleToolStripMenuItem
            // 
            this.müşteriGüncelleToolStripMenuItem.Name = "müşteriGüncelleToolStripMenuItem";
            this.müşteriGüncelleToolStripMenuItem.Size = new System.Drawing.Size(181, 24);
            this.müşteriGüncelleToolStripMenuItem.Text = "Müşteri Güncelle";
            this.müşteriGüncelleToolStripMenuItem.Click += new System.EventHandler(this.müşteriGüncelleToolStripMenuItem_Click);
            // 
            // müşteriAraToolStripMenuItem
            // 
            this.müşteriAraToolStripMenuItem.Name = "müşteriAraToolStripMenuItem";
            this.müşteriAraToolStripMenuItem.Size = new System.Drawing.Size(181, 24);
            this.müşteriAraToolStripMenuItem.Text = "Müşteri Ara";
            this.müşteriAraToolStripMenuItem.Click += new System.EventHandler(this.müşteriAraToolStripMenuItem_Click);
            // 
            // kartToolStripMenuItem
            // 
            this.kartToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kartEkleToolStripMenuItem,
            this.kartSilToolStripMenuItem,
            this.kartGüncelleToolStripMenuItem,
            this.kartListeleToolStripMenuItem,
            this.kartAraToolStripMenuItem});
            this.kartToolStripMenuItem.Name = "kartToolStripMenuItem";
            this.kartToolStripMenuItem.Size = new System.Drawing.Size(61, 23);
            this.kartToolStripMenuItem.Text = "Kartlar";
            // 
            // kartEkleToolStripMenuItem
            // 
            this.kartEkleToolStripMenuItem.Name = "kartEkleToolStripMenuItem";
            this.kartEkleToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.kartEkleToolStripMenuItem.Text = "Kart Ekle";
            this.kartEkleToolStripMenuItem.Click += new System.EventHandler(this.kartEkleToolStripMenuItem_Click);
            // 
            // kartSilToolStripMenuItem
            // 
            this.kartSilToolStripMenuItem.Name = "kartSilToolStripMenuItem";
            this.kartSilToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.kartSilToolStripMenuItem.Text = "Kart Sil";
            this.kartSilToolStripMenuItem.Click += new System.EventHandler(this.kartSilToolStripMenuItem_Click);
            // 
            // kartGüncelleToolStripMenuItem
            // 
            this.kartGüncelleToolStripMenuItem.Name = "kartGüncelleToolStripMenuItem";
            this.kartGüncelleToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.kartGüncelleToolStripMenuItem.Text = "Kart Güncelle";
            this.kartGüncelleToolStripMenuItem.Click += new System.EventHandler(this.kartGüncelleToolStripMenuItem_Click);
            // 
            // kartListeleToolStripMenuItem
            // 
            this.kartListeleToolStripMenuItem.Name = "kartListeleToolStripMenuItem";
            this.kartListeleToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.kartListeleToolStripMenuItem.Text = "Kart Listele";
            this.kartListeleToolStripMenuItem.Click += new System.EventHandler(this.kartListeleToolStripMenuItem_Click);
            // 
            // kartAraToolStripMenuItem
            // 
            this.kartAraToolStripMenuItem.Name = "kartAraToolStripMenuItem";
            this.kartAraToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.kartAraToolStripMenuItem.Text = "Kart Ara";
            this.kartAraToolStripMenuItem.Click += new System.EventHandler(this.kartAraToolStripMenuItem_Click);
            // 
            // işlemlerToolStripMenuItem
            // 
            this.işlemlerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.işlemAraToolStripMenuItem,
            this.işlemListeleToolStripMenuItem});
            this.işlemlerToolStripMenuItem.Name = "işlemlerToolStripMenuItem";
            this.işlemlerToolStripMenuItem.Size = new System.Drawing.Size(68, 23);
            this.işlemlerToolStripMenuItem.Text = "İşlemler";
            // 
            // işlemAraToolStripMenuItem
            // 
            this.işlemAraToolStripMenuItem.Name = "işlemAraToolStripMenuItem";
            this.işlemAraToolStripMenuItem.Size = new System.Drawing.Size(152, 24);
            this.işlemAraToolStripMenuItem.Text = "İşlem Ara";
            this.işlemAraToolStripMenuItem.Click += new System.EventHandler(this.işlemAraToolStripMenuItem_Click);
            // 
            // işlemListeleToolStripMenuItem
            // 
            this.işlemListeleToolStripMenuItem.Name = "işlemListeleToolStripMenuItem";
            this.işlemListeleToolStripMenuItem.Size = new System.Drawing.Size(152, 24);
            this.işlemListeleToolStripMenuItem.Text = "İşlem Listele";
            this.işlemListeleToolStripMenuItem.Click += new System.EventHandler(this.işlemListeleToolStripMenuItem_Click);
            // 
            // paraTransferleriToolStripMenuItem
            // 
            this.paraTransferleriToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.transferListeleToolStripMenuItem,
            this.transferAraToolStripMenuItem});
            this.paraTransferleriToolStripMenuItem.Name = "paraTransferleriToolStripMenuItem";
            this.paraTransferleriToolStripMenuItem.Size = new System.Drawing.Size(118, 23);
            this.paraTransferleriToolStripMenuItem.Text = "Para Transferleri";
            // 
            // transferListeleToolStripMenuItem
            // 
            this.transferListeleToolStripMenuItem.Name = "transferListeleToolStripMenuItem";
            this.transferListeleToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.transferListeleToolStripMenuItem.Text = "Transfer Listele";
            this.transferListeleToolStripMenuItem.Click += new System.EventHandler(this.transferListeleToolStripMenuItem_Click);
            // 
            // transferAraToolStripMenuItem
            // 
            this.transferAraToolStripMenuItem.Name = "transferAraToolStripMenuItem";
            this.transferAraToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.transferAraToolStripMenuItem.Text = "Transfer Ara";
            this.transferAraToolStripMenuItem.Click += new System.EventHandler(this.transferAraToolStripMenuItem_Click);
            // 
            // frmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(869, 481);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmAnaSayfa";
            this.Text = "frmAnaSayfa";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem çıkışToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşterilerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriEkleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriSilToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriListeleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriGüncelleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriAraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kartToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kartEkleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kartSilToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kartGüncelleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kartListeleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kartAraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem işlemlerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem işlemAraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem işlemListeleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paraTransferleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem transferListeleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem transferAraToolStripMenuItem;
    }
}