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
using ShoarmaEF6.UI;

namespace ShoarmaEF6
{
    public partial class FrmMainWindow : Form
    {
        public FrmMainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Applicatie afsluiten
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void afsluitenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult afsluiten = MessageBox.Show("Weet u zeker dat u de applicatie wilt afsluiten?", "Applicatie afsluiten", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (afsluiten == DialogResult.Yes)
                Application.Exit();
        }

        /// <summary>
        /// Formulier restaurant overzicht openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void overzichtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool foundForm = false;
            // Doorloopt alle formulieren in de MDI-parent zitten
            foreach (Form form in this.MdiChildren)
            {
                // Als form de FrmOverviewRestaurant is 
                if (form.GetType() == typeof(FrmOverviewRestaurant))
                {
                    // De form in de MDI-container tonen
                    form.WindowState = FormWindowState.Normal;
                    foundForm = true;
                }
            }

            // Is het aangevraagde formulier nog niet geopend? Open deze dan
            if (foundForm == false)
            {
                // Maak een nieuwe instantie aan
                FrmOverviewRestaurant overzichtRestaurantForm = new FrmOverviewRestaurant();
                // Zorg dat de FrmOverviewRestaurant in FrmMainWindow komt (MDI container)
                overzichtRestaurantForm.MdiParent = this;
                // Form tonen
                overzichtRestaurantForm.Show();
            }
        }

        /// <summary>
        /// Formulier restaurant toevoegen openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toevoegenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool foundForm = false;
            // Doorloopt alle formulieren in de MDI-parent zitten
            foreach (Form form in this.MdiChildren)
            {
                // Als form de FrmRestaurantEdit is 
                if (form.GetType() == typeof(FrmRestaurantEdit))
                {
                    // De form in de MDI-container tonen
                    form.WindowState = FormWindowState.Normal;
                    foundForm = true;
                }
            }

