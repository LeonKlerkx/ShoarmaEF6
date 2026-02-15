using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShoarmaEF6.Entity;

namespace ShoarmaEF6.UI
{
    public partial class FrmBestellingEdit : Form
    {
        /// <summary>
        /// De mogelijke betaalopties binnen het restaurant
        /// </summary>
        private enum BetaalOpties
        {
            Contant,
            PIN,
        }

        // BestellingBO Object
        private Bestelling currentBestelling;

        // Form bestelling overview
        private FrmOverviewBestelling currentBestellingOverview;

        // Domaincontroller klant instantie aanmaken
        private KlantController klantController = new KlantController();

        // Domaincontroller bestelling instantie aanmaken
        private BestellingController bestellingController = new BestellingController();

        public FrmBestellingEdit(Bestelling bestelling, FrmOverviewBestelling overviewBestellingForm)
        {
            InitializeComponent();

            currentBestelling = bestelling;
            currentBestellingOverview = overviewBestellingForm;

            // Laad alle klanten uit de database in de combobox
            FillComboboxKlant();

            // Vult de combobox Betaling
            FillComboboxBetaling();

            // Bestelling toevoegen
            if (currentBestelling.Bestellingsnummer == 0)
            {
                this.Text = "Bestelling toevoegen";
                lblTitle.Text = "Bestelling toevoegen";

                chBezorgen.Checked = true;
            }
            else
            {
                this.Text = "Bestelling wijzigen";
                lblTitle.Text = "Bestelling wijzigen";

                cbKlant.Text = currentBestelling.Klant.ToString();
                cbBetaling.Text = currentBestelling.Betaalstatus.Trim();
                chBezorgen.Checked = currentBestelling.IsBezorgd ? true : false;

                // Toont de panel bezorgadres als de checkbox bezorgen is aangevinkt, anders niet
                pnlBestellingBezorgen.Visible = chBezorgen.Checked ? true : false;

                txtBezorgPostcode.Text = currentBestelling.BezorgPostcode;
                txtBezorgHuisnummer.Text = currentBestelling.BezorgHuisnummer;
                txtBezorgWoonplaats.Text = currentBestelling.BezorgWoonplaats;
            }
        }

