
namespace ShoarmaEF6.UI
{
    partial class FrmAddProductAanBestelling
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
            this.gbAddProductAanBestelling = new System.Windows.Forms.GroupBox();
            this.lblBestellingsNummerText = new System.Windows.Forms.Label();
            this.lblProductNaamText = new System.Windows.Forms.Label();
            this.cbProducten = new System.Windows.Forms.ComboBox();
            this.lblBestellingsnummer = new System.Windows.Forms.Label();
            this.btnOpslaan = new System.Windows.Forms.Button();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbAddProductAanBestelling.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbAddProductAanBestelling
            // 
            this.gbAddProductAanBestelling.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbAddProductAanBestelling.Controls.Add(this.btnOpslaan);
            this.gbAddProductAanBestelling.Controls.Add(this.cbProducten);
            this.gbAddProductAanBestelling.Controls.Add(this.lblProductNaamText);
            this.gbAddProductAanBestelling.Controls.Add(this.lblBestellingsnummer);
            this.gbAddProductAanBestelling.Controls.Add(this.lblBestellingsNummerText);
            this.gbAddProductAanBestelling.Location = new System.Drawing.Point(31, 23);
            this.gbAddProductAanBestelling.Name = "gbAddProductAanBestelling";
            this.gbAddProductAanBestelling.Size = new System.Drawing.Size(555, 247);
            this.gbAddProductAanBestelling.TabIndex = 0;
            this.gbAddProductAanBestelling.TabStop = false;
            // 
            // lblBestellingsNummerText
            // 
            this.lblBestellingsNummerText.AutoSize = true;
            this.lblBestellingsNummerText.Font = new System.Drawing.Font("Arial", 12F);
            this.lblBestellingsNummerText.Location = new System.Drawing.Point(21, 53);
            this.lblBestellingsNummerText.Name = "lblBestellingsNummerText";
            this.lblBestellingsNummerText.Size = new System.Drawing.Size(140, 18);
            this.lblBestellingsNummerText.TabIndex = 0;
            this.lblBestellingsNummerText.Text = "Bestellingsnummer";
            // 
            // lblProductNaamText
            // 
            this.lblProductNaamText.AutoSize = true;
            this.lblProductNaamText.Font = new System.Drawing.Font("Arial", 12F);
            this.lblProductNaamText.Location = new System.Drawing.Point(21, 112);
            this.lblProductNaamText.Name = "lblProductNaamText";
            this.lblProductNaamText.Size = new System.Drawing.Size(62, 18);
            this.lblProductNaamText.TabIndex = 2;
            this.lblProductNaamText.Text = "Product";
            // 
            // cbProducten
            // 
            this.cbProducten.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbProducten.Font = new System.Drawing.Font("Arial", 12F);
            this.cbProducten.FormattingEnabled = true;
            this.cbProducten.Location = new System.Drawing.Point(284, 113);
            this.cbProducten.Name = "cbProducten";
            this.cbProducten.Size = new System.Drawing.Size(251, 26);
            this.cbProducten.TabIndex = 3;
            // 
            // lblBestellingsnummer
            // 
            this.lblBestellingsnummer.AutoSize = true;
            this.lblBestellingsnummer.Font = new System.Drawing.Font("Arial", 12F);
            this.lblBestellingsnummer.Location = new System.Drawing.Point(281, 53);
            this.lblBestellingsnummer.Name = "lblBestellingsnummer";
            this.lblBestellingsnummer.Size = new System.Drawing.Size(28, 18);
            this.lblBestellingsnummer.TabIndex = 1;
            this.lblBestellingsnummer.Text = ".....";
            // 
            // btnOpslaan
            // 
            this.btnOpslaan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpslaan.Font = new System.Drawing.Font("Arial", 10F);
            this.btnOpslaan.Location = new System.Drawing.Point(404, 196);
            this.btnOpslaan.Name = "btnOpslaan";
            this.btnOpslaan.Size = new System.Drawing.Size(131, 44);
            this.btnOpslaan.TabIndex = 4;
            this.btnOpslaan.Text = "Opslaan";
            this.btnOpslaan.UseVisualStyleBackColor = true;
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F);
            this.btnVensterSluiten.Location = new System.Drawing.Point(31, 292);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(131, 44);
            this.btnVensterSluiten.TabIndex = 1;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            // 
            // FrmAddProductAanBestelling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(598, 359);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbAddProductAanBestelling);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmAddProductAanBestelling";
            this.Text = "Product aan de bestelling toevoegen";
            this.gbAddProductAanBestelling.ResumeLayout(false);
            this.gbAddProductAanBestelling.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAddProductAanBestelling;
        private System.Windows.Forms.Label lblBestellingsNummerText;
        private System.Windows.Forms.Label lblProductNaamText;
        private System.Windows.Forms.ComboBox cbProducten;
        private System.Windows.Forms.Label lblBestellingsnummer;
        private System.Windows.Forms.Button btnOpslaan;
        private System.Windows.Forms.Button btnVensterSluiten;
    }
}