            // Is het aangevraagde formulier nog niet geopend? Open deze dan
            if (foundForm == false)
            {
                Restaurant restaurant = new Restaurant();
                FrmOverviewRestaurant frmOverviewRestaurant = new FrmOverviewRestaurant();
                // Maak een nieuwe instantie aan
                FrmRestaurantEdit restaurantToevoegenForm = new FrmRestaurantEdit(restaurant, frmOverviewRestaurant);
                // Zorg dat de FrmRestaurantEdit in FrmMainWindow komt (MDI container)
                restaurantToevoegenForm.MdiParent = this;
                // Form tonen
                restaurantToevoegenForm.Show();
            }
        }

        /// <summary>
        /// Toevoegen nieuwe item (Klant) aan de database via EF
        /// </summary>
        private void ToevoegenNieuwItemMetEF()
        {
            using (var context = new ShoarmaDatabaseEntities())
            {
                var klant = new Klant();
                klant.Naam = "Entity Framework 6";
                klant.Postcode = "450G2";
                klant.Woonplaats = "Vlijmen";
                klant.Emailadres = "noreply@entityframework6.nl";

                // Nieuwe klant aan de database toevoegen
                context.Klant.Add(klant);

                // Record aan de database toevoegen
                context.SaveChanges();
            }

        }

        /// <summary>
        /// Formulier Product overzicht openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void overzichtToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            bool foundForm = false;
            // Doorloopt alle formulieren in de MDI-parent zitten
            foreach (Form form in this.MdiChildren)
            {
                // Als form de overzichtProductForm is 
                if (form.GetType() == typeof(FrmOverviewProduct))
                {
                    // De form in de MDI-container tonen
                    form.WindowState = FormWindowState.Normal;
                    foundForm = true;
                }
            }

            // Is het aangevraagde formulier nog niet geopend? Open deze dan
            if (foundForm == false)
            {
                // Maak een nieuwe instantie aan
                FrmOverviewProduct overzichtProductForm = new FrmOverviewProduct();
                // Zorg dat de FrmOverviewProduct in FrmMainWindow komt (MDI container)
                overzichtProductForm.MdiParent = this;
                // Form tonen
                overzichtProductForm.Show();
            }
        }

        /// <summary>
        /// Formulier Product toevoegen openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toevoegenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            bool foundForm = false;
            // Doorloopt alle formulieren in de MDI-parent zitten
            foreach (Form form in this.MdiChildren)
            {
                // Als form de frmPersonAdd is 
                if (form.GetType() == typeof(FrmProductEdit))
                {
                    // De form in de MDI-container tonen
                    form.WindowState = FormWindowState.Normal;
                    foundForm = true;
                }
            }

            // Is het aangevraagde formulier nog niet geopend? Open deze dan
            if (foundForm == false)
            {
                Product product = new Product();
                FrmOverviewProduct overviewProduct = new FrmOverviewProduct();
                // Maak een nieuwe instantie aan
                FrmProductEdit productToevoegenForm = new FrmProductEdit(product, overviewProduct);
                // Zorg dat de FrmProductEdit in FrmMainWindow komt (MDI container)
                productToevoegenForm.MdiParent = this;
                // Form tonen
                productToevoegenForm.Show();
            }
        }

        /// <summary>
        /// Formulier Bestelling overzicht openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void overzichtToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            bool foundForm = false;
            // Doorloopt alle formulieren in de MDI-parent zitten
            foreach (Form form in this.MdiChildren)
            {
                // Als form de FrmOverviewBestelling is 
                if (form.GetType() == typeof(FrmOverviewBestelling))
                {
                    // De form in de MDI-container tonen
                    form.WindowState = FormWindowState.Normal;
                    foundForm = true;
                }
            }

            // Is het aangevraagde formulier nog niet geopend? Open deze dan
            if (foundForm == false)
            {
                // Maak een nieuwe instantie aan
                FrmOverviewBestelling overzichtBestellingForm = new FrmOverviewBestelling();
                // Zorg dat de FrmOverviewBestelling in FrmMainWindow komt (MDI container)
                overzichtBestellingForm.MdiParent = this;
                // Form tonen
                overzichtBestellingForm.Show();
            }
        }

        /// <summary>
        /// Formulier Bestelling toevoegen openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toevoegenToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            bool foundForm = false;
            // Doorloopt alle formulieren in de MDI-parent zitten
            foreach (Form form in this.MdiChildren)
            {
                // Als form de frmPersonAdd is 
                if (form.GetType() == typeof(FrmBestellingEdit))
                {
                    // De form in de MDI-container tonen
                    form.WindowState = FormWindowState.Normal;
                    foundForm = true;
                }
            }

            // Is het aangevraagde formulier nog niet geopend? Open deze dan
            if (foundForm == false)
            {
                Bestelling bestelling = new Bestelling();
                FrmOverviewBestelling overviewBestelling = new FrmOverviewBestelling();

                // Maak een nieuwe instantie aan
                FrmBestellingEdit bestellingToevoegenForm = new FrmBestellingEdit(bestelling, overviewBestelling);
                // Zorg dat de FrmBestellingEdit in FrmMainWindow komt (MDI container)
                bestellingToevoegenForm.MdiParent = this;
                // Form tonen
                bestellingToevoegenForm.Show();
            }
        }

        /// <summary>
        /// Formulier Klant overzicht openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void overzichtToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            bool foundForm = false;
            // Doorloopt alle formulieren in de MDI-parent zitten
            foreach (Form form in this.MdiChildren)
            {
                // Als form de frmPersonAdd is 
                if (form.GetType() == typeof(FrmOverviewKlant))
                {
                    // De form in de MDI-container tonen
                    form.WindowState = FormWindowState.Normal;
                    foundForm = true;
                }
            }

            // Is het aangevraagde formulier nog niet geopend? Open deze dan
            if (foundForm == false)
            {
                // Maak een nieuwe instantie aan
                FrmOverviewKlant overzichtKlantForm = new FrmOverviewKlant();
                // Zorg dat de FrmOverviewKlant in FrmMainWindow komt (MDI container)
                overzichtKlantForm.MdiParent = this;
                // Form tonen
                overzichtKlantForm.Show();
            }
        }

        /// <summary>
        /// Formulier Klant toevoegen openen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toevoegenToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            bool foundForm = false;
            // Doorloopt alle formulieren in de MDI-parent zitten
            foreach (Form form in this.MdiChildren)
            {
                // Als form de frmPersonAdd is 
                if (form.GetType() == typeof(FrmKlantEdit))
                {
                    // De form in de MDI-container tonen
                    form.WindowState = FormWindowState.Normal;
                    foundForm = true;
                }
            }

            // Is het aangevraagde formulier nog niet geopend? Open deze dan
            if (foundForm == false)
            {
                Klant klant = new Klant();
                FrmOverviewKlant overviewKlant = new FrmOverviewKlant();

                // Maak een nieuwe instantie aan
                FrmKlantEdit klantToevoegenForm = new FrmKlantEdit(klant, overviewKlant);
                // Zorg dat de FrmKlantEdit in FrmMainWindow komt (MDI container)
                klantToevoegenForm.MdiParent = this;
                // Form tonen
                klantToevoegenForm.Show();
            }
        }
    }
}
