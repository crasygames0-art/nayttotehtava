using System;
using System.IO;
using System.Linq;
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

            if (File.Exists("merkinnat.txt"))
            {
                foreach (string rivi in File.ReadAllLines("merkinnat.txt"))
                {
                    List1.Items.Add(rivi);
                }
            }

            if (File.Exists("paivat.txt"))
            {
                foreach (string rivi in File.ReadAllLines("paivat.txt"))
                {
                    Calendar.AddBoldedDate(DateTime.Parse(rivi));
                }

                Calendar.UpdateBoldedDates();
            }

        }
        private void Savelist()
        {
            File.WriteAllLines("merkinnat.txt", List1.Items.Cast<string>().ToArray());
        }

        private void TallennaBoldatutPaivat()
        {
            string[] paivat = Calendar.BoldedDates
                .Select(d => d.ToShortDateString())
                .ToArray();

            File.WriteAllLines("paivat.txt", paivat);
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

            DateTime selectedDate = Calendar.SelectionStart.Date;
            Calendar.AddBoldedDate(selectedDate);
            Calendar.UpdateBoldedDates();

            File.WriteAllLines("merkinnat.txt", List1.Items.Cast<string>().ToArray());
            Savelist();
            TallennaBoldatutPaivat();
        }

        private void Date_Click(object sender, EventArgs e)
        {

        }

        private void List1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        string date = "";

        private void Delete_Click(object sender, EventArgs e)
        {
            if (List1.SelectedIndex == -1) return;

            string item = List1.SelectedItem.ToString();
            string dateText = item.Substring(item.IndexOf('(') + 1, item.IndexOf(')') - item.IndexOf('(') - 1);

            int sameDateCount = 0;

            foreach (string other in List1.Items)
            {
                if (other.Contains("(" + dateText + ")"))
                {
                    sameDateCount++;
                }
            }


            if (sameDateCount == 1)
            {
                DateTime date = DateTime.Parse(dateText);
                Calendar.RemoveBoldedDate(date);
                Calendar.UpdateBoldedDates();
            }

            List1.Items.RemoveAt(List1.SelectedIndex);
            Savelist() ;
            TallennaBoldatutPaivat();
        }


    }
}
