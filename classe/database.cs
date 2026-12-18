
using MySql.Data.MySqlClient;
using System.Data;

namespace GestionClients.Classes
{
    public class database
    {
        private string chaine =
            "Server=localhost;" +
            "Port=3308;" +
            "Database=gestion_hotel;" +
            "Uid=root;" +
            "Pwd=;";

        private MySqlConnection cn;

        public database()
        {
            cn = new MySqlConnection(chaine);
        }

        // OUVRIR
        public void Ouvrir()
        {
            if (cn.State == ConnectionState.Closed)
                cn.Open();
        }

        // FERMER
        public void Fermer()
        {
            if (cn.State == ConnectionState.Open)
                cn.Close();
        }

        // EXECUTER INSERT / UPDATE / DELETE
        public int Executer(
            string sql,
            params MySqlParameter[] parametres)
        {
            try
            {
                Ouvrir();

                using (MySqlCommand cmd =
                    new MySqlCommand(sql, cn))
                {
                    cmd.Parameters.AddRange(parametres);

                    return cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                Fermer();
            }
        }

        // SELECT : RETOURNER DATATABLE
        public DataTable GetData(
            string sql,
            params MySqlParameter[] parametres)
        {
            DataTable dt = new DataTable();

            try
            {
                Ouvrir();

                using (MySqlCommand cmd =
                    new MySqlCommand(sql, cn))
                {
                    cmd.Parameters.AddRange(parametres);

                    using (MySqlDataAdapter da =
                        new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                return dt;
            }
            finally
            {
                Fermer();
            }
        }

        // RETOURNER UNE SEULE VALEUR
        public object GetValeur(
            string sql,
            params MySqlParameter[] parametres)
        {
            try
            {
                Ouvrir();

                using (MySqlCommand cmd =
                    new MySqlCommand(sql, cn))
                {
                    cmd.Parameters.AddRange(parametres);

                    return cmd.ExecuteScalar();
                }
            }
            finally
            {
                Fermer();
            }
        }
    }
}
