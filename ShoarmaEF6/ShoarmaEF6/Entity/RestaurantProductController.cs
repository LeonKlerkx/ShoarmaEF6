using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoarmaEF6.Entity;

namespace ShoarmaEF6.Entity
{
    class RestaurantProductController
    {

        /// <summary>
        /// Voegt een nieuwe product aan het restaurant toe (in de koppeltabel RestaurantProduct)
        /// </summary>
        /// <param name="restaurant">Het restaurant waar het product aan toegevoegd moet worden</param>
        /// <param name="product">Het toegevoegde product</param>
        /// <returns>Het aantal affectedRows in de database</returns>
        public int Create(Restaurant restaurant, Product product)
        {
            try
            {
                // Op de onderstaande webpagina heb ik gevonden hoe je een insert in een
                // koppeltabel moet maken.
                // Onder het kopje 'Insert' het tweede voorbeeld. Begint bij 'Second case,...'
                // In beide tabellen moet je drie stappen uitvoeren.
                // https://www.codeproject.com/Tips/893609/CRUD-Many-to-Many-Entity-Framework

                using (var context = new ShoarmaDatabaseEntities())
                {
                    Restaurant restaurantBO = new Restaurant();
                    restaurantBO.RestaurantId = restaurant.RestaurantId;

                    context.Restaurant.Add(restaurantBO);
                    context.Restaurant.Attach(restaurantBO);

                    Product productBO = new Product();
                    productBO.Productnummer = product.Productnummer;

                    context.Product.Add(productBO);
                    context.Product.Attach(productBO);

                    restaurantBO.Product.Add(productBO);

                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                throw new Exception($"Het product kan niet aan het restaurant worden toegevoegd {ex.Message}");
            }
        }

        /// <summary>
        /// Haalt alle producten van het geselecteerde restaurant op
        /// </summary>
        /// <param name="restaurantID">Het ID van het geselecteerde restaurant</param>
        /// <returns>Alle producten van het geselecteerde restaurant</returns>
        public List<RestaurantProduct> GetRestaurantByProduct(int restaurantID)
        {
            using (var context = new ShoarmaDatabaseEntities())
            {
                var result = (
                // Restaurant Entity
                from a in context.Restaurant
                // Product Entity
                from b in a.Product
                // Producten aan het restaurant koppelen (koppeltabel)
                join c in context.Product on b.Productnummer equals c.Productnummer
                // Where uitvoeren (welke producten voor welke restaurant wil ik zien?)
                where a.RestaurantId == restaurantID
                // SELECT query opbouwen
                select new RestaurantProduct
                {
                    // Productnummer en restaurantId laten tonen
                    Productnummer = c.Productnummer,
                    RestaurantID = a.RestaurantId,

                    // Eén restaurant per record laten zien
                    Restaurant = c.Restaurant.Where(rest => rest.RestaurantId == a.RestaurantId).FirstOrDefault(),

                    // Eén product per record laten zien
                    Product = a.Product.Where(prod => prod.Productnummer == b.Productnummer).FirstOrDefault(),
                }).ToList();

                return result;
            }
        }

        /// <summary>
        /// Verwijdert een product uit het restaurant
        /// </summary>
        /// <param name="restaurantID">Het ID van het restaurant</param>
        /// <param name="productNummer">Het nummer van het product</param>
        /// <returns>Het aantal affectedRows in de database</returns>
        public int Delete(int restaurantID, int productNummer)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Haalt het restaurant waaruit je het product wilt verwijderen op
                    var restaurantBO = context.Restaurant.FirstOrDefault(r => r.RestaurantId == restaurantID);

                    // Haalt het product die je uit het restaurant wilt verwijderen op
                    var productBO = context.Product.FirstOrDefault(p => p.Productnummer == productNummer);

                    // Het product uit het restaurant verwijderen
                    restaurantBO.Product.Remove(productBO);

                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException entityEx)
            {
                throw new Exception($"Het product kan niet uit het restaurant verwijderd worden: {entityEx.Message}");
            }
        }
    }
}
