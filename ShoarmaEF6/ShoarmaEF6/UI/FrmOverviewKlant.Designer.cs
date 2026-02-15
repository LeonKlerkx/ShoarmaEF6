
namespace ShoarmaEF6.UI
{
    partial class FrmOverviewKlant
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
            this.gbOverzichtKlant = new System.Windows.Forms.GroupBox();
            this.lvOverviewKlant = new System.Windows.Forms.ListView();
            this.btnKlantVerwijderen = new System.Windows.Forms.Button();
            this.btnKlantWijzigen = new System.Windows.Forms.Button();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbOverzichtKlant.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 15F);
            this.lblTitle.Location = new System.Drawing.Point(28, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(131, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Klantoverzicht";
            // 
            // gbOverzichtKlant
            // 
            this.gbOverzichtKlant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbOverzichtKlant.Controls.Add(this.btnKlantWijzigen);
            this.gbOverzichtKlant.Controls.Add(this.btnKlantVerwijderen);
            this.gbOverzichtKlant.Controls.Add(this.lvOverviewKlant);
            this.gbOverzichtKlant.Font = new System.Drawing.Font("Arial", 10F);
            this.gbOverzichtKlant.Location = new System.Drawing.Point(32, 60);
            this.gbOverzichtKlant.Name = "gbOverzichtKlant";
            this.gbOverzichtKlant.Size = new System.Drawing.Size(660, 361);
            this.gbOverzichtKlant.TabIndex = 1;
            this.gbOverzichtKlant.TabStop = false;
            // 
            // lvOverviewKlant
            // 
            this.lvOverviewKlant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvOverviewKlant.HideSelection = false;
            this.lvOverviewKlant.Location = new System.Drawing.Point(6, 19);
            this.lvOverviewKlant.Name = "lvOverviewKlant";
            this.lvOverviewKlant.Size = new System.Drawing.Size(648, 271);
            this.lvOverviewKlant.TabIndex = 0;
            this.lvOverviewKlant.UseCompatibleStateImageBehavior = false;
            this.lvOverviewKlant.SelectedIndexChanged += new System.EventHandler(this.lvOverviewKlant_SelectedIndexChanged);
            // 
            // btnKlantVerwijderen
            // 
            this.btnKlantVerwijderen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKlantVerwijderen.Location = new System.Drawing.Point(149, 306);
            this.btnKlantVerwijderen.Name = "btnKlantVerwijderen";
            this.btnKlantVerwijderen.Size = new System.Drawing.Size(122, 34);
            this.btnKlantVerwijderen.TabIndex = 1;
            this.btnKlantVerwijderen.Text = "Item verwijderen";
            this.btnKlantVerwijderen.UseVisualStyleBackColor = true;
            this.btnKlantVerwijderen.Click += new System.EventHandler(this.btnKlantVerwijderen_Click);
            // 
            // btnKlantWijzigen
            // 
            this.btnKlantWijzigen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKlantWijzigen.Location = new System.Drawing.Point(318, 306);
            this.btnKlantWijzigen.Name = "btnKlantWijzigen";
            this.btnKlantWijzigen.Size = new System.Drawing.Size(122, 34);
            this.btnKlantWijzigen.TabIndex = 2;
            this.btnKlantWijzigen.Text = "Item aanpassen";
            this.btnKlantWijzigen.UseVisualStyleBackColor = true;
            this.btnKlantWijzigen.Click += new System.EventHandler(this.btnKlantWijzigen_Click);
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F);
            this.btnVensterSluiten.Location = new System.Drawing.Point(32, 427);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(122, 34);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // FrmOverviewKlant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(726, 473);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbOverzichtKlant);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmOverviewKlant";
            this.Text = "Overzicht van alle klanten";
            this.Load += new System.EventHandler(this.FrmOverviewKlant_Load);
            this.gbOverzichtKlant.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbOverzichtKlant;
        private System.Windows.Forms.ListView lvOverviewKlant;
        private System.Windows.Forms.Button btnKlantVerwijderen;
        private System.Windows.Forms.Button btnKlantWijzigen;
        private System.Windows.Forms.Button btnVensterSluiten;
    }
}