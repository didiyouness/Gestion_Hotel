using gestion_hotel.classe;
using System;
using System.Windows.Forms;

namespace gestion_hotel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string l, MP;
            l = Login.Text;
            MP = Mote_de_Passe.Text;
            if (l == "Amine" & MP == "12345")
            {
                Form2 F2 = new Form2();
                F2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Login ou Mot de Passe incorrect");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            

        }
    }
    
}