        /// <summary>
        /// Laad alle klanten die in de database zitten, in de combobox
        /// </summary>
        private void FillComboboxKlant()
        {
            try
            {
                // Combobox klant leegmaken
                cbKlant.Items.Clear();

                // Haalt alle klanten via het .edmx file uit de database
                List<Klant> klantList = klantController.GetKlants();

                // Loopt iedere klant door de List klantList
                foreach (Klant klant in klantList)
                {
                    // Voeg Het KlantBO Object aan de Combobox toe
                    cbKlant.Items.Add(klant);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Vult de Combobox betaling met vaste waardes (CHECK in de database)
        /// </summary>
        private void FillComboboxBetaling()
        {
            // Combobox betaling leegmaken
            cbBetaling.Items.Clear();

            // Loopt door iedere waarde uit de Enumeration BetaalOpties
            foreach (var betaling in Enum.GetValues(typeof(BetaalOpties)))
            {
                // Houdt bij of de letter een hoofdletter of een kleine letter moet zijn
                bool hoofdletter = true;
                // Wordt uiteindelijk in de Combobox betaling gezet
                string betaal = string.Empty;
                foreach (var c in betaling.ToString())
                {
                    if (hoofdletter)
                    {
                        // Eerste letter een hoofdletter maken
                        betaal += c.ToString().ToUpper();
                        hoofdletter = false;
                    }
                    else
                        // Alle andere letters een kleine letter maken
                        betaal += c.ToString().ToLower();
                }

                cbBetaling.Items.Add(betaal);
            }

          //  cbBetaling.Items.Add("Contant");
          //  cbBetaling.Items.Add("Pin");
        }

        /// <summary>
        /// Wordt getriggerd als je de checkbox bezorgen aan- of uitvinkt
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chBezorgen_CheckedChanged(object sender, EventArgs e)
        {
            if (chBezorgen.Checked)
                pnlBestellingBezorgen.Visible = true;
            else
                pnlBestellingBezorgen.Visible = false;
        }

        /// <summary>
        /// Bestelling opslaan
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpslaan_Click(object sender, EventArgs e)
        {
            // Als alle velden zijn ingevuld
            // Vierde regel controleert of de checkbox is uitgevinkt. Als de checkbox niet is aangevinkt, hoef je niet op bezorgadres te controleren
            if (cbKlant.SelectedIndex != -1 && cbBetaling.SelectedIndex != -1
                && (chBezorgen.Checked && txtBezorgPostcode.Text != string.Empty &&
                txtBezorgHuisnummer.Text != string.Empty && txtBezorgWoonplaats.Text != string.Empty
                || !chBezorgen.Checked))
            {
                try
                {
                    // Bestelling toevoegen
                    if (currentBestelling.Bestellingsnummer == 0)
                    {
                        // BestellingBO Object vullen
                        VullenBestellingBO();

                        int affectedRows = bestellingController.Create(currentBestelling);

                        // Bestelling aan de database toegevoegd
                        if (affectedRows == 1)
                        {
                            MessageBox.Show("De bestelling is succesvol aangemaakt. Dit scherm wordt nu afgesloten.");

                            this.Close();

                            // ListView opnieuw vullen met het toegevoegde product
                            currentBestellingOverview.FillListView();
                        }
                    }
                    // Bestelling wijzigen
                    else
                    {
                        // BestellingBO Object vullen
                        VullenBestellingBO();

                        int affectedRows = bestellingController.Update(currentBestelling);

                        // Bestelling is in de database gewijzigd
                        if (affectedRows == 1)
                        {
                            MessageBox.Show("De bestelling is succesvol gewijzigd. Dit scherm wordt nu afgesloten.");

                            this.Close();

                            // ListView opnieuw vullen met de gewijzigde bestelling
                            currentBestellingOverview.FillListView();
                        }
                        // De bestelling kan niet worden gewijzigd / is identiek hetzelfde
                        else
                        {
                            MessageBox.Show("De bestelling kan niet worden gewijzigd omdat alle ingevulde gegevens hetzelfde zijn gebleven.", "Oorspronkelijke bestellingsgegevens nog een keer wijzigen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

               // MessageBox.Show("Gelukt");
            }
            // Als een of meerdere velden leeg zijn
            else
            {
                MessageBox.Show("Niet alle velden zijn ingevuld! Vul alle velden in.", "Invoeren velden", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Vult het BestellingBO Object met de ingevulde waardes
        /// </summary>
        private void VullenBestellingBO()
        {
            //  currentBestelling.Klant = (Klant) cbKlant.SelectedItem;

            Klant geselecteerdeKlant = (Klant) cbKlant.SelectedItem;
            currentBestelling.Klantnummer = geselecteerdeKlant.Klantnummer;

            // PIN met hoofdletters schrijven als pin is gekozen
            currentBestelling.Betaalstatus = cbBetaling.Text == "Pin" ? "PIN" : "Contant";
            currentBestelling.IsBezorgd = chBezorgen.Checked;

            if (chBezorgen.Checked)
            {
                currentBestelling.BezorgPostcode = txtBezorgPostcode.Text;
                currentBestelling.BezorgHuisnummer = txtBezorgHuisnummer.Text;
                currentBestelling.BezorgWoonplaats = txtBezorgWoonplaats.Text;
            }
            else
            {
                currentBestelling.BezorgPostcode = null;
                currentBestelling.BezorgHuisnummer = null;
                currentBestelling.BezorgWoonplaats = null;
            }

            currentBestelling.IsAfgerond = false;
        }

        /// <summary>
        /// Venster sluiten
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnVensterSluiten_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
