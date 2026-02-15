
namespace ShoarmaEF6.UI
{
    partial class FrmOverviewProductPerBestelling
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
            this.gbProductenBestelling = new System.Windows.Forms.GroupBox();
            this.lvRestaurantProducten = new System.Windows.Forms.ListView();
            this.btnBestellingProductToevoegen = new System.Windows.Forms.Button();
            this.btnRestaurantProductVerwijderen = new System.Windows.Forms.Button();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbProductenBestelling.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(34, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(0, 23);
            this.lblTitle.TabIndex = 0;
            // 
            // gbProductenBestelling
            // 
            this.gbProductenBestelling.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbProductenBestelling.Controls.Add(this.btnRestaurantProductVerwijderen);
            this.gbProductenBestelling.Controls.Add(this.btnBestellingProductToevoegen);
            this.gbProductenBestelling.Controls.Add(this.lvRestaurantProducten);
            this.gbProductenBestelling.Location = new System.Drawing.Point(38, 59);
            this.gbProductenBestelling.Name = "gbProductenBestelling";
            this.gbProductenBestelling.Size = new System.Drawing.Size(612, 354);
            this.gbProductenBestelling.TabIndex = 1;
            this.gbProductenBestelling.TabStop = false;
            // 
            // lvRestaurantProducten
            // 
            this.lvRestaurantProducten.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvRestaurantProducten.Font = new System.Drawing.Font("Arial", 10F);
            this.lvRestaurantProducten.HideSelection = false;
            this.lvRestaurantProducten.Location = new System.Drawing.Point(6, 20);
            this.lvRestaurantProducten.Name = "lvRestaurantProducten";
            this.lvRestaurantProducten.Size = new System.Drawing.Size(600, 260);
            this.lvRestaurantProducten.TabIndex = 0;
            this.lvRestaurantProducten.UseCompatibleStateImageBehavior = false;
            // 
            // btnBestellingProductToevoegen
            // 
            this.btnBestellingProductToevoegen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBestellingProductToevoegen.Font = new System.Drawing.Font("Arial", 10F);
            this.btnBestellingProductToevoegen.Location = new System.Drawing.Point(6, 296);
            this.btnBestellingProductToevoegen.Name = "btnBestellingProductToevoegen";
            this.btnBestellingProductToevoegen.Size = new System.Drawing.Size(283, 42);
            this.btnBestellingProductToevoegen.TabIndex = 1;
            this.btnBestellingProductToevoegen.Text = "Product aan de bestelling toevoegen";
            this.btnBestellingProductToevoegen.UseVisualStyleBackColor = true;
            // 
            // btnRestaurantProductVerwijderen
            // 
            this.btnRestaurantProductVerwijderen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRestaurantProductVerwijderen.Font = new System.Drawing.Font("Arial", 10F);
            this.btnRestaurantProductVerwijderen.Location = new System.Drawing.Point(321, 296);
            this.btnRestaurantProductVerwijderen.Name = "btnRestaurantProductVerwijderen";
            this.btnRestaurantProductVerwijderen.Size = new System.Drawing.Size(283, 42);
            this.btnRestaurantProductVerwijderen.TabIndex = 2;
            this.btnRestaurantProductVerwijderen.Text = "Product uit de bestelling verwijderen";
            this.btnRestaurantProductVerwijderen.UseVisualStyleBackColor = true;
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F);
            this.btnVensterSluiten.Location = new System.Drawing.Point(44, 433);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(138, 44);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            // 
            // FrmOverviewProductPerBestelling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(666, 490);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbProductenBestelling);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmOverviewProductPerBestelling";
            this.Text = "Producten van de bestelling";
            this.gbProductenBestelling.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbProductenBestelling;
        private System.Windows.Forms.ListView lvRestaurantProducten;
        private System.Windows.Forms.Button btnBestellingProductToevoegen;
        private System.Windows.Forms.Button btnRestaurantProductVerwijderen;
        private System.Windows.Forms.Button btnVensterSluiten;
    }
}