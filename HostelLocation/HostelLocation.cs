using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HostelLocation
{
    public partial class HostelLocation : Form
    {
        public HostelLocation()
        {
            InitializeComponent();
        }

        private void btnLondon_Click(object sender, EventArgs e)
        {
            picLondon.Visible = true;
            picDublin.Visible = false;
            btnSelect.Enabled = true;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            btnLondon.Enabled = false;
            btnSelect.Enabled = false;
            btnDublin.Enabled = false;
            lblChoice.Visible = false;
            lblDone.Visible = true;
            btnExit.Enabled = true;
        }

        private void btnDublin_Click(object sender, EventArgs e)
        {
            picLondon.Visible = false;
            picDublin.Visible = true;
            btnSelect.Enabled = true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

      
    }
}
