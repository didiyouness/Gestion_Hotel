using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_hotel.classe
{
 
public class Client
    {
        public int ClientId { get; set; }

        public string Nom { get; set; }

        public string Prenom { get; set; }

        public string CIN { get; set; }

        public string Telephone { get; set; }

        public string Email { get; set; }

        public string Adresse { get; set; }

        public string Ville { get; set; }

        public string Pays { get; set; }

        public DateTime? DateNaissance { get; set; }

        public DateTime DateCreation { get; set; }
    }

}
