
namespace ShoarmaEF6.UI
{
    partial class FrmOverviewProduct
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
            this.gbOverzichtProduct = new System.Windows.Forms.GroupBox();
            this.btnProductWijzigen = new System.Windows.Forms.Button();
            this.btnProductVerwijderen = new System.Windows.Forms.Button();
            this.lvOverviewProduct = new System.Windows.Forms.ListView();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbOverzichtProduct.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(28, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(155, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Productoverzicht";
            // 
            // gbOverzichtProduct
            // 
            this.gbOverzichtProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbOverzichtProduct.Controls.Add(this.btnProductWijzigen);
            this.gbOverzichtProduct.Controls.Add(this.btnProductVerwijderen);
            this.gbOverzichtProduct.Controls.Add(this.lvOverviewProduct);
            this.gbOverzichtProduct.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOverzichtProduct.Location = new System.Drawing.Point(32, 60);
            this.gbOverzichtProduct.Name = "gbOverzichtProduct";
            this.gbOverzichtProduct.Size = new System.Drawing.Size(630, 361);
            this.gbOverzichtProduct.TabIndex = 1;
            this.gbOverzichtProduct.TabStop = false;
            // 
            // btnProductWijzigen
            // 
            this.btnProductWijzigen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnProductWijzigen.Location = new System.Drawing.Point(318, 306);
            this.btnProductWijzigen.Name = "btnProductWijzigen";
            this.btnProductWijzigen.Size = new System.Drawing.Size(122, 34);
            this.btnProductWijzigen.TabIndex = 2;
            this.btnProductWijzigen.Text = "Item aanpassen";
            this.btnProductWijzigen.UseVisualStyleBackColor = true;
            this.btnProductWijzigen.Click += new System.EventHandler(this.btnProductWijzigen_Click);
            // 
            // btnProductVerwijderen
            // 
            this.btnProductVerwijderen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnProductVerwijderen.Location = new System.Drawing.Point(149, 306);
            this.btnProductVerwijderen.Name = "btnProductVerwijderen";
            this.btnProductVerwijderen.Size = new System.Drawing.Size(122, 34);
            this.btnProductVerwijderen.TabIndex = 1;
            this.btnProductVerwijderen.Text = "Item verwijderen";
            this.btnProductVerwijderen.UseVisualStyleBackColor = true;
            this.btnProductVerwijderen.Click += new System.EventHandler(this.btnProductVerwijderen_Click);
            // 
            // lvOverviewProduct
            // 
            this.lvOverviewProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvOverviewProduct.HideSelection = false;
            this.lvOverviewProduct.Location = new System.Drawing.Point(6, 19);
            this.lvOverviewProduct.Name = "lvOverviewProduct";
            this.lvOverviewProduct.Size = new System.Drawing.Size(618, 271);
            this.lvOverviewProduct.TabIndex = 0;
            this.lvOverviewProduct.UseCompatibleStateImageBehavior = false;
            this.lvOverviewProduct.SelectedIndexChanged += new System.EventHandler(this.lvOverviewProduct_SelectedIndexChanged);
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVensterSluiten.Location = new System.Drawing.Point(32, 427);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(122, 34);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // FrmOverviewProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(696, 473);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbOverzichtProduct);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmOverviewProduct";
            this.Text = "Overzicht van alle producten";
            this.Load += new System.EventHandler(this.FrmOverviewProduct_Load);
            this.gbOverzichtProduct.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbOverzichtProduct;
        private System.Windows.Forms.ListView lvOverviewProduct;
        private System.Windows.Forms.Button btnProductVerwijderen;
        private System.Windows.Forms.Button btnProductWijzigen;
        private System.Windows.Forms.Button btnVensterSluiten;
    }
}