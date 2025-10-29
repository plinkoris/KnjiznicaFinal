using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Knjiznica.Forme;
using Knjiznica.Model;

namespace Knjiznica.Forme
{
    public partial class Ucenici : Form
    {

        PodatkovniKontekst kontekst;

        public Ucenici(PodatkovniKontekst kontekst)
        {
            InitializeComponent();
            this.kontekst = kontekst;
        }



        private void Ucenici_Load(object sender, EventArgs e)
        {
            OsvjeziUcenike();
        }

        private void Ucenici_Load_1(object sender, EventArgs e)
        {
            MessageBox.Show("Broj učitanih učenika: " + this.kontekst.Ucenici.Count);

        }



        private void OsvjeziUcenike()
        {

            Helper.PrikaziListuUListBoxu<Ucenik>(this.kontekst.Ucenici, lbUcenici);


        }


        private void btnDodaj_Click(object sender, EventArgs e)
        {

            DetaljiUcenika detaljiUcenika = new DetaljiUcenika();

            if(detaljiUcenika.ShowDialog() == DialogResult.OK)
            {

                //this.kontekst.Ucenici.Add(detaljiUcenika.Ucenik);
                //this.kontekst.SpremiUcenike();
                this.kontekst.DodajUcenika(detaljiUcenika.Ucenik);
                OsvjeziUcenike();

            }

        }

        private void btnUredi_Click(object sender, EventArgs e)
        {
            if(lbUcenici.SelectedItem == null)
            {

                MessageBox.Show("Odaberite Učenika:");

            }

            else
            {

                DetaljiUcenika detaljiUcenika = new DetaljiUcenika();
                detaljiUcenika.Ucenik = (Ucenik)lbUcenici.SelectedItem;

                if(detaljiUcenika.ShowDialog() == DialogResult.OK)
                {

                    this.kontekst.SpremiUcenike();
                    OsvjeziUcenike(); 

                }

            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if(lbUcenici.SelectedItem == null)
            {

                MessageBox.Show("Odaberite učenika za obrisat");

            }
            else
            {

                this.kontekst.BrisiUcenika((Ucenik)lbUcenici.SelectedItem);
                OsvjeziUcenike();

            }
        }
    }
}
