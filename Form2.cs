using System;
using System.Windows.Forms;
using gestion_hotel.Gestion;

namespace gestion_hotel
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void clientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clients C = new Clients();
            C.Show();
           
        }

        private void chambresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Chambres CH = new Chambres();
            CH.Show();
        }

        private void réservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Réservations Réser = new Réservations();
            Réser.Show();
        }

        private void promotionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Promotions Promo = new Promotions();
            Promo.Show();
        }

        private void catégoriesDeChambresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Catégories_de_chambres Caté = new Catégories_de_chambres();
            Caté.Show();
        }
    }
}
