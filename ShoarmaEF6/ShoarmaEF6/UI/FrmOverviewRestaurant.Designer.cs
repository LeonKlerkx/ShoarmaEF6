
namespace ShoarmaEF6.UI
{
    partial class FrmOverviewRestaurant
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
            this.lvOverviewRestaurant = new System.Windows.Forms.ListView();
            this.btnRestaurantVerwijderen = new System.Windows.Forms.Button();
            this.btnRestaurantWijzigen = new System.Windows.Forms.Button();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbOverzichtRestaurant = new System.Windows.Forms.GroupBox();
            this.btnRestaurantProductenBekijken = new System.Windows.Forms.Button();
            this.gbOverzichtRestaurant.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(29, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(199, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Restaurants overzicht";
            // 
            // lvOverviewRestaurant
            // 
            this.lvOverviewRestaurant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvOverviewRestaurant.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvOverviewRestaurant.HideSelection = false;
            this.lvOverviewRestaurant.Location = new System.Drawing.Point(7, 20);
            this.lvOverviewRestaurant.Name = "lvOverviewRestaurant";
            this.lvOverviewRestaurant.Size = new System.Drawing.Size(596, 271);
            this.lvOverviewRestaurant.TabIndex = 0;
            this.lvOverviewRestaurant.UseCompatibleStateImageBehavior = false;
            this.lvOverviewRestaurant.SelectedIndexChanged += new System.EventHandler(this.lvOverviewRestaurant_SelectedIndexChanged);
            // 
            // btnRestaurantVerwijderen
            // 
            this.btnRestaurantVerwijderen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRestaurantVerwijderen.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestaurantVerwijderen.Location = new System.Drawing.Point(253, 313);
            this.btnRestaurantVerwijderen.Name = "btnRestaurantVerwijderen";
            this.btnRestaurantVerwijderen.Size = new System.Drawing.Size(139, 38);
            this.btnRestaurantVerwijderen.TabIndex = 2;
            this.btnRestaurantVerwijderen.Text = "Item verwijderen";
            this.btnRestaurantVerwijderen.UseVisualStyleBackColor = true;
            this.btnRestaurantVerwijderen.Click += new System.EventHandler(this.btnRestaurantVerwijderen_Click);
            // 
            // btnRestaurantWijzigen
            // 
            this.btnRestaurantWijzigen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRestaurantWijzigen.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestaurantWijzigen.Location = new System.Drawing.Point(426, 313);
            this.btnRestaurantWijzigen.Name = "btnRestaurantWijzigen";
            this.btnRestaurantWijzigen.Size = new System.Drawing.Size(126, 38);
            this.btnRestaurantWijzigen.TabIndex = 3;
            this.btnRestaurantWijzigen.Text = "Item aanpassen";
            this.btnRestaurantWijzigen.UseVisualStyleBackColor = true;
            this.btnRestaurantWijzigen.Click += new System.EventHandler(this.btnRestaurantWijzigen_Click);
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVensterSluiten.Location = new System.Drawing.Point(33, 437);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(125, 38);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // gbOverzichtRestaurant
            // 
            this.gbOverzichtRestaurant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbOverzichtRestaurant.Controls.Add(this.btnRestaurantProductenBekijken);
            this.gbOverzichtRestaurant.Controls.Add(this.btnRestaurantWijzigen);
            this.gbOverzichtRestaurant.Controls.Add(this.lvOverviewRestaurant);
            this.gbOverzichtRestaurant.Controls.Add(this.btnRestaurantVerwijderen);
            this.gbOverzichtRestaurant.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOverzichtRestaurant.Location = new System.Drawing.Point(33, 50);
            this.gbOverzichtRestaurant.Name = "gbOverzichtRestaurant";
            this.gbOverzichtRestaurant.Size = new System.Drawing.Size(609, 369);
            this.gbOverzichtRestaurant.TabIndex = 1;
            this.gbOverzichtRestaurant.TabStop = false;
            // 
            // btnRestaurantProductenBekijken
            // 
            this.btnRestaurantProductenBekijken.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRestaurantProductenBekijken.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestaurantProductenBekijken.Location = new System.Drawing.Point(76, 313);
            this.btnRestaurantProductenBekijken.Name = "btnRestaurantProductenBekijken";
            this.btnRestaurantProductenBekijken.Size = new System.Drawing.Size(139, 38);
            this.btnRestaurantProductenBekijken.TabIndex = 1;
            this.btnRestaurantProductenBekijken.Text = "Producten bekijken";
            this.btnRestaurantProductenBekijken.UseVisualStyleBackColor = true;
            this.btnRestaurantProductenBekijken.Click += new System.EventHandler(this.btnRestaurantProductenBekijken_Click);
            // 
            // FrmOverviewRestaurant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(663, 488);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbOverzichtRestaurant);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmOverviewRestaurant";
            this.Text = "Overzicht van alle restaurants";
            this.Load += new System.EventHandler(this.FrmOverviewRestaurant_Load);
            this.gbOverzichtRestaurant.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ListView lvOverviewRestaurant;
        private System.Windows.Forms.Button btnRestaurantVerwijderen;
        private System.Windows.Forms.Button btnRestaurantWijzigen;
        private System.Windows.Forms.Button btnVensterSluiten;
        private System.Windows.Forms.GroupBox gbOverzichtRestaurant;
        private System.Windows.Forms.Button btnRestaurantProductenBekijken;
    }
}