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
    public partial class FrmOverviewProduct : Form
    {
        // Maakt een nieuwe ProductController instantie aan
        private ProductController productController = new ProductController();

        public FrmOverviewProduct()
        {
            InitializeComponent();
        }

        private void FrmOverviewProduct_Load(object sender, EventArgs e)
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
            lvOverviewProduct.Columns.Add("Naam", 150);
            lvOverviewProduct.Columns.Add("Prijs", 75);
            lvOverviewProduct.Columns.Add("Omschrijving", 300);
            lvOverviewProduct.Columns.Add("Voorraad", 70);

            lvOverviewProduct.View = View.Details;

            // Hele rij selecteren
            lvOverviewProduct.FullRowSelect = true;

            // 1 rij selecteerbaar
            lvOverviewProduct.MultiSelect = false;
        }

        /// <summary>
        /// Vult de ListView met alle producten uit de database
        /// </summary>
        public void FillListView()
        {
            try
            {
                // ListView leegmaken
                lvOverviewProduct.Items.Clear();

                // Haalt alle producten uit de database op
                List<Product> productList = productController.GetProducts();

                // Doorloopt iedere product uit de list productList
                foreach (Product product in productList)
                {
                    // Maakt een nieuw ListViewItem aan en vult deze met de waardes van het product
                    ListViewItem item = new ListViewItem(product.Naam);

                    // Vult de overige kolommen in
                    item.SubItems.Add(string.Format("€" + product.Prijs));
                    item.SubItems.Add(product.Omschrijving);
                    item.SubItems.Add(product.Voorraad.ToString());

                    // Tag aan de ListViewItem geven
                    item.Tag = product;

                    // ListViewItem aan de ListView toevoegen
                    lvOverviewProduct.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Wordt getriggerd als een product in de ListView is geselecteerd 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lvOverviewProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Er is 1 product geselecteerd
            if (lvOverviewProduct.SelectedItems.Count == 1)
            {
                ButtonState(true);
            }
            // Er is 0 of zijn meerdere producten geselecteerd
            else
            {
                ButtonState(false);
            }
        }

        /// <summary>
        /// Product verwijderen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnProductVerwijderen_Click(object sender, EventArgs e)
        {
            // TESTEN

            // Het geselecteerde product ophalen
            Product geselecteerdeProduct = (Product)lvOverviewProduct.SelectedItems[0].Tag;

            DialogResult verwijderenProduct =
                MessageBox.Show($"Weet u zeker dat u het product {geselecteerdeProduct.Naam} wilt verwijderen?",
                "Verwijderen product", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (verwijderenProduct == DialogResult.Yes)
            {
                try
                {
                    // Controleert eerst of het product verwijderd mag worden

                    // Haalt alle bestellingen op die het geselecteerde product in bezit heeft
                    int productInBestelling = geselecteerdeProduct.BestellingProduct.Count;
                
                    // Haalt alle restaurants op die het geselecteerde product in bezit heeft
                    int productInRestaurants = geselecteerdeProduct.Restaurant.Count;

                    // Als een product in een bestelling zit, kan het product niet worden verwijderd
                    if (productInBestelling > 0)
                    {
                        MessageBox.Show($"Het product die u wilt verwijderen, is opgenomen in een of meerdere bestellingen. Verwijder eerst de bestelling(en) waar het product inzit, voordat u het product kan verwijderen.",
                                        "Het product zit in een bestelling", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    // Als een restaurant de producten heeft, kan het product niet worden verwijderd
                    else if (productInRestaurants > 0)
                    {
                        MessageBox.Show($"Het product die u wilt verwijderen, zit in restaurant(s). Verwijder eerst de restaurant(s) waar het product inzit, voordat u het product kan verwijderen.",
                                        "Restaurants is in bezit van dit product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        // Het product uit de database verwijderen
                        int verwijderdeProduct = productController.Delete(geselecteerdeProduct);

                        if (verwijderdeProduct == 1)
                        {
                            MessageBox.Show("Het product is succesvol verwijderd.");

                            // ListView opnieuw vullen met de nieuwe gegevens
                            FillListView();

                            // Buttons 'Item verwijderen' en 'Item aanpassen' onklikbaar maken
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
        /// Product wijzigen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnProductWijzigen_Click(object sender, EventArgs e)
        {
            // Haalt de geselecteerde product uit de ListView
            Product geselecteerdeProduct = (Product)lvOverviewProduct.SelectedItems[0].Tag;

            // Maakt een nieuwe FrmProductEdit instantie aan
            FrmProductEdit productBewerken = new FrmProductEdit(geselecteerdeProduct, this);

            // Het scherm tonen
            productBewerken.ShowDialog();

            // Buttons 'Item verwijderen' en 'Item bewerken' onklikbaar maken
            ButtonState(false);

            // ListView opnieuw inladen zodat die fucking Tag weer klopt!
            // Als de gebruiker een al bestaande restaurantsnaam invult en het scherm opnieuw opent,
            // werd de laatst ingevulde restaurantsnaam getoond.
            // Nu niet meer
            FillListView();
        }

        /// <summary>
        /// Buttons 'Item verwijderen' en 'Item aanpassen' klikbaar of onklikbaar maken afhankelijk wat de status van het formulier is
        /// </summary>
        /// <param name="state">True is dat de buttons klikbaar moeten zijn
        /// False is dat de buttons onklikbaar moeten zijn</param>
        private void ButtonState(bool state)
        {
            btnProductVerwijderen.Enabled = state;
            btnProductWijzigen.Enabled = state;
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
