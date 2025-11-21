using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reconnaissance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEntrainnement_Click(object sender, EventArgs e)
        {
            FrmDetect f = new FrmDetect();
            f.Show();
            this.Hide();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            FrmRecon r = new FrmRecon();
            r.Show();
            this.Hide();
        }
    }
}
