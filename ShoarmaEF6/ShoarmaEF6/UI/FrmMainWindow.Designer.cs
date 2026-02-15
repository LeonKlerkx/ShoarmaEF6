
namespace ShoarmaEF6
{
    partial class FrmMainWindow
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
            this.msMenu = new System.Windows.Forms.MenuStrip();
            this.beheerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.afsluitenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.overzichtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toevoegenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.overzichtToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toevoegenToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.bestellingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.overzichtToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toevoegenToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.klantToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.overzichtToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toevoegenToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.msMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // msMenu
            // 
            this.msMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.beheerToolStripMenuItem,
            this.toolStripMenuItem1,
            this.productToolStripMenuItem,
            this.bestellingToolStripMenuItem,
            this.klantToolStripMenuItem});
            this.msMenu.Location = new System.Drawing.Point(0, 0);
            this.msMenu.Name = "msMenu";
            this.msMenu.Size = new System.Drawing.Size(800, 24);
            this.msMenu.TabIndex = 0;
            this.msMenu.Text = "menuStrip1";
            // 
            // beheerToolStripMenuItem
            // 
            this.beheerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.afsluitenToolStripMenuItem});
            this.beheerToolStripMenuItem.Font = new System.Drawing.Font("Arial", 9F);
            this.beheerToolStripMenuItem.Name = "beheerToolStripMenuItem";
            this.beheerToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.beheerToolStripMenuItem.Text = "&Bestand";
            // 
            // afsluitenToolStripMenuItem
            // 
            this.afsluitenToolStripMenuItem.Name = "afsluitenToolStripMenuItem";
            this.afsluitenToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.afsluitenToolStripMenuItem.Text = "Afsluiten";
            this.afsluitenToolStripMenuItem.Click += new System.EventHandler(this.afsluitenToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.overzichtToolStripMenuItem,
            this.toevoegenToolStripMenuItem});
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Arial", 9F);
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(87, 20);
            this.toolStripMenuItem1.Text = "&Restaurants";
            // 
            // overzichtToolStripMenuItem
            // 
            this.overzichtToolStripMenuItem.Name = "overzichtToolStripMenuItem";
            this.overzichtToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
            this.overzichtToolStripMenuItem.Text = "Overzicht";
            this.overzichtToolStripMenuItem.Click += new System.EventHandler(this.overzichtToolStripMenuItem_Click);
            // 
            // toevoegenToolStripMenuItem
            // 
            this.toevoegenToolStripMenuItem.Name = "toevoegenToolStripMenuItem";
            this.toevoegenToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
            this.toevoegenToolStripMenuItem.Text = "Toevoegen";
            this.toevoegenToolStripMenuItem.Click += new System.EventHandler(this.toevoegenToolStripMenuItem_Click);
            // 
            // productToolStripMenuItem
            // 
            this.productToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.overzichtToolStripMenuItem1,
            this.toevoegenToolStripMenuItem1});
            this.productToolStripMenuItem.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productToolStripMenuItem.Name = "productToolStripMenuItem";
            this.productToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            this.productToolStripMenuItem.Text = "&Producten";
            // 
            // overzichtToolStripMenuItem1
            // 
            this.overzichtToolStripMenuItem1.Name = "overzichtToolStripMenuItem1";
            this.overzichtToolStripMenuItem1.Size = new System.Drawing.Size(134, 22);
            this.overzichtToolStripMenuItem1.Text = "Overzicht";
            this.overzichtToolStripMenuItem1.Click += new System.EventHandler(this.overzichtToolStripMenuItem1_Click);
            // 
            // toevoegenToolStripMenuItem1
            // 
            this.toevoegenToolStripMenuItem1.Name = "toevoegenToolStripMenuItem1";
            this.toevoegenToolStripMenuItem1.Size = new System.Drawing.Size(134, 22);
            this.toevoegenToolStripMenuItem1.Text = "Toevoegen";
            this.toevoegenToolStripMenuItem1.Click += new System.EventHandler(this.toevoegenToolStripMenuItem1_Click);
            // 
            // bestellingToolStripMenuItem
            // 
            this.bestellingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.overzichtToolStripMenuItem2,
            this.toevoegenToolStripMenuItem2});
            this.bestellingToolStripMenuItem.Font = new System.Drawing.Font("Arial", 9F);
            this.bestellingToolStripMenuItem.Name = "bestellingToolStripMenuItem";
            this.bestellingToolStripMenuItem.Size = new System.Drawing.Size(88, 20);
            this.bestellingToolStripMenuItem.Text = "&Bestellingen";
            // 
            // overzichtToolStripMenuItem2
            // 
            this.overzichtToolStripMenuItem2.Name = "overzichtToolStripMenuItem2";
            this.overzichtToolStripMenuItem2.Size = new System.Drawing.Size(134, 22);
            this.overzichtToolStripMenuItem2.Text = "Overzicht";
            this.overzichtToolStripMenuItem2.Click += new System.EventHandler(this.overzichtToolStripMenuItem2_Click);
            // 
            // toevoegenToolStripMenuItem2
            // 
            this.toevoegenToolStripMenuItem2.Name = "toevoegenToolStripMenuItem2";
            this.toevoegenToolStripMenuItem2.Size = new System.Drawing.Size(134, 22);
            this.toevoegenToolStripMenuItem2.Text = "Toevoegen";
            this.toevoegenToolStripMenuItem2.Click += new System.EventHandler(this.toevoegenToolStripMenuItem2_Click);
            // 
            // klantToolStripMenuItem
            // 
            this.klantToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.overzichtToolStripMenuItem3,
            this.toevoegenToolStripMenuItem3});
            this.klantToolStripMenuItem.Font = new System.Drawing.Font("Arial", 9F);
            this.klantToolStripMenuItem.Name = "klantToolStripMenuItem";
            this.klantToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.klantToolStripMenuItem.Text = "&Klanten";
            // 
            // overzichtToolStripMenuItem3
            // 
            this.overzichtToolStripMenuItem3.Name = "overzichtToolStripMenuItem3";
            this.overzichtToolStripMenuItem3.Size = new System.Drawing.Size(180, 22);
            this.overzichtToolStripMenuItem3.Text = "Overzicht";
            this.overzichtToolStripMenuItem3.Click += new System.EventHandler(this.overzichtToolStripMenuItem3_Click);
            // 
            // toevoegenToolStripMenuItem3
            // 
            this.toevoegenToolStripMenuItem3.Name = "toevoegenToolStripMenuItem3";
            this.toevoegenToolStripMenuItem3.Size = new System.Drawing.Size(180, 22);
            this.toevoegenToolStripMenuItem3.Text = "Toevoegen";
            this.toevoegenToolStripMenuItem3.Click += new System.EventHandler(this.toevoegenToolStripMenuItem3_Click);
            // 
            // FrmMainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 485);
            this.Controls.Add(this.msMenu);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.msMenu;
            this.Name = "FrmMainWindow";
            this.Text = "Beheerapplicatie Shoarma";
            this.msMenu.ResumeLayout(false);
            this.msMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msMenu;
        private System.Windows.Forms.ToolStripMenuItem beheerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem afsluitenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem overzichtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toevoegenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem overzichtToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toevoegenToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem bestellingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem overzichtToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem toevoegenToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem klantToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem overzichtToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toevoegenToolStripMenuItem3;
    }
}

