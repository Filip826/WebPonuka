using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WebPonuka
{
    public partial class Form1 : Form
    {
        string[] typy = { "Vizitka", "Firemný web", "E-shop" };
        int[] cenyTypov = { 200, 400, 800 };
        int[] hodinyTypov = { 10, 20, 40 };

        string[] doplnky = { "Logo", "Kontaktný formulár", "Rezervačný systém", "SEO", "Písanie textov", "Anglická verzia" };
        int[] cenyDoplnkov = { 80, 40, 200, 100, 120, 100 };
        int[] hodinyDoplnkov = { 4, 2, 10, 5, 6, 5 };

        int cenaPodstranky = 30;
        int hodinyPodstranky = 2;

        double cena = 0;

        public Form1()
        {
            InitializeComponent();

            for (int i = 0; i < typy.Length; i++)
            {
                cmbTyp.Items.Add(typy[i]);
            }
            for (int i = 0; i < doplnky.Length; i++)
            {
                clbDoplnky.Items.Add(doplnky[i] + " (" + cenyDoplnkov[i] + " €)");
            }

            vymazFormular();
        }

        private void btnVypocitaj_Click(object sender, EventArgs e)
        {
            if (skontrolujVstupy() == false)
            {
                vymazVysledok();
                lblStav.Text = "Oprav polia označené červenou ikonou.";
                return;
            }

            dgvPolozky.Rows.Clear();
            cena = 0;
            int hodiny = 0;

            int typ = cmbTyp.SelectedIndex;
            cena += cenyTypov[typ];
            hodiny += hodinyTypov[typ];
            dgvPolozky.Rows.Add(typy[typ], hodinyTypov[typ], cenyTypov[typ].ToString("0.00"));

            int navyse = (int)nudStranky.Value - 1;
            if (navyse > 0)
            {
                int cenaNavyse = navyse * cenaPodstranky;
                int hodinyNavyse = navyse * hodinyPodstranky;
                cena += cenaNavyse;
                hodiny += hodinyNavyse;
                dgvPolozky.Rows.Add("Podstránky navyše: " + navyse, hodinyNavyse, cenaNavyse.ToString("0.00"));
            }

            for (int i = 0; i < doplnky.Length; i++)
            {
                if (clbDoplnky.GetItemChecked(i))
                {
                    cena += cenyDoplnkov[i];
                    hodiny += hodinyDoplnkov[i];
                    dgvPolozky.Rows.Add(doplnky[i], hodinyDoplnkov[i], cenyDoplnkov[i].ToString("0.00"));
                }
            }

            if (nudZlava.Value > 0)
            {
                double zlava = cena * (double)nudZlava.Value / 100;
                cena -= zlava;
                dgvPolozky.Rows.Add("Zľava " + nudZlava.Value + " %", "", "-" + zlava.ToString("0.00"));
            }

            lblCena.Text = "Cena spolu: " + cena.ToString("0.00") + " €";

            ukazRozpocet();
            ukazTermin(hodiny);

            lblStav.Text = "Hotovo, ponuku môžeš uložiť.";
            btnUloz.Enabled = true;
        }

        private bool skontrolujVstupy()
        {
            bool vPoriadku = true;
            errorProvider1.Clear();

            if (txtKlient.Text.Trim() == "")
            {
                errorProvider1.SetError(txtKlient, "Zadaj meno klienta.");
                vPoriadku = false;
            }

            if (cmbTyp.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbTyp, "Vyber typ webu.");
                vPoriadku = false;
            }

            if (nudRozpocet.Value == 0)
            {
                errorProvider1.SetError(nudRozpocet, "Zadaj rozpočet klienta.");
                vPoriadku = false;
            }

            if (dtpTermin.Value.Date <= DateTime.Today)
            {
                errorProvider1.SetError(dtpTermin, "Termín musí byť najskôr zajtra.");
                vPoriadku = false;
            }

            return vPoriadku;
        }

        private void ukazRozpocet()
        {
            double rozpocet = (double)nudRozpocet.Value;
            double percenta = cena / rozpocet * 100;

            if (percenta > 100)
            {
                pbRozpocet.Value = 100;
                lblRozpocet.Text = "Rozpočet je prekročený o " + (cena - rozpocet).ToString("0.00") + " €";
                lblRozpocet.ForeColor = Color.Firebrick;
            }
            else
            {
                pbRozpocet.Value = (int)percenta;
                lblRozpocet.Text = "Zmestí sa do rozpočtu, zostane " + (rozpocet - cena).ToString("0.00") + " €";
                lblRozpocet.ForeColor = Color.DarkGreen;
            }
        }

        private void ukazTermin(int hodiny)
        {
            int hodinyDenne = (int)nudHodiny.Value;
            int trebaDni = hodiny / hodinyDenne;
            if (hodiny % hodinyDenne != 0)
            {
                trebaDni++;
            }

            int mamDni = 0;
            int dniDoTerminu = (dtpTermin.Value.Date - DateTime.Today).Days;
            for (int i = 1; i <= dniDoTerminu; i++)
            {
                DateTime den = DateTime.Today.AddDays(i);
                bool jeVikend = den.DayOfWeek == DayOfWeek.Saturday || den.DayOfWeek == DayOfWeek.Sunday;

                if (jeVikend == false || chkVikend.Checked)
                {
                    mamDni++;
                }
            }

            string text = "Práca: " + hodiny + " h, treba dní: " + trebaDni + ", máš dní: " + mamDni;
            if (mamDni >= trebaDni)
            {
                lblTermin.Text = "STÍHAŠ. " + text;
                lblTermin.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblTermin.Text = "NESTÍHAŠ. " + text;
                lblTermin.ForeColor = Color.Firebrick;
            }
        }

        private void btnUloz_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "ponuka.txt";

            if (saveFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string text = "CENOVÁ PONUKA\r\n\r\n";
            text += "Klient: " + txtKlient.Text.Trim() + "\r\n";
            text += "Termín: " + dtpTermin.Value.ToString("dd.MM.yyyy") + "\r\n\r\n";

            for (int i = 0; i < dgvPolozky.Rows.Count; i++)
            {
                text += dgvPolozky.Rows[i].Cells[0].Value + ": " + dgvPolozky.Rows[i].Cells[2].Value + " €\r\n";
            }
            text += "\r\nSPOLU: " + cena.ToString("0.00") + " €\r\n";

            try
            {
                File.WriteAllText(saveFileDialog1.FileName, text);
                lblStav.Text = "Ponuka je uložená.";
            }
            catch (Exception chyba)
            {
                MessageBox.Show("Súbor sa nepodarilo uložiť: " + chyba.Message);
            }
        }

        private void btnVymaz_Click(object sender, EventArgs e)
        {
            vymazFormular();
        }

        private void vymazFormular()
        {
            txtKlient.Clear();
            cmbTyp.SelectedIndex = -1;
            nudStranky.Value = 1;
            nudRozpocet.Value = 0;
            nudZlava.Value = 0;
            nudHodiny.Value = 3;
            chkVikend.Checked = false;
            dtpTermin.Value = DateTime.Today.AddDays(14);

            for (int i = 0; i < clbDoplnky.Items.Count; i++)
            {
                clbDoplnky.SetItemChecked(i, false);
            }

            errorProvider1.Clear();
            vymazVysledok();
            lblStav.Text = "Vyplň údaje a klikni na Vypočítať.";
        }

        private void vymazVysledok()
        {
            cena = 0;
            dgvPolozky.Rows.Clear();
            pbRozpocet.Value = 0;
            lblCena.Text = "Cena spolu: -";
            lblRozpocet.Text = "";
            lblTermin.Text = "";
            btnUloz.Enabled = false;
        }

        private void vstup_Zmena(object sender, EventArgs e)
        {
            vymazVysledok();
            lblStav.Text = "Údaje sa zmenili, klikni na Vypočítať.";
        }

        private void clbDoplnky_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            vymazVysledok();
            lblStav.Text = "Údaje sa zmenili, klikni na Vypočítať.";
        }
    }
}
