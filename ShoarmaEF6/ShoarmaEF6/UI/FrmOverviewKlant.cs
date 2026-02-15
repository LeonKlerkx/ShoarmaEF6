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
    public partial class FrmOverviewKlant : Form
    {
        // Maakt een nieuwe KlantController instantie aan
        private KlantController klantController = new KlantController();

        public FrmOverviewKlant()
        {
            InitializeComponent();
        }

        private void FrmOverviewKlant_Load(object sender, EventArgs e)
        {
            FillColumnsListView();

            FillListView();

            // Buttons 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
            ButtonState(false);
        }

        /// <summary>
        /// Kolommen aan de ListView toevoegen
        /// </summary>
        private void FillColumnsListView()
        {
            lvOverviewKlant.Columns.Add("Naam", 200);
            lvOverviewKlant.Columns.Add("Postcode", 75);
            lvOverviewKlant.Columns.Add("Woonplaats", 175);
            lvOverviewKlant.Columns.Add("E-mailadres", 180);

            // View van de ListView op Details zetten
            lvOverviewKlant.View = View.Details;

            // Hele rij selecteren
            lvOverviewKlant.FullRowSelect = true;

            // 1 rij klikbaar maken
            lvOverviewKlant.MultiSelect = false;
        }

        /// <summary>
        /// Vult de ListView met alle klanten uit de database
        /// </summary>
        public void FillListView()
        {
            try
            {
                lvOverviewKlant.Items.Clear();

                // Haalt alle klanten uit de database op
                List<Klant> klantList = klantController.GetKlants();

                // Doorloopt iedere klant uit de List klantList
                foreach(Klant klant in klantList)
                {
                    ListViewItem item = new ListViewItem(klant.Naam);

                    item.SubItems.Add(klant.Postcode);
                    item.SubItems.Add(klant.Woonplaats);
                    item.SubItems.Add(klant.Emailadres);

                    // Object als Tag toevoegen
                    item.Tag = klant;

                    // ListViewItem aan de ListView toevoegen
                    lvOverviewKlant.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Wordt getriggerd als een klant in de ListView is geselecteerd
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lvOverviewKlant_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Er is 1 klant geselecteerd
            if (lvOverviewKlant.SelectedItems.Count == 1)
            {
                ButtonState(true);
            }
            // Er is 0 of zijn meerdere klanten geselecteerd
            else
            {
                ButtonState(false);
            }
        }

        /// <summary>
        /// Klant verwijderen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnKlantVerwijderen_Click(object sender, EventArgs e)
        {
            // Het geselecteerde klant ophalen
            Klant geselecteerdeKlant = (Klant)lvOverviewKlant.SelectedItems[0].Tag;

            // Melding aan de gebruiker tonen
            DialogResult verwijderenKlant =
                MessageBox.Show($"Weet u zeker dat u klant {geselecteerdeKlant} wilt verwijderen?",
                "Verwijderen klant", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (verwijderenKlant == DialogResult.Yes)
            {
                try
                {
                    // Haalt het aantal bestellingen die de klant heeft geplaatst op
                    int aantalBestellingenVoorKlant = geselecteerdeKlant.Bestelling.Count;

                    // Als de klant geen bestellingen heeft geplaatst
                    if (aantalBestellingenVoorKlant == 0)
                    {
                        // De klant uit de database verwijderen
                        int verwijderdeKlant = klantController.Delete(geselecteerdeKlant);

                        if (verwijderdeKlant == 1)
                        {
                            MessageBox.Show("De klant is succesvol verwijderd.");

                            // ListView opnieuw vullen met de nieuwe gegevens
                            FillListView();

                            // Buttons 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
                            ButtonState(false);
                        }
                    }
                    // Als de klant 1 of meerdere bestellingen heeft uitstaan
                    else
                    {
                        MessageBox.Show($"De klant die u wilt verwijderen, heeft bestellingen geplaatst. Verwijder eerst alle bestellingen van de klant voordat je de klant kunt verwijderen.",
                                        "De klant heeft bestellingen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        /// <summary>
        /// Klant wijzigen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnKlantWijzigen_Click(object sender, EventArgs e)
        {
            // Haalt de geselecteerde klant op
            Klant geselecteerdeKlant = (Klant)lvOverviewKlant.SelectedItems[0].Tag;

            // Maakt een nieuwe frmKlantEdit instantie aan
            FrmKlantEdit klantWijzigen = new FrmKlantEdit(geselecteerdeKlant, this);

            // Het scherm tonen
            klantWijzigen.ShowDialog();

            // Buttons 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
            ButtonState(false);

            // ListView opnieuw vullen zodat de Tag weer klopt
            FillListView();
        }

        /// <summary>
        /// Buttons 'Item verwijderen' en 'Item aanpassen' klikbaar of onklikbaar maken afhankelijk wat de status van het formulier is
        /// </summary>
        /// <param name="state">True is dat de buttons klikbaar moeten zijn
        /// False is dat de buttons onklikbaar moeten zijn</param>
        private void ButtonState(bool state)
        {
            btnKlantVerwijderen.Enabled = state;
            btnKlantWijzigen.Enabled = state;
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
