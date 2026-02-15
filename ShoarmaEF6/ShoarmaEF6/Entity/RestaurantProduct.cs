using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoarmaEF6.Entity
{
    class RestaurantProduct
    {
        public int RestaurantID;
        public int Productnummer;

        public Restaurant Restaurant;
        public Product Product;
    }
}
