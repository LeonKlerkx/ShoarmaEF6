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
    public partial class FrmProductEdit : Form
    {
        #region ProductBO variabelen declareren
        private string productnaam;
        private string productomschrijving;
        #endregion

        // ProductBO Object
        private Product currentProduct;

        // Form product overview
        private FrmOverviewProduct currentProductOverview;

        // Domaincontroller product instantie aanmaken
        private ProductController productController = new ProductController();

        public FrmProductEdit(Product product, FrmOverviewProduct overviewProductForm)
        {
            InitializeComponent();

            currentProduct = product;
            currentProductOverview = overviewProductForm;

            // Product toevoegen
            if (currentProduct.Productnummer == 0)
            {
                this.Text = "Product toevoegen";
                lblTitle.Text = "Product toevoegen";
            }
            // Product wijzigen
            else
            {
                this.Text = "Product wijzigen";
                lblTitle.Text = "Product wijzigen";

                txtProductNaam.Text = currentProduct.Naam;
                nudProductPrijs.Value = currentProduct.Prijs;
                txtProductOmschrijving.Text = currentProduct.Omschrijving;
                nudProductVoorraad.Value = currentProduct.Voorraad;

                // UNIQUE kolommen met de geselecteerde waardes vullen
                productnaam = currentProduct.Naam;
                productomschrijving = currentProduct.Omschrijving;
            }
        }

        /// <summary>
        /// Product opslaan
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpslaan_Click(object sender, EventArgs e)
        {
            // Als alle velden zijn ingevuld
            if (txtProductNaam.Text != string.Empty && txtProductOmschrijving.Text != string.Empty)
            {
                try
                {
                    // Product toevoegen
                    if (currentProduct.Productnummer == 0)
                    {
                        // ProductBO Object vullen
                        VullenProductBO();

                        // Product mag worden aangemaakt in de database
                        if (GetProducts(false).Count != 0)
                        {
                            int affectedRows = productController.Create(currentProduct);

                            // Product aan de database toegevoegd
                            if (affectedRows == 1)
                            {
                                MessageBox.Show("Het product is succesvol aangemaakt. Dit scherm wordt nu afgesloten.");

                                this.Close();

                                // ListView opnieuw vullen met het toegevoegde product
                                currentProductOverview.FillListView();
                            }
                        }
                    }
                    // Product wijzigen
                    else
                    {
                        // ProductBO Object vullen
                        VullenProductBO();

                        // Product mag worden aangemaakt in de database
                        if (GetProducts(true).Count != 0)
                        {
                            int affectedRows = productController.Update(currentProduct);

                            // Het product is in de database gewijzigd
                            if (affectedRows == 1)
                            {
                                MessageBox.Show("Het product is succesvol gewijzigd. Dit scherm wordt nu afgesloten.");

                                this.Close();

                                // ListView opnieuw vullen met het gewijzigde product
                                currentProductOverview.FillListView();
                            }
                            // Het product kan niet worden gewijzigd
                            else
                            {
                                MessageBox.Show("Het product kan niet worden gewijzigd omdat alle ingevulde gegevens hetzelfde zijn gebleven.", "Oorspronkelijke productgegevens nog een keer wijzigen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        /// Haalt alle Producten via de .edmx file uit de database op
        /// en controleert of de ingevulde informatie opgeslagen mag worden
        /// </summary>
        /// <returns></returns>
        private List<Product> GetProducts(bool update = false)
        {
            try
            {
                // Haalt alle producten uit de database op
                List<Product> getAllProducts = productController.GetProducts();

                // Filter de producten met dezelfde naam uit de List getAllProducts
                var productNaam = getAllProducts.Where(naam => naam.Naam.Trim().ToLower() == currentProduct.Naam.Trim().ToLower()).ToList();

                // Melding aan de gebruiker tonen als de productnaam al in de database bestaat
                // (bij het wijzigen van het product wordt de productnaam genegeerd)
                if ((!update && productNaam.Count > 0) || (update && productNaam.Count == 1 && txtProductNaam.Text.Trim().ToLower() != productnaam.Trim().ToLower()))
                {
                    MessageBox.Show($"Productnaam {currentProduct.Naam} bestaat al! Vul een andere naam in.", "Bestaande productsnaam", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<Product>();
                }

                // Filter de producten met dezelfde omschrijving uit de List getAllProducts
                var productOmschrijving = getAllProducts.Where(omschrijving => omschrijving.Omschrijving.Trim().ToLower() == currentProduct.Omschrijving.Trim().ToLower()).ToList();

                // Melding aan de gebruiker tonen als de productomschrijving al in de database bestaat
                if ((!update && productOmschrijving.Count > 0) || (update && productOmschrijving.Count == 1 && txtProductOmschrijving.Text.Trim().ToLower() != productomschrijving.Trim().ToLower()))
                {
                    MessageBox.Show($"Productomschrijving {currentProduct.Omschrijving} bestaat al! Vul een andere omschrijving in.", "Bestaande productsomschrijving", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return new List<Product>();
                }

                return getAllProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return new List<Product>();
            }
        }

        /// <summary>
        /// Vult het ProductBO Object met de ingevulde waardes
        /// </summary>
        private void VullenProductBO()
        {
            currentProduct.Naam = txtProductNaam.Text;

            //decimal prijs;
            bool isPrijsIngevuld = decimal.TryParse(nudProductPrijs.Text, out decimal prijs);

            if (isPrijsIngevuld)
                currentProduct.Prijs = prijs;
            else
                throw new Exception("Het ingevulde prijs is geen bedrag! Vul een juiste prijs in.");

            currentProduct.Omschrijving = txtProductOmschrijving.Text;
            currentProduct.Voorraad = Convert.ToInt16(nudProductVoorraad.Text);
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
