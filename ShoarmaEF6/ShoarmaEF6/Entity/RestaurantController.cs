using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoarmaEF6.Entity; // Entity classes bereikbaar.

/// <summary>
/// Hierin worden de CRUD acties uit de Entity Context gehaald.
/// In de code van de formulieren worden de ...Controller aangeroepen.
/// Doordat de ...Controller wordt aangeroepen, worden de gegevens toegevoegd, uitgelezen, gewijzigd en worden verwijderd.
/// </summary>

namespace ShoarmaEF6.Entity
{
    public class RestaurantController
    {
        /// <summary>
        /// Voegt een nieuwe restaurant via het .edmx file aan de database toe
        /// </summary>
        /// <param name="restaurantBO">Een nieuwe restaurant die toegevoegt dient te worden</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Create(Restaurant restaurantBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    var restaurant = new Restaurant();
                    restaurant.Naam = restaurantBO.Naam;
                    restaurant.Adres = restaurantBO.Adres;
                    restaurant.Openingstijd = restaurantBO.Openingstijd;
                    restaurant.Emailadres = restaurantBO.Emailadres;

                    // Nieuwe restaurant aan het .edmx file toevoegen
                    context.Restaurant.Add(restaurant);

                    // Record aan de database toevoegen
                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                throw new Exception($"Het restaurant kan niet worden toegevoegd, {ex.Message}");
            }
        }

        /// <summary>
        /// Haalt alle restaurenten via het .edmx file uit de database op
        /// </summary>
        /// <returns>Een List waar alle restauranten uit de database inzitten</returns>
        public List<Restaurant> GetRestaurants()
        {
            try
            {
                // Aanroepen van de .edmx bestand waardoor je gegevens aan een Entity kunt
                // toevoegen, uitlezen, wijzigen en verwijderen
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Uitlezen van alle restauranten uit de database

                    // Met de .Include() method geef je de tabel(len) waarvan in de Entity Restaurant een FK zit, mee
                    // In dit geval zit in de Restaurant.cs bestand een property Product. Met de Include vul je deze property.
                    // Als je aan een FK géén .Include(), dus geen tabel meegeeft, kan Entity dit niet lezen en krijg je tijdens het debuggen een exception te zien
                    // Als je een include nodig heb, herken je aan of de DbSet een ICollection heeft. Als de DbSet dit heeft, moet er een include naar een andere tabel worden gemaakt
                    return context.Restaurant.Include("Product").ToList();
                }
            }
            catch (ArgumentException ex)
            {
                throw new Exception($"De restauranten kunnen niet worden opgehaalt, {ex.Message}");
            }
        }

        /// <summary>
        /// Wijzig het geselecteerde restaurant via het .edmx file in de database
        /// </summary>
        /// <param name="restaurantBO">Het te wijzigen restaurant</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Update(Restaurant restaurantBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Filtert het geselecteerde restaurant uit de tabel Restaurant
                    var result = context.Restaurant.SingleOrDefault(restaurant => restaurant.RestaurantId == restaurantBO.RestaurantId);

                    // Als het restaurant in de database bestaat
                    if (result != null)
                    {
                        // Het restaurant wijzigen met de nieuwe gegevens
                        result.Naam = restaurantBO.Naam;
                        result.Adres = restaurantBO.Adres;
                        result.Openingstijd = restaurantBO.Openingstijd;
                        result.Emailadres = restaurantBO.Emailadres;

                        // Restaurant in de database opslaan
                        return context.SaveChanges();
                    }
                    else
                        return 0;
                }
            }
            catch (ArgumentNullException ex)
            {
                throw new Exception($"Het restaurant kan niet worden gewijzigd, {ex.Message}");
            }
        }

        /// <summary>
        /// Verwijdert een restaurant via het .edmx file uit de database
        /// </summary>
        /// <param name="restaurantBO">Het te verwijderde restaurant</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Delete(Restaurant restaurantBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Filter in de Restaurant tabel op het restaurant die is geselecteerd
                    var restaurant = context.Restaurant.Where(r => r.Naam == restaurantBO.Naam).FirstOrDefault();

                    // Restaurant in het .edmx file verwijderen
                    var verwijderenRestaurant = context.Restaurant.Remove(restaurant);

                    // Restaurant in de database verwijderen
                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                throw new Exception($"Het restaurant kan niet worden verwijderd, {ex.Message}");
            }
        }
    }
}
