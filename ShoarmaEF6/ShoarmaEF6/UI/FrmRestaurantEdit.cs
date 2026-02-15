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
    public partial class FrmRestaurantEdit : Form
    {
        #region declareren losse variabelen
        private string restaurantnaam;
        private string restaurantadres;
        private string restaurantemail;
        #endregion

        // RestaurantBO Object
        private Restaurant currentRestaurant = null;

        // Scherm restaurant overview form
        private FrmOverviewRestaurant currentRestaurantOverview;

        // Domaincontroller restaurant instantie aanmaken
        private RestaurantController restaurantController = new RestaurantController();

        public FrmRestaurantEdit(Restaurant restaurantBO, FrmOverviewRestaurant restaurantOverviewFormulier)
        {
            InitializeComponent();
            
            currentRestaurant = restaurantBO;
            currentRestaurantOverview = restaurantOverviewFormulier;

            // Restaurant toevoegen
            if (currentRestaurant.RestaurantId == 0)
            {
                this.Text = "Restaurant toevoegen";
                lblTitel.Text = "Restaurant toevoegen";
            }
            // Restaurant wijzigen
            else
            {
                this.Text = "Restaurant wijzigen";
                lblTitel.Text = "Restaurant wijzigen";

                txtRestaurantNaam.Text = currentRestaurant.Naam;
                txtRestaurantAdres.Text = currentRestaurant.Adres;
                txtRestaurantOpeningstijden.Text = currentRestaurant.Openingstijd;
                txtRestaurantEmailadres.Text = currentRestaurant.Emailadres;

                // Alternatieve kolommen met de geselecteerde waardes vullen
                restaurantnaam = currentRestaurant.Naam;
                restaurantadres = currentRestaurant.Adres;
                restaurantemail = currentRestaurant.Emailadres;
            }
        }

        /// <summary>
        /// Restaurant opslaan
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpslaan_Click(object sender, EventArgs e)
        {
            // Als alle velden zijn ingevuld
            if (txtRestaurantNaam.Text != string.Empty && txtRestaurantAdres.Text != string.Empty
                && txtRestaurantOpeningstijden.Text != string.Empty && txtRestaurantEmailadres.Text != string.Empty)
            {
                try
                {
                    // Restaurant toevoegen
                    if (currentRestaurant.RestaurantId == 0)
                    {
                        // RestaurantBO Object vullen
                        VullenRestaurantBO();

                        // Restaurant mag worden aangemaakt in de database
                        if (GetRestaurants(false).Count != 0)
                        {
                            int affectedRows = restaurantController.Create(currentRestaurant);

                            // Restaurant aan de database toegevoegd
                            if (affectedRows == 1)
                            {
                                MessageBox.Show("Het restaurant is succesvol aangemaakt. Dit scherm wordt nu afgesloten.");

                                this.Close();

                                // ListView opnieuw vullen met het toegevoegde restaurant
                                currentRestaurantOverview.FillListView();
                            }
                        }
                    }
                    // Restaurant wijzigen
                    else
                    {
                        // RestaurantBO Object vullen
                        VullenRestaurantBO();

                        // Restaurant mag worden gewijzigd in de database
                        if (GetRestaurants(true).Count != 0)
                        {
                            // 1 als een waarde van een kolom is gewijzigd
                            // 0 als alle waardes identiek hetzelfde zijn wat al in de database staat
                            int affectedRows = restaurantController.Update(currentRestaurant);

                            // Het restaurant is in de database gewijzigd
                            if (affectedRows == 1)
                            {
                                MessageBox.Show("Het restaurant is succesvol gewijzigd. Dit scherm wordt nu afgesloten.");

                                this.Close();

                                // ListView opnieuw vullen met het gewijzigde restaurant
                                currentRestaurantOverview.FillListView();
                            }
                            // Het retaurant kan niet worden gewijzigd
                            else
                            {
                                MessageBox.Show("Het restaurant kan niet worden gewijzigd omdat alle ingevulde gegevens hetzelfde zijn gebleven.", "Oorspronkelijke restaurantgegevens nog een keer wijzigen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        /// Vult het Restaurant BO Object met de ingevulde waardes
        /// </summary>
        private void VullenRestaurantBO()
        {
            currentRestaurant.Naam = txtRestaurantNaam.Text;
            currentRestaurant.Adres = txtRestaurantAdres.Text;
            currentRestaurant.Openingstijd = txtRestaurantOpeningstijden.Text;
            currentRestaurant.Emailadres = txtRestaurantEmailadres.Text;
        }

        /// <summary>
        /// Haalt alle Restaurants via de .edmx file uit de database op
        /// en controleert of de ingevulde informatie opgeslagen mag worden
        /// </summary>
        /// <returns></returns>
        private List<Restaurant> GetRestaurants(bool update = false)
        {
            try
            {
                List<Restaurant> getAllRestaurants = restaurantController.GetRestaurants();

                // Filter de restaurants met dezelfde naam uit de List getAllRestaurants
                var restaurantNaam = getAllRestaurants.Where(naam => naam.Naam.Trim().ToLower() == currentRestaurant.Naam.Trim().ToLower()).ToList();

                // Melding aan de gebruiker tonen als de restaurantnaam al in de database bestaat
                // Toevoegen met 
                if ((!update && restaurantNaam.Count > 0) || (update && restaurantNaam.Count == 1 && txtRestaurantNaam.Text != restaurantnaam))
               // if (restaurantNaam.Count() == 1)
                {
                    MessageBox.Show($"Restaurantnaam {currentRestaurant.Naam} bestaat al! Vul een andere naam in.", "Bestaande restaurantsnaam", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<Restaurant>();
                }

                // Filter de restaurants met hetzelfde adres uit de List getAllRestaurants
                var restaurantAdres = getAllRestaurants.Where(adres => adres.Adres.Trim().ToLower() == currentRestaurant.Adres.Trim().ToLower()).ToList();

                // Melding aan de gebruiker tonen als het restaurantadres al in de database bestaat
                //  if (restaurantAdres.Count() == 1)
                if ((!update && restaurantAdres.Count > 0) || (update && restaurantAdres.Count == 1 && txtRestaurantAdres.Text != restaurantadres))
                {
                    MessageBox.Show($"Restaurantadres {currentRestaurant.Adres} bestaat al! Vul een andere adres in.", "Bestaande restaurantadres", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<Restaurant>();
                }

                // Filter de restaurants met hetzelfde emailadres uit de List getAllRestaurants
                var restaurantEmail = getAllRestaurants.Where(email => email.Emailadres.Trim().ToLower() == currentRestaurant.Emailadres.Trim().ToLower()).ToList();

                // Melding aan de gebruiker tonen als het restaurantemailadres al in de database bestaat
                if ((!update && restaurantEmail.Count > 0) || (update && restaurantEmail.Count == 1 && txtRestaurantEmailadres.Text != restaurantemail))
                {
                    MessageBox.Show($"Restaurant e-mailadres {currentRestaurant.Emailadres} bestaat al! Vul een andere e-mailadres in.", "Bestaande restaurant e-mailades", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<Restaurant>();
                }

                return getAllRestaurants;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return new List<Restaurant>();
            }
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
