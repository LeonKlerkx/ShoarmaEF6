
namespace ShoarmaEF6.UI
{
    partial class FrmBestellingEdit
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
            this.gbBestellingEdit = new System.Windows.Forms.GroupBox();
            this.lblKlantnaam = new System.Windows.Forms.Label();
            this.lblBetaalStatus = new System.Windows.Forms.Label();
            this.lblBezorgd = new System.Windows.Forms.Label();
            this.pnlBestellingBezorgen = new System.Windows.Forms.Panel();
            this.lblBezorgPostcode = new System.Windows.Forms.Label();
            this.lblBezorgHuisnummer = new System.Windows.Forms.Label();
            this.lblBezorgWoonplaats = new System.Windows.Forms.Label();
            this.cbKlant = new System.Windows.Forms.ComboBox();
            this.cbBetaling = new System.Windows.Forms.ComboBox();
            this.chBezorgen = new System.Windows.Forms.CheckBox();
            this.txtBezorgPostcode = new System.Windows.Forms.TextBox();
            this.txtBezorgHuisnummer = new System.Windows.Forms.TextBox();
            this.txtBezorgWoonplaats = new System.Windows.Forms.TextBox();
            this.btnOpslaan = new System.Windows.Forms.Button();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.gbBestellingEdit.SuspendLayout();
            this.pnlBestellingBezorgen.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 15F);
            this.lblTitle.Location = new System.Drawing.Point(36, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(0, 23);
            this.lblTitle.TabIndex = 0;
            // 
            // gbBestellingEdit
            // 
            this.gbBestellingEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbBestellingEdit.Controls.Add(this.btnOpslaan);
            this.gbBestellingEdit.Controls.Add(this.chBezorgen);
            this.gbBestellingEdit.Controls.Add(this.cbBetaling);
            this.gbBestellingEdit.Controls.Add(this.cbKlant);
            this.gbBestellingEdit.Controls.Add(this.pnlBestellingBezorgen);
            this.gbBestellingEdit.Controls.Add(this.lblBezorgd);
            this.gbBestellingEdit.Controls.Add(this.lblBetaalStatus);
            this.gbBestellingEdit.Controls.Add(this.lblKlantnaam);
            this.gbBestellingEdit.Location = new System.Drawing.Point(33, 48);
            this.gbBestellingEdit.Name = "gbBestellingEdit";
            this.gbBestellingEdit.Size = new System.Drawing.Size(551, 369);
            this.gbBestellingEdit.TabIndex = 1;
            this.gbBestellingEdit.TabStop = false;
            // 
            // lblKlantnaam
            // 
            this.lblKlantnaam.AutoSize = true;
            this.lblKlantnaam.Font = new System.Drawing.Font("Arial", 12F);
            this.lblKlantnaam.Location = new System.Drawing.Point(18, 32);
            this.lblKlantnaam.Name = "lblKlantnaam";
            this.lblKlantnaam.Size = new System.Drawing.Size(82, 18);
            this.lblKlantnaam.TabIndex = 0;
            this.lblKlantnaam.Text = "Klantnaam";
            // 
            // lblBetaalStatus
            // 
            this.lblBetaalStatus.AutoSize = true;
            this.lblBetaalStatus.Font = new System.Drawing.Font("Arial", 12F);
            this.lblBetaalStatus.Location = new System.Drawing.Point(18, 84);
            this.lblBetaalStatus.Name = "lblBetaalStatus";
            this.lblBetaalStatus.Size = new System.Drawing.Size(65, 18);
            this.lblBetaalStatus.TabIndex = 0;
            this.lblBetaalStatus.Text = "Betaling";
            // 
            // lblBezorgd
            // 
            this.lblBezorgd.AutoSize = true;
            this.lblBezorgd.Font = new System.Drawing.Font("Arial", 12F);
            this.lblBezorgd.Location = new System.Drawing.Point(18, 126);
            this.lblBezorgd.Name = "lblBezorgd";
            this.lblBezorgd.Size = new System.Drawing.Size(75, 18);
            this.lblBezorgd.TabIndex = 0;
            this.lblBezorgd.Text = "Bezorgen";
            // 
            // pnlBestellingBezorgen
            // 
            this.pnlBestellingBezorgen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBestellingBezorgen.Controls.Add(this.txtBezorgWoonplaats);
            this.pnlBestellingBezorgen.Controls.Add(this.txtBezorgHuisnummer);
            this.pnlBestellingBezorgen.Controls.Add(this.txtBezorgPostcode);
            this.pnlBestellingBezorgen.Controls.Add(this.lblBezorgWoonplaats);
            this.pnlBestellingBezorgen.Controls.Add(this.lblBezorgHuisnummer);
            this.pnlBestellingBezorgen.Controls.Add(this.lblBezorgPostcode);
            this.pnlBestellingBezorgen.Location = new System.Drawing.Point(16, 162);
            this.pnlBestellingBezorgen.Name = "pnlBestellingBezorgen";
            this.pnlBestellingBezorgen.Size = new System.Drawing.Size(529, 147);
            this.pnlBestellingBezorgen.TabIndex = 4;
            // 
            // lblBezorgPostcode
            // 
            this.lblBezorgPostcode.AutoSize = true;
            this.lblBezorgPostcode.Font = new System.Drawing.Font("Arial", 12F);
            this.lblBezorgPostcode.Location = new System.Drawing.Point(6, 26);
            this.lblBezorgPostcode.Name = "lblBezorgPostcode";
            this.lblBezorgPostcode.Size = new System.Drawing.Size(123, 18);
            this.lblBezorgPostcode.TabIndex = 0;
            this.lblBezorgPostcode.Text = "Bezorgpostcode";
            // 
            // lblBezorgHuisnummer
            // 
            this.lblBezorgHuisnummer.AutoSize = true;
            this.lblBezorgHuisnummer.Font = new System.Drawing.Font("Arial", 12F);
            this.lblBezorgHuisnummer.Location = new System.Drawing.Point(6, 66);
            this.lblBezorgHuisnummer.Name = "lblBezorgHuisnummer";
            this.lblBezorgHuisnummer.Size = new System.Drawing.Size(142, 18);
            this.lblBezorgHuisnummer.TabIndex = 0;
            this.lblBezorgHuisnummer.Text = "Bezorghuisnummer";
            // 
            // lblBezorgWoonplaats
            // 
            this.lblBezorgWoonplaats.AutoSize = true;
            this.lblBezorgWoonplaats.Font = new System.Drawing.Font("Arial", 12F);
            this.lblBezorgWoonplaats.Location = new System.Drawing.Point(6, 106);
            this.lblBezorgWoonplaats.Name = "lblBezorgWoonplaats";
            this.lblBezorgWoonplaats.Size = new System.Drawing.Size(137, 18);
            this.lblBezorgWoonplaats.TabIndex = 0;
            this.lblBezorgWoonplaats.Text = "Bezorgwoonplaats";
            // 
            // cbKlant
            // 
            this.cbKlant.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbKlant.Font = new System.Drawing.Font("Arial", 12F);
            this.cbKlant.FormattingEnabled = true;
            this.cbKlant.Location = new System.Drawing.Point(276, 29);
            this.cbKlant.Name = "cbKlant";
            this.cbKlant.Size = new System.Drawing.Size(259, 26);
            this.cbKlant.TabIndex = 1;
            // 
            // cbBetaling
            // 
            this.cbBetaling.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbBetaling.Font = new System.Drawing.Font("Arial", 12F);
            this.cbBetaling.FormattingEnabled = true;
            this.cbBetaling.Location = new System.Drawing.Point(276, 81);
            this.cbBetaling.Name = "cbBetaling";
            this.cbBetaling.Size = new System.Drawing.Size(259, 26);
            this.cbBetaling.TabIndex = 2;
            // 
            // chBezorgen
            // 
            this.chBezorgen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chBezorgen.AutoSize = true;
            this.chBezorgen.Font = new System.Drawing.Font("Arial", 12F);
            this.chBezorgen.Location = new System.Drawing.Point(276, 129);
            this.chBezorgen.Name = "chBezorgen";
            this.chBezorgen.Size = new System.Drawing.Size(15, 14);
            this.chBezorgen.TabIndex = 3;
            this.chBezorgen.UseVisualStyleBackColor = true;
            this.chBezorgen.CheckedChanged += new System.EventHandler(this.chBezorgen_CheckedChanged);
            // 
            // txtBezorgPostcode
            // 
            this.txtBezorgPostcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBezorgPostcode.Font = new System.Drawing.Font("Arial", 12F);
            this.txtBezorgPostcode.Location = new System.Drawing.Point(260, 26);
            this.txtBezorgPostcode.MaxLength = 7;
            this.txtBezorgPostcode.Name = "txtBezorgPostcode";
            this.txtBezorgPostcode.Size = new System.Drawing.Size(259, 26);
            this.txtBezorgPostcode.TabIndex = 1;
            // 
            // txtBezorgHuisnummer
            // 
            this.txtBezorgHuisnummer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBezorgHuisnummer.Font = new System.Drawing.Font("Arial", 12F);
            this.txtBezorgHuisnummer.Location = new System.Drawing.Point(260, 63);
            this.txtBezorgHuisnummer.MaxLength = 5;
            this.txtBezorgHuisnummer.Name = "txtBezorgHuisnummer";
            this.txtBezorgHuisnummer.Size = new System.Drawing.Size(259, 26);
            this.txtBezorgHuisnummer.TabIndex = 2;
            // 
            // txtBezorgWoonplaats
            // 
            this.txtBezorgWoonplaats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBezorgWoonplaats.Font = new System.Drawing.Font("Arial", 12F);
            this.txtBezorgWoonplaats.Location = new System.Drawing.Point(260, 103);
            this.txtBezorgWoonplaats.MaxLength = 50;
            this.txtBezorgWoonplaats.Name = "txtBezorgWoonplaats";
            this.txtBezorgWoonplaats.Size = new System.Drawing.Size(259, 26);
            this.txtBezorgWoonplaats.TabIndex = 3;
            // 
            // btnOpslaan
            // 
            this.btnOpslaan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpslaan.Font = new System.Drawing.Font("Arial", 10F);
            this.btnOpslaan.Location = new System.Drawing.Point(418, 315);
            this.btnOpslaan.Name = "btnOpslaan";
            this.btnOpslaan.Size = new System.Drawing.Size(117, 42);
            this.btnOpslaan.TabIndex = 5;
            this.btnOpslaan.Text = "Opslaan";
            this.btnOpslaan.UseVisualStyleBackColor = true;
            this.btnOpslaan.Click += new System.EventHandler(this.btnOpslaan_Click);
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F);
            this.btnVensterSluiten.Location = new System.Drawing.Point(33, 432);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(117, 42);
            this.btnVensterSluiten.TabIndex = 2;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // FrmBestellingEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 497);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.gbBestellingEdit);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "FrmBestellingEdit";
            this.gbBestellingEdit.ResumeLayout(false);
            this.gbBestellingEdit.PerformLayout();
            this.pnlBestellingBezorgen.ResumeLayout(false);
            this.pnlBestellingBezorgen.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbBestellingEdit;
        private System.Windows.Forms.Label lblKlantnaam;
        private System.Windows.Forms.Label lblBetaalStatus;
        private System.Windows.Forms.CheckBox chBezorgen;
        private System.Windows.Forms.ComboBox cbBetaling;
        private System.Windows.Forms.ComboBox cbKlant;
        private System.Windows.Forms.Panel pnlBestellingBezorgen;
        private System.Windows.Forms.Label lblBezorgWoonplaats;
        private System.Windows.Forms.Label lblBezorgHuisnummer;
        private System.Windows.Forms.Label lblBezorgPostcode;
        private System.Windows.Forms.Label lblBezorgd;
        private System.Windows.Forms.TextBox txtBezorgWoonplaats;
        private System.Windows.Forms.TextBox txtBezorgHuisnummer;
        private System.Windows.Forms.TextBox txtBezorgPostcode;
        private System.Windows.Forms.Button btnOpslaan;
        private System.Windows.Forms.Button btnVensterSluiten;
    }
}