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
    public partial class FrmKlantEdit : Form
    {
        // KlantBO Object
        private Klant currentKlant;

        // Slaat de geselecteerde e-mailadres op
        private string currentEmailadres;

        private FrmOverviewKlant currentKlantOverzicht;

        // Maakt een nieuwe KlantController (Domaincontroller) instantie aan
        private KlantController klantController = new KlantController();

        public FrmKlantEdit(Klant klantBO, FrmOverviewKlant overviewKlantForm)
        {
            InitializeComponent();

            currentKlant = klantBO;
            currentKlantOverzicht = overviewKlantForm;

            // Klant toevoegen
            if (currentKlant.Klantnummer == 0)
            {
                this.Text = "Klant toevoegen";
                lblTitle.Text = "Klant toevoegen";
            }
            // Klant wijzigen
            else
            {
                this.Text = "Klant wijzigen";
                lblTitle.Text = "Klant wijzigen";

                txtKlantNaam.Text = currentKlant.Naam;
                txtKlantPostcode.Text = currentKlant.Postcode;
                txtKlantWoonplaats.Text = currentKlant.Woonplaats;
                txtKlantEmailadres.Text = currentKlant.Emailadres;

                // UNIQUE kolom met de geselecteerde waarde invullen
                currentEmailadres = currentKlant.Emailadres;
            }
        }

        /// <summary>
        /// Klant opslaan
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpslaan_Click(object sender, EventArgs e)
        {
            // Als alle velden zijn ingevuld
            if (txtKlantNaam.Text != string.Empty && txtKlantPostcode.Text != string.Empty
                && txtKlantWoonplaats.Text != string.Empty && txtKlantEmailadres.Text != string.Empty)
            {
                try
                {
                    // Klant toevoegen
                    if (currentKlant.Klantnummer == 0)
                    {
                        // KlantBO Object vullen
                        VullenKlantBO();

                        // De nieuwe klant mag in de database worden toegevoegd
                        if (GetKlants(false).Count != 0)
                        {
                            int affectedRows = klantController.Create(currentKlant);

                            if (affectedRows == 1)
                            {
                                MessageBox.Show("De klant is succesvol toegevoegd. Dit scherm wordt nu afgesloten.");

                                this.Close();

                                // ListView opnieuw vullen waar de nieuwe klant (eigenlijk) zichtbaar moet zijn
                                currentKlantOverzicht.FillListView();
                            }
                        }
                    }
                    // Klant wijzigen
                    else
                    {
                        // KlantBO Object vullen
                        VullenKlantBO();

                        // De bestaande klant mag in de database gewijzigd worden
                        if (GetKlants(true).Count != 0)
                        {
                            // 1 als een waarde van een kolom is gewijzigd
                            // 0 als alle waardes identiek hetzelfde zijn wat al in de database staat
                            int affectedRows = klantController.Update(currentKlant);

                            // De klant is in de database gewijzigd
                            if (affectedRows == 1)
                            {
                                MessageBox.Show("De klant is succesvol gewijzigd. Dit scherm wordt nu afgesloten.");

                                this.Close();

                                // ListView opnieuw vullen
                                currentKlantOverzicht.FillListView();
                            }
                            // De klant kan niet worden gewijzigd
                            else
                            {
                                MessageBox.Show("De klant kan niet worden gewijzigd omdat alle ingevulde gegevens hetzelfde zijn gebleven.", "Oorspronkelijke klantgegevens nog een keer wijzigen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            // Als een of meerdere velden leeg zijn
            else
            {
                MessageBox.Show("Niet alle velden zijn ingevuld! Vul alle velden in.", "Invoeren velden", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Haalt alle Klanten via de .edmx file uit de database op
        /// en controleert of de ingevulde informatie opgeslagen mag worden
        /// </summary>
        /// <param name="update">Is het klant toevoegen of klant wijzigen?</param>
        /// <returns>Bij een (fout)melding een lege lijst met klanten
        /// anders een lijst met alle klanten uit de database</returns>
        private List<Klant> GetKlants(bool update = false)
        {
            try
            {
                // Haalt alle klanten via het .edmx file uit de database op
                List<Klant> getAllKlants = klantController.GetKlants();

                // Filter de klanten met hetzelfde e-mailadressen uit de List klantList en converteer deze naar een List<>
                var emailadresKlant = getAllKlants.Where(klant => klant.Emailadres.Trim().ToLower() == currentKlant.Emailadres.Trim().ToLower()).ToList();

                // Als het ingevulde e-mailadres in de List voorkomt
                if ((!update && emailadresKlant.Count > 0) || (update && emailadresKlant.Count == 1 && txtKlantEmailadres.Text.Trim().ToLower() != currentEmailadres.Trim().ToLower()))
                {
                    MessageBox.Show($"Het emailadres {currentKlant.Emailadres} bestaat al! Vul een andere e-mailadres in.", "Bestaande e-mailadres", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<Klant>();
                }
                else
                    return getAllKlants;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return new List<Klant>();
            }
        }

        /// <summary>
        /// Vult het KlantBO Object met de ingevulde waardes
        /// </summary>
        private void VullenKlantBO()
        {
            currentKlant.Naam = txtKlantNaam.Text;
            currentKlant.Postcode = txtKlantPostcode.Text;
            currentKlant.Woonplaats = txtKlantWoonplaats.Text;
            currentKlant.Emailadres = txtKlantEmailadres.Text;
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
