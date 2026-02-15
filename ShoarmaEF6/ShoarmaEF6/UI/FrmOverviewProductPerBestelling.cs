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
    public partial class FrmOverviewProductPerBestelling : Form
    {
        private BestellingProductController bestellingProductController = new BestellingProductController();

        private Bestelling currentBestelling;

        public FrmOverviewProductPerBestelling(Bestelling bestelling)
        {
            InitializeComponent();

            currentBestelling = bestelling;

            lblTitle.Text = $"Alle producten uit de bestelling {currentBestelling.BestellingProduct} van {currentBestelling.Klant}.";

            bool isProductBestelling = false;
            if (currentBestelling.BestellingProduct.Count > 0)
                isProductBestelling = true;

            FillColumnsListView(isProductBestelling);

            FillListView(isProductBestelling);
        }

        /// <summary>
        /// Maakt kolommen in de ListView aan
        /// </summary>
        /// <param name="isProductBestelling"></param>
        private void FillColumnsListView(bool isProductBestelling)
        {
            if (isProductBestelling)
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
        /// Vult de ListView met alle producten van de geselecteerde bestelling vanuit de koppeltabel
        /// </summary>
        /// <param name="isProductBestelling">Heeft de geselecteerde bestelling producten?</param>
        private void FillListView(bool isProductBestelling)
        {
            // De bestelling heeft producten
            if (isProductBestelling)
            {
                try
                {
                    lvRestaurantProducten.Items.Clear();

                    // Haalt alle producten van de geselecteerde bestelling uit de database op (uit de koppeltabel BestellingProduct)
                    //List<BestellingProduct> bestellingProductList = bestellingProductController.GetProductsByBestelling(currentBestelling.Bestellingsnummer);

                    //foreach (BestellingProduct bestellingProduct in bestellingProductList)
                    //{
                    //    ListViewItem item = new ListViewItem(bestellingProduct.Product.Naam);
                    //    item.SubItems.Add(bestellingProduct.Product.Omschrijving);

                    //    item.Tag = bestellingProduct;

                    //    lvRestaurantProducten.Items.Add(item);
                    //}
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            // De bestelling heeft geen producten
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
            // Verwijdert de groupbox met alles erin (ListView, Buttons)
            this.Controls.Remove(gbProductenBestelling);

            // Maakt een nieuwe label aan en positioneer deze
            Label newLabel = new Label();
            newLabel.Name = "lblGeenProductenInBestelling";
            newLabel.Font = new Font("Arial", 10);

            newLabel.Location = new Point(38, 100);
            newLabel.Width = 600;
            newLabel.Text = $"De bestellingsnummer {currentBestelling.Bestellingsnummer} van klant {currentBestelling.Klant} heeft geen producten.";

            // Label aan het formulier toevoegen
            this.Controls.Add(newLabel);
        }
    }
}
