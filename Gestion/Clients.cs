using gestion_hotel.classe;
using GestionClients.Classes;
using System;
using System.Data;
using System.Windows.Forms;
namespace gestion_hotel.Gestion
{
    public partial class Clients : Form
    {
        String id;
        public Clients()
        {
            InitializeComponent();
        }

        private void Clients_Load(object sender, EventArgs e)
        {
            AfficherClients();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Client cl = new Client();
           
            
            cl.Nom = text_Nom.Text;
            cl.Prenom= text_Prenom.Text;
            cl.CIN = text_CIN.Text;
            ClientDAO op = new ClientDAO();
            op.Ajouter(cl);
            AfficherClients();
        }

        private void AfficherClients()
        {
            try
            {
                ClientDAO dao=new ClientDAO();
                DataTable dt = dao.Afficher();

                dataGridView1.DataSource = dt;

                // Configuration du DataGridView
                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dataGridView1.MultiSelect = false;

                dataGridView1.ReadOnly = true;

                dataGridView1.AllowUserToAddRows = false;

                dataGridView1.RowHeadersVisible = false;

                dataGridView1.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.AllCells;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
         
                try
            {
                Client cl = new Client();

                cl.ClientId = Convert.ToInt32(id);
                cl.Nom = text_Nom.Text;
                cl.Prenom = text_Prenom.Text;
                cl.CIN = text_CIN.Text;

                ClientDAO op = new ClientDAO();

                int resultat = op.Modifier(cl);

                if (resultat > 0)
                {
                    MessageBox.Show("Client modifié avec succès !");
                    AfficherClients();
                }
                else
                {
                    MessageBox.Show("Aucune modification effectuée.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = dataGridView1.Rows[e.RowIndex]
                    .Cells["client_id"].Value.ToString();

                
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AfficherClients();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Client cl = new Client();

                cl.ClientId = Convert.ToInt32(id);
               

                ClientDAO op = new ClientDAO();

                int resultat = op.Supprimer(int.Parse(id));

                if (resultat > 0)
                {
                    MessageBox.Show("Client Supprime avec succès !");
                    AfficherClients();
                }
                else
                {
                    MessageBox.Show("Aucune Supprition effectuée.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}
