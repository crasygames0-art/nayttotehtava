using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Xml.Serialization.Configuration;

namespace näyttötehtävä
{
    public partial class Form1 : Form
    {


        private static readonly string DataKansio = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Kalenteri");

        private static readonly string MerkinnatTiedosto = Path.Combine(DataKansio, "merkinnat.txt");
        private static readonly string PaivatTiedosto = Path.Combine(DataKansio, "paivat.txt");

        private static readonly string DataKansio = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Kalenteri");
        public Form1()
        {
            InitializeComponent();
                  
            Directory.CreateDirectory(DataKansio);

            if (!File.Exists(MerkinnatTiedosto))
                File.Create(MerkinnatTiedosto).Dispose();

            if (!File.Exists(PaivatTiedosto))
                File.Create(PaivatTiedosto).Dispose();

            string kansio = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OSAO",
            "Kalenteri");

            Directory.CreateDirectory(kansio);

            string polku = Path.Combine(kansio, "merkinnat.txt");



            LataaMerkinnat();
            LataaBoldatutPaivat();

            Savelist();



        }

        private void LataaMerkinnat()
        {



            foreach (String rivi in File.ReadAllLines(MerkinnatTiedosto))
                {
                    if (!string.IsNullOrWhiteSpace(rivi))
                    {
                        List1.Items.Add(rivi);
                    }
                }
            

        }

        private void LataaBoldatutPaivat()
        {
            if (!File.Exists(PaivatTiedosto))
            {
                return;
            }

            foreach (string rivi in File.ReadAllLines(PaivatTiedosto))
            {
                if (DateTime.TryParseExact(
                    rivi,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime paiva))
                {
                    Calendar.AddBoldedDate(paiva);
                }
            }
            Calendar.UpdateBoldedDates();
        }
        private void Savelist()
        {
            string[] rivit = List1.Items
                .Cast<string>()
                .ToArray();

            File.WriteAllLines(MerkinnatTiedosto, rivit);
        }

        private void TallennaBoldatutPaivat()
        {
            Directory.CreateDirectory(DataKansio);

            string[] paivat = Calendar.BoldedDates
                .Select(d => d.ToString("yyyy-MM-dd"))
                .ToArray();

            File.WriteAllLines(PaivatTiedosto, paivat);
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
            if (string.IsNullOrWhiteSpace(txtbox.Text))
            {
                return;
            }

            DateTime selectedDate = Calendar.SelectionStart.Date;

            List1.Items.Add(
                txtbox.Text + "  (" +
                selectedDate.ToString("yyyy-MM-dd") + ")");


            txtbox.Clear();

            Calendar.AddBoldedDate(selectedDate);
            Calendar.UpdateBoldedDates();


            Savelist();
            TallennaBoldatutPaivat();
        }

        private void Date_Click(object sender, EventArgs e)
        {

        }

        private void List1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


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
                if (DateTime.TryParse(dateText, out DateTime paiva))
                {
                    Calendar.RemoveBoldedDate(paiva);
                    Calendar.UpdateBoldedDates();
                }

            }

            List1.Items.RemoveAt(List1.SelectedIndex);
            Savelist() ;
            TallennaBoldatutPaivat();
        }


    }
}
