
namespace ShoarmaEF6.UI
{
    partial class FrmKlantEdit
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
            this.gbKlantEdit = new System.Windows.Forms.GroupBox();
            this.lblKlantnaam = new System.Windows.Forms.Label();
            this.lblKlantpostcode = new System.Windows.Forms.Label();
            this.lblKlantwoonplaats = new System.Windows.Forms.Label();
            this.lblKlantemailadres = new System.Windows.Forms.Label();
            this.txtKlantNaam = new System.Windows.Forms.TextBox();
            this.txtKlantPostcode = new System.Windows.Forms.TextBox();
            this.txtKlantWoonplaats = new System.Windows.Forms.TextBox();
            this.txtKlantEmailadres = new System.Windows.Forms.TextBox();
            this.btnOpslaan = new System.Windows.Forms.Button();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbKlantEdit.SuspendLayout();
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
            // gbKlantEdit
            // 
            this.gbKlantEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbKlantEdit.Controls.Add(this.btnOpslaan);
            this.gbKlantEdit.Controls.Add(this.txtKlantEmailadres);
            this.gbKlantEdit.Controls.Add(this.txtKlantWoonplaats);
            this.gbKlantEdit.Controls.Add(this.txtKlantPostcode);
            this.gbKlantEdit.Controls.Add(this.txtKlantNaam);
            this.gbKlantEdit.Controls.Add(this.lblKlantemailadres);
            this.gbKlantEdit.Controls.Add(this.lblKlantwoonplaats);
            this.gbKlantEdit.Controls.Add(this.lblKlantpostcode);
            this.gbKlantEdit.Controls.Add(this.lblKlantnaam);
            this.gbKlantEdit.Location = new System.Drawing.Point(33, 48);
            this.gbKlantEdit.Name = "gbKlantEdit";
            this.gbKlantEdit.Size = new System.Drawing.Size(551, 278);
            this.gbKlantEdit.TabIndex = 1;
            this.gbKlantEdit.TabStop = false;
            // 
            // lblKlantnaam
            // 
            this.lblKlantnaam.AutoSize = true;
            this.lblKlantnaam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKlantnaam.Location = new System.Drawing.Point(6, 32);
            this.lblKlantnaam.Name = "lblKlantnaam";
            this.lblKlantnaam.Size = new System.Drawing.Size(50, 18);
            this.lblKlantnaam.TabIndex = 0;
            this.lblKlantnaam.Text = "Naam";
            // 
            // lblKlantpostcode
            // 
            this.lblKlantpostcode.AutoSize = true;
            this.lblKlantpostcode.Font = new System.Drawing.Font("Arial", 12F);
            this.lblKlantpostcode.Location = new System.Drawing.Point(6, 84);
            this.lblKlantpostcode.Name = "lblKlantpostcode";
            this.lblKlantpostcode.Size = new System.Drawing.Size(75, 18);
            this.lblKlantpostcode.TabIndex = 1;
            this.lblKlantpostcode.Text = "Postcode";
            // 
            // lblKlantwoonplaats
            // 
            this.lblKlantwoonplaats.AutoSize = true;
            this.lblKlantwoonplaats.Font = new System.Drawing.Font("Arial", 12F);
            this.lblKlantwoonplaats.Location = new System.Drawing.Point(6, 133);
            this.lblKlantwoonplaats.Name = "lblKlantwoonplaats";
            this.lblKlantwoonplaats.Size = new System.Drawing.Size(91, 18);
            this.lblKlantwoonplaats.TabIndex = 2;
            this.lblKlantwoonplaats.Text = "Woonplaats";
            // 
            // lblKlantemailadres
            // 
            this.lblKlantemailadres.AutoSize = true;
            this.lblKlantemailadres.Font = new System.Drawing.Font("Arial", 12F);
            this.lblKlantemailadres.Location = new System.Drawing.Point(6, 181);
            this.lblKlantemailadres.Name = "lblKlantemailadres";
            this.lblKlantemailadres.Size = new System.Drawing.Size(93, 18);
            this.lblKlantemailadres.TabIndex = 3;
            this.lblKlantemailadres.Text = "E-mailadres";
            // 
            // txtKlantNaam
            // 
            this.txtKlantNaam.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKlantNaam.Font = new System.Drawing.Font("Arial", 12F);
            this.txtKlantNaam.Location = new System.Drawing.Point(260, 29);
            this.txtKlantNaam.MaxLength = 50;
            this.txtKlantNaam.Name = "txtKlantNaam";
            this.txtKlantNaam.Size = new System.Drawing.Size(271, 26);
            this.txtKlantNaam.TabIndex = 4;
            // 
            // txtKlantPostcode
            // 
            this.txtKlantPostcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKlantPostcode.Font = new System.Drawing.Font("Arial", 12F);
            this.txtKlantPostcode.Location = new System.Drawing.Point(260, 78);
            this.txtKlantPostcode.MaxLength = 7;
            this.txtKlantPostcode.Name = "txtKlantPostcode";
            this.txtKlantPostcode.Size = new System.Drawing.Size(271, 26);
            this.txtKlantPostcode.TabIndex = 5;
            // 
            // txtKlantWoonplaats
            // 
            this.txtKlantWoonplaats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKlantWoonplaats.Font = new System.Drawing.Font("Arial", 12F);
            this.txtKlantWoonplaats.Location = new System.Drawing.Point(260, 130);
            this.txtKlantWoonplaats.MaxLength = 50;
            this.txtKlantWoonplaats.Name = "txtKlantWoonplaats";
            this.txtKlantWoonplaats.Size = new System.Drawing.Size(271, 26);
            this.txtKlantWoonplaats.TabIndex = 6;
            // 
            // txtKlantEmailadres
            // 
            this.txtKlantEmailadres.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKlantEmailadres.Font = new System.Drawing.Font("Arial", 12F);
            this.txtKlantEmailadres.Location = new System.Drawing.Point(260, 183);
            this.txtKlantEmailadres.MaxLength = 100;
            this.txtKlantEmailadres.Name = "txtKlantEmailadres";
            this.txtKlantEmailadres.Size = new System.Drawing.Size(271, 26);
            this.txtKlantEmailadres.TabIndex = 7;
            // 
            // btnOpslaan
            // 
            this.btnOpslaan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpslaan.Font = new System.Drawing.Font("Arial", 10F);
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
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F);
            this.btnVensterSluiten.Location = new System.Drawing.Point(33, 343);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(125, 38);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // FrmKlantEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 412);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbKlantEdit);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmKlantEdit";
            this.gbKlantEdit.ResumeLayout(false);
            this.gbKlantEdit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbKlantEdit;
        private System.Windows.Forms.Label lblKlantnaam;
        private System.Windows.Forms.Label lblKlantpostcode;
        private System.Windows.Forms.Label lblKlantwoonplaats;
        private System.Windows.Forms.Label lblKlantemailadres;
        private System.Windows.Forms.TextBox txtKlantNaam;
        private System.Windows.Forms.TextBox txtKlantPostcode;
        private System.Windows.Forms.TextBox txtKlantWoonplaats;
        private System.Windows.Forms.TextBox txtKlantEmailadres;
        private System.Windows.Forms.Button btnOpslaan;
        private System.Windows.Forms.Button btnVensterSluiten;
    }
}