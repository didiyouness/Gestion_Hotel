
using gestion_hotel.classe;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace GestionClients.Classes
{
    public class ClientDAO
    {
        private database cn = new database();

        // ====================================
        // 1. AJOUTER
        // ====================================
        public int Ajouter(Client c)
        {
            string sql = @"
                INSERT INTO clients
                (nom, prenom, cin, telephone, email,
                 adresse, ville, pays, date_naissance)
                VALUES
                (@nom, @prenom, @cin, @telephone, @email,
                 @adresse, @ville, @pays, @date_naissance)";

            return cn.Executer(sql,
                new MySqlParameter("@nom", c.Nom),
                new MySqlParameter("@prenom", c.Prenom),
                new MySqlParameter("@cin", (object)c.CIN ?? DBNull.Value),
                new MySqlParameter("@telephone", c.Telephone),
                new MySqlParameter("@email", (object)c.Email ?? DBNull.Value),
                new MySqlParameter("@adresse", (object)c.Adresse ?? DBNull.Value),
                new MySqlParameter("@ville", (object)c.Ville ?? DBNull.Value),
                new MySqlParameter("@pays", (object)c.Pays ?? DBNull.Value),
                new MySqlParameter("@date_naissance",
                    (object)c.DateNaissance ?? DBNull.Value)
            );
        }

        // ====================================
        // 2. AFFICHER TOUS
        // ====================================
        public DataTable Afficher()
        {
            string sql = @"
                SELECT * FROM clients
                ORDER BY client_id DESC";

            return cn.GetData(sql);
        }

        // ====================================
        // 3. RECHERCHER PAR ID
        // ====================================
        public DataTable RechercherParId(int id)
        {
            string sql = @"
                SELECT * FROM clients
                WHERE client_id = @id";

            return cn.GetData(sql,
                new MySqlParameter("@id", id));
        }

        // ====================================
        // 4. RECHERCHER PAR NOM / PRENOM / CIN
        // ====================================
        public DataTable Rechercher(string valeur)
        {
            string sql = @"
                SELECT * FROM clients
                WHERE nom LIKE @valeur
                OR prenom LIKE @valeur
                OR cin LIKE @valeur
                OR telephone LIKE @valeur
                ORDER BY client_id DESC";

            return cn.GetData(sql,
                new MySqlParameter("@valeur", "%" + valeur + "%"));
        }

        // ====================================
        // 5. MODIFIER
        // ====================================
        public int Modifier(Client c)
        {
            string sql = @"
                UPDATE clients SET
                nom = @nom,
                prenom = @prenom,
                cin = @cin,
                telephone = @telephone,
                email = @email,
                adresse = @adresse,
                ville = @ville,
                pays = @pays,
                date_naissance = @date_naissance
                WHERE client_id = @id";

            return cn.Executer(sql,
                new MySqlParameter("@nom", c.Nom),
                new MySqlParameter("@prenom", c.Prenom),
                new MySqlParameter("@cin", (object)c.CIN ?? DBNull.Value),
                new MySqlParameter("@telephone", c.Telephone),
                new MySqlParameter("@email", (object)c.Email ?? DBNull.Value),
                new MySqlParameter("@adresse", (object)c.Adresse ?? DBNull.Value),
                new MySqlParameter("@ville", (object)c.Ville ?? DBNull.Value),
                new MySqlParameter("@pays", (object)c.Pays ?? DBNull.Value),
                new MySqlParameter("@date_naissance",
                    (object)c.DateNaissance ?? DBNull.Value),
                new MySqlParameter("@id", c.ClientId)
            );
        }

        // ====================================
        // 6. SUPPRIMER
        // ====================================
        public int Supprimer(int id)
        {
            string sql = @"
                DELETE FROM clients
                WHERE client_id = @id";

            return cn.Executer(sql,
                new MySqlParameter("@id", id));
        }

        // ====================================
        // 7. COMPTER LES CLIENTS
        // ====================================
        public int NombreClients()
        {
            string sql = "SELECT COUNT(*) FROM clients";

            return Convert.ToInt32(cn.GetValeur(sql));
        }
    }
}
