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
    public partial class FrmOverviewProductPerRestaurant : Form
    {
        private RestaurantProductController restaurantProduct = new RestaurantProductController();

        private Restaurant currentRestaurant;

        public FrmOverviewProductPerRestaurant(Restaurant restaurant)
        {
            InitializeComponent();

           // List<RestaurantProduct> restaurantProductList = restaurantProduct.GetRestaurantByProduct(restaurant.RestaurantId);
            
            // Het geselecteerde restaurant aan de property geven
            currentRestaurant = restaurant;

            lblTitle.Text = $"Alle producten uit het restaurant {currentRestaurant.Naam}.";

            bool isProductRestaurant = false;
            if (currentRestaurant.Product.Count > 0)
                isProductRestaurant = true;

            FillColumnsListView(isProductRestaurant);

            FillListView(isProductRestaurant);

            ButtonState(false);
        }

        /// <summary>
        /// Maakt kolommen in de ListView aan
        /// </summary>
        private void FillColumnsListView(bool isProductRestaurant)
        {
            if (isProductRestaurant)
            {
                lvRestaurantProducten.Columns.Add("Naam", 250);
                lvRestaurantProducten.Columns.Add("Omschrijving", 345);

                lvRestaurantProducten.View = View.Details;

                // Heel de rij selecteerbaar maken
                lvRestaurantProducten.FullRowSelect = true;
                // 1 rij klikbaar maken
                lvRestaurantProducten.MultiSelect = false;
            }
        }

        /// <summary>
        /// Vult de ListView met alle producten van het geselecteerde restaurant vanuit de koppeltabel
        /// </summary>
        /// <param name="isProductRestaurant">Heeft het geselecteerde restaurant producten?</param>
        public void FillListView(bool isProductRestaurant = true)
        {
            // Het restaurant heeft producten
            if (isProductRestaurant)
            {
                try
                {
                    lvRestaurantProducten.Items.Clear();

                    // Haalt alle producten van het geselecteerde restaurant uit de database op (uit de koppeltabel RestaurantProduct)
                    List<RestaurantProduct> restaurantProductList = restaurantProduct.GetRestaurantByProduct(currentRestaurant.RestaurantId);

                    foreach (RestaurantProduct restaurantProduct in restaurantProductList)
                    {
                        ListViewItem item = new ListViewItem(restaurantProduct.Product.Naam);
                        item.SubItems.Add(restaurantProduct.Product.Omschrijving);

                        item.Tag = restaurantProduct;

                        lvRestaurantProducten.Items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"De producten van het restaurant kunnenn niet worden uitgelezen: {ex.Message}");
                }
            }
            // Het restaurant heeft geen producten
            else
            {
                RemoveListViewAndCreateALabel();
            }
        }


        /// <summary>
        /// Vult de ListView met alle producten van het geselecteerde restaurant
        /// </summary>
        private void FillListViewVanuitAlleProductenUitRestaurant(bool isProductRestaurant)
        {
            lvRestaurantProducten.Items.Clear();

            if (isProductRestaurant)
            {
                try
                {
                    foreach (Product productVanRestaurant in currentRestaurant.Product)
                    {
                        ListViewItem item = new ListViewItem(productVanRestaurant.Naam);
                        item.SubItems.Add(productVanRestaurant.Omschrijving);

                        // Object als Tag aan de ListView toevoegen
                        item.Tag = productVanRestaurant;

                        // Producten van het restaurant aan de ListView toevoegen
                        lvRestaurantProducten.Items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                RemoveListViewAndCreateALabel();
            }
        }


        /// <summary>
        /// Wanneer een restaurant geen producten heeft, wordt de ListView verwijdert
        /// en in plaats daarvan een Label aangemaakt
        /// </summary>
        private void RemoveListViewAndCreateALabel()
        {
            gbProductenRestaurant.Controls.Remove(lvRestaurantProducten);

            gbProductenRestaurant.Controls.Remove(btnRestaurantProductVerwijderen);

            this.Controls.Remove(gbProductenRestaurant);

            Label newLabel = new Label();
            newLabel.Name = "GeenProductenRestaurant";
            newLabel.Font = new Font("Arial", 10);

            newLabel.Location = new Point(38, 100);
            newLabel.Width = 600;
            newLabel.Text = $"Het restaurant {currentRestaurant.Naam} heeft geen producten.";

            this.Controls.Add(newLabel);
        }

        /// <summary>
        /// Product aan het restaurant toevoegen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRestaurantProductToevoegen_Click(object sender, EventArgs e)
        {
            FrmAddProductAanRestaurant addProductAanRestaurant = new FrmAddProductAanRestaurant(currentRestaurant, this);

            addProductAanRestaurant.ShowDialog();
        }

        /// <summary>
        /// Product van het restaurant verwijderen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRestaurantProductVerwijderen_Click(object sender, EventArgs e)
        {
            try
            {
                // Het geselecteerde product ophalen
                RestaurantProduct geselecteerdeProduct = (RestaurantProduct)lvRestaurantProducten.SelectedItems[0].Tag;

                // Melding aan de gebuiker tonen
                DialogResult verwijderdeProduct = MessageBox.Show($"Weet u zeker dat u het product {geselecteerdeProduct.Product.Naam} uit het restaurant {geselecteerdeProduct.Restaurant.Naam} wilt verwijderen?",
                    "Product uit het restaurant verwijderen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (verwijderdeProduct == DialogResult.Yes)
                {
                    RestaurantProductController restaurantProductController = new RestaurantProductController();

                    var affectedRows = restaurantProductController.Delete(currentRestaurant.RestaurantId, geselecteerdeProduct.Productnummer);

                    if (affectedRows == 1)
                    {
                        MessageBox.Show($"Het product {geselecteerdeProduct.Product.Naam} is uit het restaurant {geselecteerdeProduct.Restaurant.Naam} verwijderd.",
                            "Product uit het restaurant verwijderd", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // ListView opnieuw vullen
                        FillListView();
                    }
                    else
                    {
                        MessageBox.Show("Het product kan niet uit het restaurant worden verwijderd!", "Product niet mogelijk uit restaurant te verwijderen",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                ButtonState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Wordt getriggerd als een item in het ListView wordt geselecteerd
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lvRestaurantProducten_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Eén item is geselecteerd
            if (lvRestaurantProducten.SelectedItems.Count > 0)
            {
                ButtonState(true);
            }
            else
            {
                ButtonState(false);
            }
        }

        /// <summary>
        /// Button 'Product uit het restaurant verwijderen' klikbaar of onklikbaar maken afhankelijk wat de status van het formulier is
        /// </summary>
        /// <param name="State">Tue is als een product in de ListView is geselecteerd
        /// False is als er niks is geselecteerd</param>
        private void ButtonState(bool State)
        {
            btnRestaurantProductVerwijderen.Enabled = State;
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
