
namespace ShoarmaEF6.UI
{
    partial class FrmOverviewProductPerRestaurant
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
            this.gbProductenRestaurant = new System.Windows.Forms.GroupBox();
            this.btnRestaurantProductToevoegen = new System.Windows.Forms.Button();
            this.btnRestaurantProductVerwijderen = new System.Windows.Forms.Button();
            this.lvRestaurantProducten = new System.Windows.Forms.ListView();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbProductenRestaurant.SuspendLayout();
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
            // gbProductenRestaurant
            // 
            this.gbProductenRestaurant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbProductenRestaurant.Controls.Add(this.btnRestaurantProductToevoegen);
            this.gbProductenRestaurant.Controls.Add(this.btnRestaurantProductVerwijderen);
            this.gbProductenRestaurant.Controls.Add(this.lvRestaurantProducten);
            this.gbProductenRestaurant.Location = new System.Drawing.Point(38, 59);
            this.gbProductenRestaurant.Name = "gbProductenRestaurant";
            this.gbProductenRestaurant.Size = new System.Drawing.Size(612, 354);
            this.gbProductenRestaurant.TabIndex = 1;
            this.gbProductenRestaurant.TabStop = false;
            // 
            // btnRestaurantProductToevoegen
            // 
            this.btnRestaurantProductToevoegen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRestaurantProductToevoegen.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestaurantProductToevoegen.Location = new System.Drawing.Point(6, 296);
            this.btnRestaurantProductToevoegen.Name = "btnRestaurantProductToevoegen";
            this.btnRestaurantProductToevoegen.Size = new System.Drawing.Size(283, 42);
            this.btnRestaurantProductToevoegen.TabIndex = 1;
            this.btnRestaurantProductToevoegen.Text = "Product aan het restaurant toevoegen";
            this.btnRestaurantProductToevoegen.UseVisualStyleBackColor = true;
            this.btnRestaurantProductToevoegen.Click += new System.EventHandler(this.btnRestaurantProductToevoegen_Click);
            // 
            // btnRestaurantProductVerwijderen
            // 
            this.btnRestaurantProductVerwijderen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRestaurantProductVerwijderen.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestaurantProductVerwijderen.Location = new System.Drawing.Point(321, 296);
            this.btnRestaurantProductVerwijderen.Name = "btnRestaurantProductVerwijderen";
            this.btnRestaurantProductVerwijderen.Size = new System.Drawing.Size(283, 42);
            this.btnRestaurantProductVerwijderen.TabIndex = 2;
            this.btnRestaurantProductVerwijderen.Text = "Product uit het restaurant verwijderen";
            this.btnRestaurantProductVerwijderen.UseVisualStyleBackColor = true;
            this.btnRestaurantProductVerwijderen.Click += new System.EventHandler(this.btnRestaurantProductVerwijderen_Click);
            // 
            // lvRestaurantProducten
            // 
            this.lvRestaurantProducten.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvRestaurantProducten.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvRestaurantProducten.HideSelection = false;
            this.lvRestaurantProducten.Location = new System.Drawing.Point(6, 20);
            this.lvRestaurantProducten.Name = "lvRestaurantProducten";
            this.lvRestaurantProducten.Size = new System.Drawing.Size(600, 260);
            this.lvRestaurantProducten.TabIndex = 0;
            this.lvRestaurantProducten.UseCompatibleStateImageBehavior = false;
            this.lvRestaurantProducten.SelectedIndexChanged += new System.EventHandler(this.lvRestaurantProducten_SelectedIndexChanged);
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVensterSluiten.Location = new System.Drawing.Point(44, 433);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(138, 44);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // FrmOverviewProductPerRestaurant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(666, 490);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbProductenRestaurant);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmOverviewProductPerRestaurant";
            this.Text = "Producten van het restaurant";
            this.gbProductenRestaurant.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbProductenRestaurant;
        private System.Windows.Forms.ListView lvRestaurantProducten;
        private System.Windows.Forms.Button btnVensterSluiten;
        private System.Windows.Forms.Button btnRestaurantProductVerwijderen;
        private System.Windows.Forms.Button btnRestaurantProductToevoegen;
    }
}