using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoarmaEF6.Entity
{
    class ProductController
    {
        /// <summary>
        /// Voegt een nieuwe product via het .edmx file aan de database toe
        /// </summary>
        /// <param name="product">Een nieuwe product die toegevoegt dient te worden</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Create(Product product)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Nieuwe product aan het .edmx file toevoegen
                    context.Product.Add(product);

                    // Record aan de database toevoegen
                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                throw new Exception($"Het product kan niet worden toegevoegd, {ex.Message}");
            }
        }

        /// <summary>
        /// Haalt alle producten via het .edmx file uit de database op
        /// </summary>
        /// <returns>Een List waar alle producten met het restaurant uit de database inzitten</returns>
        public List<Product> GetProducts()
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Het restaurant en de bestelling aan het product toevoegen
                    return context.Product.Include("Restaurant").Include("BestellingProduct").ToList();
                }
            }
            catch (ArgumentException ex)
            {
                throw new Exception($"De producten kunnen niet worden opgehaald {ex.Message}");
            }
        }

        /// <summary>
        /// Wijzigt het geselecteerde product via het .edmx file in de database
        /// </summary>
        /// <param name="productBO">Het te wijzigen product</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Update(Product productBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Haalt de geselecteerde product uit de database
                    Product geselecteerdeProduct = context.Product.SingleOrDefault(product => product.Productnummer == productBO.Productnummer);

                    // Als het product in de database bestaat
                    if (geselecteerdeProduct != null)
                    {
                        // Het product wijzigen naar de nieuwe productgegevens
                        geselecteerdeProduct.Naam = productBO.Naam;
                        geselecteerdeProduct.Prijs = productBO.Prijs;
                        geselecteerdeProduct.Omschrijving = productBO.Omschrijving;
                        geselecteerdeProduct.Voorraad = productBO.Voorraad;

                        // Het product in de database wijzigen
                        return context.SaveChanges();
                    }
                    else
                        return 0;
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException updateEx)
            {
                throw new Exception($"Het product kan niet worden gewijzigd, {updateEx.Message}");
            }
        }

        /// <summary>
        /// Verwijdert een product via het .edmx file uit de database
        /// </summary>
        /// <param name="productBO">Het te verwijderde product</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Delete(Product productBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Filter in de tabel Product op het product die is geselecteerd
                    Product product = context.Product.Where(p => p.Productnummer == productBO.Productnummer).FirstOrDefault();

                    // Het product uit het .edmx file verwijderen
                    var verwijderdeProduct = context.Product.Remove(product);

                    // Het product in de database verwijderen
                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException deleteEx)
            {
                throw new Exception($"Het product kan niet worden verwijderd, {deleteEx.Message}");
            }
        }
    }
}
