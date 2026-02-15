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
    public partial class FrmOverviewRestaurant : Form
    {
        private RestaurantController restaurantController = new RestaurantController();

        public FrmOverviewRestaurant()
        {
            InitializeComponent();
        }

        private void FrmOverviewRestaurant_Load(object sender, EventArgs e)
        {
            FillColumnsListView();

            FillListView();

            // Buttons 'Producten bekijken', 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
            ButtonState(false);
        }

        /// <summary>
        /// Kolommen aan de ListView toevoegen
        /// </summary>
        private void FillColumnsListView()
        {
            lvOverviewRestaurant.Columns.Add("Naam", 150);
            lvOverviewRestaurant.Columns.Add("Adres", 176);
            lvOverviewRestaurant.Columns.Add("Openingstijden", 130);
            lvOverviewRestaurant.Columns.Add("Emailadres", 150);

            lvOverviewRestaurant.View = View.Details;

            // Heel de rij uit de ListView selecteren
            lvOverviewRestaurant.FullRowSelect = true;

            // 1 rij in de ListView klikbaar maken
            lvOverviewRestaurant.MultiSelect = false;
        }

        /// <summary>
        /// Vult de ListView met alle restauranten uit de database
        /// </summary>
        public void FillListView()
        {
            try
            {
                lvOverviewRestaurant.Items.Clear();

                // Alle restauranten uit de database halen (Entity .edmx file)
                var restaurantenList = restaurantController.GetRestaurants();

                // Door alle restauranten lopen
                foreach (Restaurant restaurant in restaurantenList)
                {
                    ListViewItem item = new ListViewItem(restaurant.Naam);

                    item.SubItems.Add(restaurant.Adres);
                    item.SubItems.Add(restaurant.Openingstijd);
                    item.SubItems.Add(restaurant.Emailadres);

                    // Restaurant BO Object aan de ListView toevoegen
                    item.Tag = restaurant;

                    // Restaurant aan de ListView toevoegen
                    lvOverviewRestaurant.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Wordt getriggerd als een restaurant in de ListView is geselecteerd
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lvOverviewRestaurant_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Er is 1 restaurant geselecteerd
            if (lvOverviewRestaurant.SelectedItems.Count == 1)
            {
                ButtonState(true);
            }
            // Er is 0 of zijn meerdere restaurants geselecteerd
            else
            {
                ButtonState(false);
            }
        }

        /// <summary>
        /// Restaurant verwijderen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRestaurantVerwijderen_Click(object sender, EventArgs e)
        {
            // Het geselecteerde restaurant ophalen
            Restaurant geselecteerdeRestaurant = (Restaurant)lvOverviewRestaurant.SelectedItems[0].Tag;

            DialogResult verwijderenRestaurant =
                MessageBox.Show($"Weet u zeker dat u het restaurant {geselecteerdeRestaurant.Naam} wilt verwijderen?",
                "Verwijderen restaurant", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (verwijderenRestaurant == DialogResult.Yes)
            {
                try
                {
                    // Controleert eerst of het restaurant verwijderd mag worden

                    // Haalt alle producten van het restaurant op
                    int productenVanRestaurant = geselecteerdeRestaurant.Product.Count;

                    // Als het restaurant producten heeft, kan het restaurant niet worden verwijderd
                    if (productenVanRestaurant > 0)
                    {
                        MessageBox.Show($"Het restaurant die u wilt verwijderen, heeft producten. Verwijder eerst de producten van het restaurant.",
                                        "Restaurant heeft producten", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        // Restaurant uit de database verwijderen
                        int verwijderdeRestaurant = restaurantController.Delete(geselecteerdeRestaurant);

                        if (verwijderdeRestaurant != 0)
                        {
                            MessageBox.Show("Het restaurant is succesvol verwijderd.");

                            // ListView opnieuw vullen met de nieuwe gegevens
                            FillListView();

                            // Buttons 'Producten bekijken', 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
                            ButtonState(false);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        /// <summary>
        /// Restaurant wijzigen scherm openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRestaurantWijzigen_Click(object sender, EventArgs e)
        {
            // Haalt het geselecteerde RestaurantBO Object op
            Restaurant wijzigdeRestaurant = (Restaurant)lvOverviewRestaurant.SelectedItems[0].Tag;

            // Maakt een nieuwe FrmRestaurantEdit instantie aan
            FrmRestaurantEdit restaurantBewerken = new FrmRestaurantEdit(wijzigdeRestaurant, this);

            // Het scherm tonen
            restaurantBewerken.ShowDialog();

            // Buttons 'Producten bekijken', 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
            ButtonState(false);

            // ListView opnieuw inladen zodat die fucking Tag weer klopt!
            // Als de gebruiker een al bestaande restaurantsnaam invult en het scherm opnieuw opent,
            // werd de laatst ingevulde restaurantsnaam getoond.
            // Nu niet meer
            FillListView();
        }

        /// <summary>
        /// Formulier alle producten per restaurant bekijken tonen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRestaurantProductenBekijken_Click(object sender, EventArgs e)
        {
            Restaurant geselecteerdeRestaurant = (Restaurant)lvOverviewRestaurant.SelectedItems[0].Tag;

            FrmOverviewProductPerRestaurant productRestaurantForm = new FrmOverviewProductPerRestaurant(geselecteerdeRestaurant);

            productRestaurantForm.ShowDialog();

        }

        /// <summary>
        /// Buttons 'Producten bekijken', 'Item verwijderen' en 'Item aanpassen' klikbaar of onklikbaar maken afhankelijk wat de status van het formulier is
        /// </summary>
        /// <param name="state">True is dat de buttons klikbaar moeten zijn
        /// False is dat de buttons onklikbaar moeten zijn</param>
        private void ButtonState(bool state)
        {
            btnRestaurantVerwijderen.Enabled = state;
            btnRestaurantWijzigen.Enabled = state;
            btnRestaurantProductenBekijken.Enabled = state;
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
