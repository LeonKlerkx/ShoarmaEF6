using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoarmaEF6.Entity
{
    class BestellingController
    {
        /// <summary>
        /// Voegt een nieuwe bestelling via het .edmx file aan de database toe
        /// </summary>
        /// <param name="bestellingBO">Een nieuwe bestelling die toegevoegt dient te worden</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Create(Bestelling bestellingBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Nieuwe bestelling aan het .edmx file toevoegen
                    context.Bestelling.Add(bestellingBO);

                    // Record aan de database toevoegen
                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException createEx)
            {
                throw new Exception($"De bestelling kan niet worden toegevoegd, {createEx.Message}");
            }
        }

        /// <summary>
        /// Haalt alle bestellingen via het .edmx file uit de database op
        /// </summary>
        /// <returns>Een List waar alle bestellingen uit de database inzitten</returns>
        public List<Bestelling> GetBestellingen()
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    return context.Bestelling.Include("Klant").Include("BestellingProduct").ToList();
                }
            }
            catch (ArgumentException argEx)
            {
                throw new Exception($"De bestellingen kunnen niet worden opgehaald {argEx.Message}");
            }
        }

        /// <summary>
        /// Wijzigt de geselecteerde bestelling via het .edmx file in de database
        /// </summary>
        /// <param name="bestellingBO">De te wijzigen bestelling</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Update(Bestelling bestellingBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Haalt de geselecteerde bestelling uit de database
                    Bestelling geselecteerdeBestelling = context.Bestelling.Include("BestellingProduct").SingleOrDefault(bestelling => bestelling.Bestellingsnummer == bestellingBO.Bestellingsnummer);

                    // Betaalstatus trimmen (achter PIN staan een aantal spaties)
                    geselecteerdeBestelling.Betaalstatus = geselecteerdeBestelling.Betaalstatus.Trim();

                    // Als de bestelling niet is gewijzigd
                    // (De hele entitie kan niet worden vergeleken met de andere Entitie. Dan krijg je een false: (geselecteerdeBestelling == bestellingBO))
                    if (geselecteerdeBestelling.Klantnummer == bestellingBO.Klantnummer
                       && geselecteerdeBestelling.Betaalstatus == bestellingBO.Betaalstatus
                       && geselecteerdeBestelling.IsBezorgd == bestellingBO.IsBezorgd
                       && geselecteerdeBestelling.BezorgPostcode == bestellingBO.BezorgPostcode
                       && geselecteerdeBestelling.BezorgHuisnummer == bestellingBO.BezorgHuisnummer
                       && geselecteerdeBestelling.BezorgWoonplaats == bestellingBO.BezorgWoonplaats
                       && geselecteerdeBestelling.IsAfgerond == bestellingBO.IsAfgerond)
                    {
                        return 0;
                    }

                    // Als de bestelling in de database bestaat
                    else if (geselecteerdeBestelling != null)
                    {
                        // De bestelling wijzigen naar de nieuwe bestellingsgegevens
                   //     geselecteerdeBestelling.Klant = bestellingBO.Klant;
                        geselecteerdeBestelling.Klantnummer = bestellingBO.Klantnummer;
                        geselecteerdeBestelling.Betaalstatus = bestellingBO.Betaalstatus;
                        geselecteerdeBestelling.IsBezorgd = bestellingBO.IsBezorgd;
                        geselecteerdeBestelling.BezorgPostcode = bestellingBO.BezorgPostcode;
                        geselecteerdeBestelling.BezorgHuisnummer = bestellingBO.BezorgHuisnummer;
                        geselecteerdeBestelling.BezorgWoonplaats = bestellingBO.BezorgWoonplaats;
                        geselecteerdeBestelling.IsAfgerond = bestellingBO.IsAfgerond;

                        // De bestelling in de database wijzigen
                        return context.SaveChanges();
                    }
                    else
                        return 0;
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException updateEx)
            {
                throw new Exception($"De bestelling kan niet worden gewijzigd, {updateEx.Message}");
            }
        }

        /// <summary>
        /// Verwijdert een bestelling via het .edmx file uit de database
        /// </summary>
        /// <param name="bestellingBO">Het te verwijderde product</param>
        /// <returns>Het aantal affected rows in de database</returns>
        public int Delete(Bestelling bestellingBO)
        {
            try
            {
                using (var context = new ShoarmaDatabaseEntities())
                {
                    // Filter in de tabel Bestelling de geselecteerde bestelling
                    var bestelling = context.Bestelling.Where(b => b.Bestellingsnummer == bestellingBO.Bestellingsnummer).FirstOrDefault();

                    // De bestelling uit het .edmx file verwijderen
                    context.Bestelling.Remove(bestelling);

                    // De bestelling in de database verwijderen
                    return context.SaveChanges();
                }
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException deleteEx)
            {
                throw new Exception($"De bestelling kan niet worden verwijderd, {deleteEx.Message}");
            }
        }
    }
}
