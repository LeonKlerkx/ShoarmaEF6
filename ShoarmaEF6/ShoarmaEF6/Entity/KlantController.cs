using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoarmaEF6.Entity
{
    class KlantController
    {
        /// <summary>
        /// Voegt een nieuwe klant via het .edmx file aan de database toe
        /// </summary>
        /// <param name="klant">Een nieuwe klant die toegevoegt dient te worden</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Create(Klant klant)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Nieuwe klant aan het .edmx file toevoegen
                    context.Klant.Add(klant);

                    // Klant aan de database toevoegen
                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException createEx)
            {
                throw new Exception($"De klant kan niet worden toegevoegd, {createEx.Message}");
            }
        }


        /// <summary>
        /// Haalt alle klanten via het .edmx file uit de database op
        /// </summary>
        /// <returns>Een List waar alle klanten uit de database inzitten</returns>
        public List<Klant> GetKlants()
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    return context.Klant.Include("Bestelling").ToList();
                }
            }
            catch (ArgumentNullException argNulEx)
            {
                throw new Exception($"De klanten kunnen niet worden opgehaald {argNulEx.Message}");
            }
        }

        /// <summary>
        /// Wijzig het geselecteerde klant via het .edmx file in de database
        /// </summary>
        /// <param name="klant">Het te wijzigde klant</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Update(Klant klant)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Filtert de geselecteerde klant uit de tabel Klant
                    Klant wijzigdeKlant = context.Klant.SingleOrDefault(k => k.Klantnummer == klant.Klantnummer);

                    // Als de klant in de database bestaat
                    if (wijzigdeKlant != null)
                    {
                        // De klant wijzigen met de nieuwe gegevens
                        wijzigdeKlant.Naam = klant.Naam;
                        wijzigdeKlant.Postcode = klant.Postcode;
                        wijzigdeKlant.Woonplaats = klant.Woonplaats;
                        wijzigdeKlant.Emailadres = klant.Emailadres;

                        // De klant in de database wijzigen
                        return context.SaveChanges();
                    }
                    else
                        return 0;
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException updateEx)
            {
                throw new Exception($"De klant kan niet worden gewijzigd, {updateEx.Message}");
            }
        }

        /// <summary>
        /// Verwijdert een klant via het .edmx file uit de database
        /// </summary>
        /// <param name="klantBO">Het te verwijderde klant</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Delete(Klant klantBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Filter in de tabel Klant op de klant die is geselecteerd
                    Klant klant = context.Klant.Where(k => k.Klantnummer == klantBO.Klantnummer).FirstOrDefault();

                    // De klant in het .edmx file verwijderen
                    var verwijderenKlant = context.Klant.Remove(klant);

                    // De klant in de database verwijderen
                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException deleteEx)
            {
                throw new Exception($"De klant kan niet worden verwijderd, {deleteEx.Message}");
            }
        }
    }
}
