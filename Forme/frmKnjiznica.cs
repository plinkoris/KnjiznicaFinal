using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Knjiznica.Model;

namespace Knjiznica.Forme
{
    public partial class frmKnjiznica : Form
    {

        PodatkovniKontekst kontekst;

        public frmKnjiznica()
        {
            InitializeComponent();
        }

        private void frmKnjiznica_Load(object sender, EventArgs e)
        {
            kontekst = new PodatkovniKontekst();
        }

        private void uceniciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ucenici formaUcenici = new Ucenici(this.kontekst);
            formaUcenici.ShowDialog();
        }


        private void btnUcenici_Click(object sender, EventArgs e)
        {
            PodatkovniKontekst kontekst = new PodatkovniKontekst();
            Ucenici formaUcenici = new Ucenici(kontekst);
            formaUcenici.ShowDialog();
        }

        private void knjigeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
