
namespace ShoarmaEF6.UI
{
    partial class FrmRestaurantEdit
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
            this.lblTitel = new System.Windows.Forms.Label();
            this.lblRestaurantnaam = new System.Windows.Forms.Label();
            this.lblRestaurantadres = new System.Windows.Forms.Label();
            this.lblRestaurantopeningstijd = new System.Windows.Forms.Label();
            this.lblRestaurantemailadres = new System.Windows.Forms.Label();
            this.txtRestaurantAdres = new System.Windows.Forms.TextBox();
            this.txtRestaurantOpeningstijden = new System.Windows.Forms.TextBox();
            this.gbRestaurantEdit = new System.Windows.Forms.GroupBox();
            this.btnVensterSluiten = new System.Windows.Forms.Button();
            this.txtRestaurantEmailadres = new System.Windows.Forms.TextBox();
            this.btnOpslaan = new System.Windows.Forms.Button();
            this.txtRestaurantNaam = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.Location = new System.Drawing.Point(36, 20);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(0, 23);
            this.lblTitel.TabIndex = 0;
            // 
            // lblRestaurantnaam
            // 
            this.lblRestaurantnaam.AutoSize = true;
            this.lblRestaurantnaam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestaurantnaam.Location = new System.Drawing.Point(42, 80);
            this.lblRestaurantnaam.Name = "lblRestaurantnaam";
            this.lblRestaurantnaam.Size = new System.Drawing.Size(50, 18);
            this.lblRestaurantnaam.TabIndex = 0;
            this.lblRestaurantnaam.Text = "Naam";
            // 
            // lblRestaurantadres
            // 
            this.lblRestaurantadres.AutoSize = true;
            this.lblRestaurantadres.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestaurantadres.Location = new System.Drawing.Point(42, 128);
            this.lblRestaurantadres.Name = "lblRestaurantadres";
            this.lblRestaurantadres.Size = new System.Drawing.Size(50, 18);
            this.lblRestaurantadres.TabIndex = 0;
            this.lblRestaurantadres.Text = "Adres";
            // 
            // lblRestaurantopeningstijd
            // 
            this.lblRestaurantopeningstijd.AutoSize = true;
            this.lblRestaurantopeningstijd.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestaurantopeningstijd.Location = new System.Drawing.Point(42, 177);
            this.lblRestaurantopeningstijd.Name = "lblRestaurantopeningstijd";
            this.lblRestaurantopeningstijd.Size = new System.Drawing.Size(112, 18);
            this.lblRestaurantopeningstijd.TabIndex = 0;
            this.lblRestaurantopeningstijd.Text = "Openingstijden";
            // 
            // lblRestaurantemailadres
            // 
            this.lblRestaurantemailadres.AutoSize = true;
            this.lblRestaurantemailadres.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestaurantemailadres.Location = new System.Drawing.Point(42, 225);
            this.lblRestaurantemailadres.Name = "lblRestaurantemailadres";
            this.lblRestaurantemailadres.Size = new System.Drawing.Size(93, 18);
            this.lblRestaurantemailadres.TabIndex = 0;
            this.lblRestaurantemailadres.Text = "E-mailadres";
            // 
            // txtRestaurantAdres
            // 
            this.txtRestaurantAdres.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRestaurantAdres.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRestaurantAdres.Location = new System.Drawing.Point(293, 129);
            this.txtRestaurantAdres.Name = "txtRestaurantAdres";
            this.txtRestaurantAdres.Size = new System.Drawing.Size(271, 26);
            this.txtRestaurantAdres.TabIndex = 2;
            // 
            // txtRestaurantOpeningstijden
            // 
            this.txtRestaurantOpeningstijden.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRestaurantOpeningstijden.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRestaurantOpeningstijden.Location = new System.Drawing.Point(293, 178);
            this.txtRestaurantOpeningstijden.Name = "txtRestaurantOpeningstijden";
            this.txtRestaurantOpeningstijden.Size = new System.Drawing.Size(271, 26);
            this.txtRestaurantOpeningstijden.TabIndex = 3;
            // 
            // gbRestaurantEdit
            // 
            this.gbRestaurantEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbRestaurantEdit.Location = new System.Drawing.Point(33, 48);
            this.gbRestaurantEdit.Name = "gbRestaurantEdit";
            this.gbRestaurantEdit.Size = new System.Drawing.Size(551, 278);
            this.gbRestaurantEdit.TabIndex = 0;
            this.gbRestaurantEdit.TabStop = false;
            // 
            // btnVensterSluiten
            // 
            this.btnVensterSluiten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVensterSluiten.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVensterSluiten.Location = new System.Drawing.Point(33, 333);
            this.btnVensterSluiten.Name = "btnVensterSluiten";
            this.btnVensterSluiten.Size = new System.Drawing.Size(125, 38);
            this.btnVensterSluiten.TabIndex = 6;
            this.btnVensterSluiten.Text = "Venster sluiten";
            this.btnVensterSluiten.UseVisualStyleBackColor = true;
            this.btnVensterSluiten.Click += new System.EventHandler(this.btnVensterSluiten_Click);
            // 
            // txtRestaurantEmailadres
            // 
            this.txtRestaurantEmailadres.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRestaurantEmailadres.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRestaurantEmailadres.Location = new System.Drawing.Point(293, 226);
            this.txtRestaurantEmailadres.Name = "txtRestaurantEmailadres";
            this.txtRestaurantEmailadres.Size = new System.Drawing.Size(271, 26);
            this.txtRestaurantEmailadres.TabIndex = 4;
            // 
            // btnOpslaan
            // 
            this.btnOpslaan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpslaan.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpslaan.Location = new System.Drawing.Point(440, 269);
            this.btnOpslaan.Name = "btnOpslaan";
            this.btnOpslaan.Size = new System.Drawing.Size(125, 38);
            this.btnOpslaan.TabIndex = 5;
            this.btnOpslaan.Text = "Opslaan";
            this.btnOpslaan.UseVisualStyleBackColor = true;
            this.btnOpslaan.Click += new System.EventHandler(this.btnOpslaan_Click);
            // 
            // txtRestaurantNaam
            // 
            this.txtRestaurantNaam.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRestaurantNaam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRestaurantNaam.Location = new System.Drawing.Point(293, 81);
            this.txtRestaurantNaam.Name = "txtRestaurantNaam";
            this.txtRestaurantNaam.Size = new System.Drawing.Size(271, 26);
            this.txtRestaurantNaam.TabIndex = 1;
            // 
            // FrmRestaurantEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 383);
            this.Controls.Add(this.btnOpslaan);
            this.Controls.Add(this.txtRestaurantEmailadres);
            this.Controls.Add(this.btnVensterSluiten);
            this.Controls.Add(this.txtRestaurantOpeningstijden);
            this.Controls.Add(this.txtRestaurantAdres);
            this.Controls.Add(this.txtRestaurantNaam);
            this.Controls.Add(this.lblRestaurantemailadres);
            this.Controls.Add(this.lblRestaurantopeningstijd);
            this.Controls.Add(this.lblRestaurantadres);
            this.Controls.Add(this.lblRestaurantnaam);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.gbRestaurantEdit);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FrmRestaurantEdit";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblRestaurantnaam;
        private System.Windows.Forms.Label lblRestaurantadres;
        private System.Windows.Forms.Label lblRestaurantopeningstijd;
        private System.Windows.Forms.Label lblRestaurantemailadres;
        private System.Windows.Forms.TextBox txtRestaurantAdres;
        private System.Windows.Forms.TextBox txtRestaurantOpeningstijden;
        private System.Windows.Forms.GroupBox gbRestaurantEdit;
        private System.Windows.Forms.Button btnVensterSluiten;
        private System.Windows.Forms.TextBox txtRestaurantEmailadres;
        private System.Windows.Forms.Button btnOpslaan;
        private System.Windows.Forms.TextBox txtRestaurantNaam;
    }
}