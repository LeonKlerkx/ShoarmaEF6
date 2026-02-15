
namespace ShoarmaEF6.UI
{
    partial class FrmAddProductAanRestaurant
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
            this.gbAddProductAanRestaurant = new System.Windows.Forms.GroupBox();
            this.btnOpslaan = new System.Windows.Forms.Button();
            this.cbProducten = new System.Windows.Forms.ComboBox();
            this.lblProductNaamText = new System.Windows.Forms.Label();
            this.lblRestaurantsnaam = new System.Windows.Forms.Label();
            this.lblRestaurantNaamText = new System.Windows.Forms.Label();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbAddProductAanRestaurant.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbAddProductAanRestaurant
            // 
            this.gbAddProductAanRestaurant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbAddProductAanRestaurant.Controls.Add(this.btnOpslaan);
            this.gbAddProductAanRestaurant.Controls.Add(this.cbProducten);
            this.gbAddProductAanRestaurant.Controls.Add(this.lblProductNaamText);
            this.gbAddProductAanRestaurant.Controls.Add(this.lblRestaurantsnaam);
            this.gbAddProductAanRestaurant.Controls.Add(this.lblRestaurantNaamText);
            this.gbAddProductAanRestaurant.Location = new System.Drawing.Point(31, 23);
            this.gbAddProductAanRestaurant.Name = "gbAddProductAanRestaurant";
            this.gbAddProductAanRestaurant.Size = new System.Drawing.Size(555, 247);
            this.gbAddProductAanRestaurant.TabIndex = 0;
            this.gbAddProductAanRestaurant.TabStop = false;
            // 
            // btnOpslaan
            // 
            this.btnOpslaan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpslaan.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpslaan.Location = new System.Drawing.Point(404, 196);
            this.btnOpslaan.Name = "btnOpslaan";
            this.btnOpslaan.Size = new System.Drawing.Size(131, 44);
            this.btnOpslaan.TabIndex = 4;
            this.btnOpslaan.Text = "Opslaan";
            this.btnOpslaan.UseVisualStyleBackColor = true;
            this.btnOpslaan.Click += new System.EventHandler(this.btnOpslaan_Click);
            // 
            // cbProducten
            // 
            this.cbProducten.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbProducten.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbProducten.FormattingEnabled = true;
            this.cbProducten.Location = new System.Drawing.Point(284, 113);
            this.cbProducten.Name = "cbProducten";
            this.cbProducten.Size = new System.Drawing.Size(251, 26);
            this.cbProducten.TabIndex = 3;
            // 
            // lblProductNaamText
            // 
            this.lblProductNaamText.AutoSize = true;
            this.lblProductNaamText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductNaamText.Location = new System.Drawing.Point(21, 112);
            this.lblProductNaamText.Name = "lblProductNaamText";
            this.lblProductNaamText.Size = new System.Drawing.Size(62, 18);
            this.lblProductNaamText.TabIndex = 2;
            this.lblProductNaamText.Text = "Product";
            // 
            // lblRestaurantsnaam
            // 
            this.lblRestaurantsnaam.AutoSize = true;
            this.lblRestaurantsnaam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestaurantsnaam.Location = new System.Drawing.Point(281, 53);
            this.lblRestaurantsnaam.Name = "lblRestaurantsnaam";
            this.lblRestaurantsnaam.Size = new System.Drawing.Size(28, 18);
            this.lblRestaurantsnaam.TabIndex = 1;
            this.lblRestaurantsnaam.Text = ".....";
            // 
            // lblRestaurantNaamText
            // 
            this.lblRestaurantNaamText.AutoSize = true;
            this.lblRestaurantNaamText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestaurantNaamText.Location = new System.Drawing.Point(21, 53);
            this.lblRestaurantNaamText.Name = "lblRestaurantNaamText";
            this.lblRestaurantNaamText.Size = new System.Drawing.Size(130, 18);
            this.lblRestaurantNaamText.TabIndex = 0;
            this.lblRestaurantNaamText.Text = "Restaurantsnaam";
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVensterSluiten.Location = new System.Drawing.Point(31, 292);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(131, 44);
            this.btnVensterSluiten.TabIndex = 1;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // FrmAddProductAanRestaurant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(598, 359);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbAddProductAanRestaurant);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmAddProductAanRestaurant";
            this.Text = "Product aan het restaurant toevoegen";
            this.gbAddProductAanRestaurant.ResumeLayout(false);
            this.gbAddProductAanRestaurant.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAddProductAanRestaurant;
        private System.Windows.Forms.Label lblRestaurantNaamText;
        private System.Windows.Forms.Label lblRestaurantsnaam;
        private System.Windows.Forms.Button btnOpslaan;
        private System.Windows.Forms.ComboBox cbProducten;
        private System.Windows.Forms.Label lblProductNaamText;
        private System.Windows.Forms.Button btnVensterSluiten;
    }
}