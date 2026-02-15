
namespace ShoarmaEF6.UI
{
    partial class FrmOverviewBestelling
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
            this.gbOverzichtBestelling = new System.Windows.Forms.GroupBox();
            this.btnBestellingProductenBekijken = new System.Windows.Forms.Button();
            this.btnBestellingWijzigen = new System.Windows.Forms.Button();
            this.btnBestellingVerwijderen = new System.Windows.Forms.Button();
            this.lvOverviewBestelling = new System.Windows.Forms.ListView();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbOverzichtBestelling.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(28, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(181, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Bestellingsoverzicht";
            // 
            // gbOverzichtBestelling
            // 
            this.gbOverzichtBestelling.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbOverzichtBestelling.Controls.Add(this.btnBestellingProductenBekijken);
            this.gbOverzichtBestelling.Controls.Add(this.btnBestellingWijzigen);
            this.gbOverzichtBestelling.Controls.Add(this.btnBestellingVerwijderen);
            this.gbOverzichtBestelling.Controls.Add(this.lvOverviewBestelling);
            this.gbOverzichtBestelling.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOverzichtBestelling.Location = new System.Drawing.Point(32, 61);
            this.gbOverzichtBestelling.Name = "gbOverzichtBestelling";
            this.gbOverzichtBestelling.Size = new System.Drawing.Size(980, 361);
            this.gbOverzichtBestelling.TabIndex = 1;
            this.gbOverzichtBestelling.TabStop = false;
            // 
            // btnBestellingProductenBekijken
            // 
            this.btnBestellingProductenBekijken.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBestellingProductenBekijken.Location = new System.Drawing.Point(185, 306);
            this.btnBestellingProductenBekijken.Name = "btnBestellingProductenBekijken";
            this.btnBestellingProductenBekijken.Size = new System.Drawing.Size(143, 38);
            this.btnBestellingProductenBekijken.TabIndex = 1;
            this.btnBestellingProductenBekijken.Text = "Bestelling bekijken";
            this.btnBestellingProductenBekijken.UseVisualStyleBackColor = true;
            this.btnBestellingProductenBekijken.Click += new System.EventHandler(this.btnBestellingProductenBekijken_Click);
            // 
            // btnBestellingWijzigen
            // 
            this.btnBestellingWijzigen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBestellingWijzigen.Location = new System.Drawing.Point(528, 306);
            this.btnBestellingWijzigen.Name = "btnBestellingWijzigen";
            this.btnBestellingWijzigen.Size = new System.Drawing.Size(143, 38);
            this.btnBestellingWijzigen.TabIndex = 3;
            this.btnBestellingWijzigen.Text = "Item aanpassen";
            this.btnBestellingWijzigen.UseVisualStyleBackColor = true;
            this.btnBestellingWijzigen.Click += new System.EventHandler(this.btnBestellingWijzigen_Click);
            // 
            // btnBestellingVerwijderen
            // 
            this.btnBestellingVerwijderen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBestellingVerwijderen.Location = new System.Drawing.Point(359, 306);
            this.btnBestellingVerwijderen.Name = "btnBestellingVerwijderen";
            this.btnBestellingVerwijderen.Size = new System.Drawing.Size(143, 38);
            this.btnBestellingVerwijderen.TabIndex = 2;
            this.btnBestellingVerwijderen.Text = "Item verwijderen";
            this.btnBestellingVerwijderen.UseVisualStyleBackColor = true;
            this.btnBestellingVerwijderen.Click += new System.EventHandler(this.btnBestellingVerwijderen_Click);
            // 
            // lvOverviewBestelling
            // 
            this.lvOverviewBestelling.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvOverviewBestelling.HideSelection = false;
            this.lvOverviewBestelling.Location = new System.Drawing.Point(6, 19);
            this.lvOverviewBestelling.Name = "lvOverviewBestelling";
            this.lvOverviewBestelling.Size = new System.Drawing.Size(968, 271);
            this.lvOverviewBestelling.TabIndex = 0;
            this.lvOverviewBestelling.UseCompatibleStateImageBehavior = false;
            this.lvOverviewBestelling.SelectedIndexChanged += new System.EventHandler(this.lvOverviewBestelling_SelectedIndexChanged);
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVensterSluiten.Location = new System.Drawing.Point(32, 427);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(143, 38);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // FrmOverviewBestelling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1046, 473);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbOverzichtBestelling);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmOverviewBestelling";
            this.Text = "Overzicht van alle bestellingen";
            this.Load += new System.EventHandler(this.FrmOverviewBestelling_Load);
            this.gbOverzichtBestelling.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbOverzichtBestelling;
        private System.Windows.Forms.ListView lvOverviewBestelling;
        private System.Windows.Forms.Button btnBestellingVerwijderen;
        private System.Windows.Forms.Button btnBestellingWijzigen;
        private System.Windows.Forms.Button btnVensterSluiten;
        private System.Windows.Forms.Button btnBestellingProductenBekijken;
    }
}