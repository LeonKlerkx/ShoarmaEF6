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
    public partial class FrmOverviewBestelling : Form
    {
        // Maakt een nieuwe BestellingController instantie aan
        private BestellingController bestellingController = new BestellingController();

        public FrmOverviewBestelling()
        {
            InitializeComponent();
        }

        private void FrmOverviewBestelling_Load(object sender, EventArgs e)
        {
            // Voegt de kolommen aan de ListView toe
            FillColumnsListView();

            // Bestellingen aan de ListView toevoegen
            FillListView();

            // Buttons 'Bestelling bekijken', 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
            ButtonState(false);
        }

        /// <summary>
        /// Kolommen aan de ListView toevoegen
        /// </summary>
        private void FillColumnsListView()
        {
            // Kolommen aan de ListView toevoegen
            lvOverviewBestelling.Columns.Add("Bestellingsnummer", 125);
            lvOverviewBestelling.Columns.Add("Klantnaam", 175);
            lvOverviewBestelling.Columns.Add("Betaalstatus", 85);
            lvOverviewBestelling.Columns.Add("Bezorgstatus", 90);
            lvOverviewBestelling.Columns.Add("Bezorgpostcode", 110);
            lvOverviewBestelling.Columns.Add("Bezorghuisnummer", 125);
            lvOverviewBestelling.Columns.Add("Bezorgwoonplaats", 120);
            lvOverviewBestelling.Columns.Add("Bestelling afgerond", 125);

            // View van de ListView op Details zetten
            lvOverviewBestelling.View = View.Details;

            // De hele rij in de ListView selecteren
            lvOverviewBestelling.FullRowSelect = true;

            // 1 rij in de ListView klikbaar maken
            lvOverviewBestelling.MultiSelect = false;
        }

        /// <summary>
        /// ListView vullen met alle bestellingen
        /// </summary>
        public void FillListView()
        {
            try
            {
                // Bestellingen uit de ListView verwijderen
                lvOverviewBestelling.Items.Clear();

                // Haalt alle bestellingen via het .edmx file uit de database op
                List<Bestelling> bestellingList = bestellingController.GetBestellingen();

                // Loopt door iedere bestelling heen
                foreach (Bestelling bestelling in bestellingList)
                {
                    // Maakt een nieuwe ListViewItem aan en vult deze met de bestelling
                    ListViewItem item = new ListViewItem(bestelling.Bestellingsnummer.ToString());

                    // Vult de overige kolommen in de ListView in
                    item.SubItems.Add(bestelling.Klant.ToString());
                    item.SubItems.Add(bestelling.Betaalstatus);
                    item.SubItems.Add(bestelling.IsBezorgd ? "Bezorgen" : "Afhalen");
                    item.SubItems.Add(bestelling.BezorgPostcode != null ? bestelling.BezorgPostcode : "-");
                    item.SubItems.Add(bestelling.BezorgHuisnummer != null ? bestelling.BezorgHuisnummer : "-");
                    item.SubItems.Add(bestelling.BezorgWoonplaats != null ? bestelling.BezorgWoonplaats : "-");
                    item.SubItems.Add(bestelling.IsAfgerond ? "Ja" : "Nee");

                    // Object Bestelling als Tag aan het ListViewItem toevoegen
                    item.Tag = bestelling;

                    // ListViewItem aan de ListView toevoegen
                    lvOverviewBestelling.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Wordt getriggerd als een bestelling in de ListView is geselecteerd
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lvOverviewBestelling_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Als 1 bestelling is geselecteerd
            if (lvOverviewBestelling.SelectedItems.Count == 1)
            {
                ButtonState(true);
            }
            // Als er 0 of meerdere bestellingen zijn geselecteerd
            else
            {
                ButtonState(false);
            }
        }

        /// <summary>
        /// Bestelling verwijderen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnBestellingVerwijderen_Click(object sender, EventArgs e)
        {
            // Haalt de geselecteerde bestelling op
            Bestelling geselecteerdeBestelling = (Bestelling)lvOverviewBestelling.SelectedItems[0].Tag;

            // Melding aan de gebruiker tonen
            DialogResult verwijderenBestelling = MessageBox.Show($"Weet u zeker dat de bestelling met bestellingsnummer {geselecteerdeBestelling.Bestellingsnummer} van klant {geselecteerdeBestelling.Klant} wilt verwijderen?",
                "Verwijderen bestelling", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (verwijderenBestelling == DialogResult.Yes)
            {
                try
                {
                    // Haalt het aantal producten die in de geselecteerde bestelling zit op
                    int aantalProductenInBestelling = geselecteerdeBestelling.BestellingProduct.Count;

                    // Als er geen producten in de bestelling zitten
                    if (aantalProductenInBestelling == 0)
                    {
                        // Bestelling uit de database verwijderen
                        int affectedRows = bestellingController.Delete(geselecteerdeBestelling);

                        if (affectedRows == 1)
                        {
                            MessageBox.Show("De bestelling is succesvol verwijderd.");

                            // ListView opnieuw vullen met de nieuwe gegevens
                            FillListView();

                            // Buttons 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
                            ButtonState(false);
                        }
                    }
                    // In de bestelling zijn producten aanwezig
                    else
                    {
                        MessageBox.Show("De bestelling die je wilt verwijderen, bevat producten! Je dient eerst de bestelling leeg te maken voordat je de bestelling kunt verwijderen.",
                                        "Verwijderen bestelling mislukt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        /// <summary>
        /// Bestelling wijzigen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnBestellingWijzigen_Click(object sender, EventArgs e)
        {
            // Haalt de geselecteerde bestelling op
            Bestelling geselecteerdeBestelling = (Bestelling)lvOverviewBestelling.SelectedItems[0].Tag;

            // Maakt een nieuwe FrmBestellingEdit instantie aan
            FrmBestellingEdit bestellingAanpassen = new FrmBestellingEdit(geselecteerdeBestelling, this);

            // Het scherm tonen
            bestellingAanpassen.ShowDialog();

            // Buttons 'Bestelling bekijken', 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
            ButtonState(false);

            // ListView opnieuw vullen zodat de Tag van het ListViewItem weer klopt
            FillListView();
        }

        /// <summary>
        /// Formulier alle producten per bestelling bekijken tonen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnBestellingProductenBekijken_Click(object sender, EventArgs e)
        {
            Bestelling geselecteerdeBestelling = (Bestelling) lvOverviewBestelling.SelectedItems[0].Tag;

            FrmOverviewProductPerBestelling bestellingProductForm = new FrmOverviewProductPerBestelling(geselecteerdeBestelling);

            bestellingProductForm.ShowDialog();
        }


        /// <summary>
        /// Buttons 'Item verwijderen' en 'Item aanpassen' klikbaar of onklikbaar maken afhankelijk wat de status van het formulier is
        /// </summary>
        /// <param name="state">True is dat de buttons klikbaar moeten zijn
        /// False is dat de buttons onklikbaar moeten zijn</param>
        public void ButtonState(bool state)
        {
            btnBestellingProductenBekijken.Enabled = state;
            btnBestellingVerwijderen.Enabled = state;
            btnBestellingWijzigen.Enabled = state;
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
