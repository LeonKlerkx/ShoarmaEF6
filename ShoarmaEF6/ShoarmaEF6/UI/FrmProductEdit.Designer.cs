
namespace ShoarmaEF6.UI
{
    partial class FrmProductEdit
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbProductEdit = new System.Windows.Forms.GroupBox();
            this.nudProductVoorraad = new System.Windows.Forms.NumericUpDown();
            this.nudProductPrijs = new System.Windows.Forms.NumericUpDown();
            this.lblProductnaam = new System.Windows.Forms.Label();
            this.lblProductprijs = new System.Windows.Forms.Label();
            this.lblProductomschrijving = new System.Windows.Forms.Label();
            this.lblProductvoorrraad = new System.Windows.Forms.Label();
            this.txtProductNaam = new System.Windows.Forms.TextBox();
            this.txtProductOmschrijving = new System.Windows.Forms.TextBox();
            this.btnOpslaan = new System.Windows.Forms.Button();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbProductEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductVoorraad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductPrijs)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(36, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(0, 23);
            this.lblTitle.TabIndex = 0;
            // 
            // gbProductEdit
            // 
            this.gbProductEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbProductEdit.Controls.Add(this.nudProductVoorraad);
            this.gbProductEdit.Controls.Add(this.nudProductPrijs);
            this.gbProductEdit.Controls.Add(this.lblProductnaam);
            this.gbProductEdit.Controls.Add(this.lblProductprijs);
            this.gbProductEdit.Controls.Add(this.lblProductomschrijving);
            this.gbProductEdit.Controls.Add(this.lblProductvoorrraad);
            this.gbProductEdit.Controls.Add(this.txtProductNaam);
            this.gbProductEdit.Controls.Add(this.txtProductOmschrijving);
            this.gbProductEdit.Controls.Add(this.btnOpslaan);
            this.gbProductEdit.Location = new System.Drawing.Point(33, 48);
            this.gbProductEdit.Name = "gbProductEdit";
            this.gbProductEdit.Size = new System.Drawing.Size(551, 278);
            this.gbProductEdit.TabIndex = 1;
            this.gbProductEdit.TabStop = false;
            // 
            // nudProductVoorraad
            // 
            this.nudProductVoorraad.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudProductVoorraad.Font = new System.Drawing.Font("Arial", 12F);
            this.nudProductVoorraad.Location = new System.Drawing.Point(260, 183);
            this.nudProductVoorraad.Maximum = new decimal(new int[] {
            32767,
            0,
            0,
            0});
            this.nudProductVoorraad.Name = "nudProductVoorraad";
            this.nudProductVoorraad.Size = new System.Drawing.Size(271, 26);
            this.nudProductVoorraad.TabIndex = 7;
            // 
            // nudProductPrijs
            // 
            this.nudProductPrijs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudProductPrijs.Cursor = System.Windows.Forms.Cursors.Default;
            this.nudProductPrijs.DecimalPlaces = 2;
            this.nudProductPrijs.Font = new System.Drawing.Font("Arial", 12F);
            this.nudProductPrijs.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this.nudProductPrijs.Location = new System.Drawing.Point(260, 78);
            this.nudProductPrijs.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.nudProductPrijs.Name = "nudProductPrijs";
            this.nudProductPrijs.Size = new System.Drawing.Size(271, 26);
            this.nudProductPrijs.TabIndex = 5;
            // 
            // lblProductnaam
            // 
            this.lblProductnaam.AutoSize = true;
            this.lblProductnaam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductnaam.Location = new System.Drawing.Point(6, 32);
            this.lblProductnaam.Name = "lblProductnaam";
            this.lblProductnaam.Size = new System.Drawing.Size(50, 18);
            this.lblProductnaam.TabIndex = 0;
            this.lblProductnaam.Text = "Naam";
            // 
            // lblProductprijs
            // 
            this.lblProductprijs.AutoSize = true;
            this.lblProductprijs.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductprijs.Location = new System.Drawing.Point(6, 84);
            this.lblProductprijs.Name = "lblProductprijs";
            this.lblProductprijs.Size = new System.Drawing.Size(39, 18);
            this.lblProductprijs.TabIndex = 1;
            this.lblProductprijs.Text = "Prijs";
            // 
            // lblProductomschrijving
            // 
            this.lblProductomschrijving.AutoSize = true;
            this.lblProductomschrijving.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductomschrijving.Location = new System.Drawing.Point(6, 133);
            this.lblProductomschrijving.Name = "lblProductomschrijving";
            this.lblProductomschrijving.Size = new System.Drawing.Size(97, 18);
            this.lblProductomschrijving.TabIndex = 2;
            this.lblProductomschrijving.Text = "Omschrijving";
            // 
            // lblProductvoorrraad
            // 
            this.lblProductvoorrraad.AutoSize = true;
            this.lblProductvoorrraad.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductvoorrraad.Location = new System.Drawing.Point(6, 181);
            this.lblProductvoorrraad.Name = "lblProductvoorrraad";
            this.lblProductvoorrraad.Size = new System.Drawing.Size(73, 18);
            this.lblProductvoorrraad.TabIndex = 3;
            this.lblProductvoorrraad.Text = "Voorraad";
            // 
            // txtProductNaam
            // 
            this.txtProductNaam.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductNaam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductNaam.Location = new System.Drawing.Point(260, 29);
            this.txtProductNaam.Name = "txtProductNaam";
            this.txtProductNaam.Size = new System.Drawing.Size(271, 26);
            this.txtProductNaam.TabIndex = 4;
            // 
            // txtProductOmschrijving
            // 
            this.txtProductOmschrijving.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductOmschrijving.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductOmschrijving.Location = new System.Drawing.Point(260, 130);
            this.txtProductOmschrijving.Name = "txtProductOmschrijving";
            this.txtProductOmschrijving.Size = new System.Drawing.Size(271, 26);
            this.txtProductOmschrijving.TabIndex = 6;
            // 
            // btnOpslaan
            // 
            this.btnOpslaan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpslaan.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpslaan.Location = new System.Drawing.Point(406, 222);
            this.btnOpslaan.Name = "btnOpslaan";
            this.btnOpslaan.Size = new System.Drawing.Size(125, 38);
            this.btnOpslaan.TabIndex = 8;
            this.btnOpslaan.Text = "Opslaan";
            this.btnOpslaan.UseVisualStyleBackColor = true;
            this.btnOpslaan.Click += new System.EventHandler(this.btnOpslaan_Click);
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVensterSluiten.Location = new System.Drawing.Point(33, 343);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(125, 38);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // FrmProductEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 412);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbProductEdit);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmProductEdit";
            this.gbProductEdit.ResumeLayout(false);
            this.gbProductEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductVoorraad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductPrijs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbProductEdit;
        private System.Windows.Forms.Label lblProductnaam;
        private System.Windows.Forms.Label lblProductprijs;
        private System.Windows.Forms.Label lblProductomschrijving;
        private System.Windows.Forms.Label lblProductvoorrraad;
        private System.Windows.Forms.TextBox txtProductNaam;
        private System.Windows.Forms.TextBox txtProductOmschrijving;
        private System.Windows.Forms.Button btnOpslaan;
        private System.Windows.Forms.Button btnVensterSluiten;
        private System.Windows.Forms.NumericUpDown nudProductVoorraad;
        private System.Windows.Forms.NumericUpDown nudProductPrijs;
    }
}