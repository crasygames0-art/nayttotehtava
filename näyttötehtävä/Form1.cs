using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace näyttötehtävä
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void Calendar_DateChanged(object sender, DateRangeEventArgs e)
        {
 
                Date.Text = Calendar.SelectionStart.ToShortDateString();
          
        }

        private void txtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Save_Click(object sender, EventArgs e)
        {
            List1.Items.Add(txtbox.Text + "  (" + Date.Text + ")");
            txtbox.Clear();
        }

        private void Date_Click(object sender, EventArgs e)
        {

        }

        private void List1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        string date = "";

        
    }
}
