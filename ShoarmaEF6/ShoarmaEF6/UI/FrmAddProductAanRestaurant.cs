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
    public partial class FrmAddProductAanRestaurant : Form
    {
        // Slaat het geselecteerde restaurant op
        private Restaurant currentRestaurant;

        // Slaat het scherm overzicht product per restaurant op
        private FrmOverviewProductPerRestaurant currentOverviewProductPerRestaurantForm;

        // Domain voor de producten
        private ProductController productController = new ProductController();

        // Domain voor de restaurantproducten
        private RestaurantProductController restaurantProductController = new RestaurantProductController();

        public FrmAddProductAanRestaurant(Restaurant restaurant, FrmOverviewProductPerRestaurant overviewProductPerRestaurantForm)
        {
            InitializeComponent();

            currentRestaurant = restaurant;
            currentOverviewProductPerRestaurantForm = overviewProductPerRestaurantForm;

            // Het naam van de geselecteerde restaurant in de label zetten
            lblRestaurantsnaam.Text = currentRestaurant.Naam;

            // Alle producten uit de database in de combobox zetten
            FillComboboxProduct();
        }
        
        /// <summary>
        /// Vult de combobox producten met alle producten uit de database
        /// </summary>
        private void FillComboboxProduct()
        {
            // Haalt alle producten via Entity uit de database op
            List<Product> productList = productController.GetProducts();

            foreach (Product product in productList)
            {
                // Voegt de productnaam aan de combobox toe
               // cbProducten.Items.Add(product.Naam);
                cbProducten.Items.Add(product);
            }
        }

        /// <summary>
        /// Slaat het product aan het restaurant op
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpslaan_Click(object sender, EventArgs e)
        {
            CheckProductInRestaurant();
        }

        /// <summary>
        /// Controleert of het geselecteerde product al in het restaurant bestaat
        /// </summary>
        /// <returns>True is als het product al in het restaurant bestaat
        /// False is als het product aan het restaurant toegevoegd kan worden</returns>
        private void CheckProductInRestaurant()
        {
           // bool bestaatProduct = false;

            try
            {
                // Haalt alle producten van het geselecteerde restaurant op
                List<RestaurantProduct> restaurantProductenList = restaurantProductController.GetRestaurantByProduct(currentRestaurant.RestaurantId);

                // Filter het geselecteerde product uit de combobox uit de List restaurantProductList
                var filterGeselecteerdeProductUitList = restaurantProductenList.Where(r => r.Product.Naam == cbProducten.SelectedItem.ToString()).ToList();

                // Als de List leeg is, het product aan het restaurant toevoegen
                if (filterGeselecteerdeProductUitList.Count == 0)
                {                                                                                       // werkt niet!! combobox moet een heel BO hebben
                    int affectedRows = restaurantProductController.Create(currentRestaurant, (Product)cbProducten.SelectedItem);

                    if (affectedRows == 1)
                    {
                        MessageBox.Show($"Het product is aan het restaurant toegevoegd! Het scherm wordt afgesloten.", "Product toegevoegd", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        currentOverviewProductPerRestaurantForm.FillListView();

                        this.Close();
                    }
                }
                // Het product bestaat in het restaurant al. Melding aan de gebruiker tonen
                else
                {
                    MessageBox.Show($"Het product {cbProducten.Text} bestaat al in het restaurant {currentRestaurant.Naam}! Voeg een ander product toe.",
                                    "Product bestaat al in het restaurant", MessageBoxButtons.OK, MessageBoxIcon.Error); ;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
