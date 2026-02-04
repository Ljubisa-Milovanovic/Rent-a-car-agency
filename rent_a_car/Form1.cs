using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rent_a_car
{
    public partial class Form1 : Form
    {
        DataTable filter;
        RentACarDBDataSet ds;
        RentACarDBDataSetTableAdapters.KategorijaTableAdapter kategorija;
        RentACarDBDataSetTableAdapters.VoziloTableAdapter vozilo;
        RentACarDBDataSetTableAdapters.KlijentTableAdapter klijent;
        RentACarDBDataSetTableAdapters.RezervacijaTableAdapter rezervacija;
        
        public Form1()
        {
            InitializeComponent();
            ds = new RentACarDBDataSet();
            kategorija = new RentACarDBDataSetTableAdapters.KategorijaTableAdapter();
            vozilo = new RentACarDBDataSetTableAdapters.VoziloTableAdapter();
            klijent = new RentACarDBDataSetTableAdapters.KlijentTableAdapter();
            rezervacija = new RentACarDBDataSetTableAdapters.RezervacijaTableAdapter();
            this.DoubleBuffered = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2();
            form2.ShowDialog();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 form3 = new Form3();
            form3.ShowDialog();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4();
            form4.ShowDialog();
            this.Close();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            kategorija.Fill(ds.Kategorija);
            vozilo.Fill(ds.Vozilo);
            klijent.Fill(ds.Klijent);
            rezervacija.Fill(ds.Rezervacija);

            while (true)
            {
                for (int i = 0; i < ClientSize.Height - lblAuto.Height; i += 3)
                {
                    lblAuto.Top = i;
                    await Task.Delay(100);
                }

                for (int i = ClientSize.Height - lblAuto.Height; i > 0; i -= 3)
                {
                    lblAuto.Top = i;
                    await Task.Delay(100);
                }
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (numericUpDown1.Value > numericUpDown2.Value)
            {
                MessageBox.Show("Gornji opseg cene po satu ne može biti veći od donjeg opsega!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Information);
                numericUpDown1.Value = numericUpDown2.Value;
            }
        }

        private void btnKategorija_Click(object sender, EventArgs e)
        {
            string izabranaKategorija = cbKategorija.Text;

            var rezultat = from v in ds.Vozilo
                           join k in ds.Kategorija
                           on v.id_kategorije equals k.id_kategorije
                           where k.naziv.Equals(izabranaKategorija)
                           select v;

            filter = ds.Vozilo.Clone();
            filter.Clear();

            foreach (var red in rezultat)
            {
                DataRow noviRed = filter.NewRow();
                for (int i = 0; i < ds.Vozilo.Columns.Count; i++)
                {
                    noviRed[i] = red[i];
                }

                filter.Rows.Add(noviRed);
            }

            dataGridView1.DataSource = filter;
        }

        private void btnCena_Click(object sender, EventArgs e)
        {
            int donjaGranica = (int)numericUpDown1.Value;
            int gornjaGranica = (int)numericUpDown2.Value;

            var rezultat = from v in ds.Vozilo
                           where !v.Iscena_po_satuNull() && v.cena_po_satu >= donjaGranica && v.cena_po_satu <= gornjaGranica
                           select v;

            filter = ds.Vozilo.Clone();
            filter.Clear();

            foreach(var red in rezultat)
            {
                DataRow noviRed = filter.NewRow();
                for (int i = 0; i < ds.Vozilo.Columns.Count; i++)
                {
                    noviRed[i] = red[i];
                }

                filter.Rows.Add(noviRed);
            }

            dataGridView1.DataSource = filter;
        }

        private void btnVreme_Click(object sender, EventArgs e)
        {
            DateTime pocetni = dateTimePicker1.Value;
            DateTime krajnji = dateTimePicker2.Value;

            if (pocetni < krajnji)
            {
                var rezultat = from v in ds.Vozilo
                               where !ds.Rezervacija.Any(r => r.id_vozila == v.id_vozila && ((pocetni >= r.datumVreme_pocetka && pocetni < r.datumVreme_kraja) || (krajnji > r.datumVreme_pocetka && krajnji <= r.datumVreme_kraja) || (pocetni <= r.datumVreme_pocetka && krajnji >= r.datumVreme_kraja)))
                               select v;

                DataTable filter = ds.Vozilo.Clone();
                filter.Clear();

                foreach (var red in rezultat)
                {
                    DataRow noviRed = filter.NewRow();
                    for (int i = 0; i < ds.Vozilo.Columns.Count; i++)
                    {
                        noviRed[i] = red[i];
                    }

                    filter.Rows.Add(noviRed);
                }

                dataGridView1.DataSource = filter;
            } else
            {
                MessageBox.Show("Početni datum ne može biti posle krajnjeg datuma!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                kategorija.Fill(ds.Kategorija);
                vozilo.Fill(ds.Vozilo);
                klijent.Fill(ds.Klijent);
                rezervacija.Fill(ds.Rezervacija);

                dataGridView1.DataSource = ds.Vozilo;
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            cbKategorija.SelectedIndex = 0;
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            var najRezervisano = (from v in ds.Vozilo
                                  join rr in ds.Rezervacija on v.id_vozila equals rr.id_vozila
                                  group v by new { v.marka, v.model } into voziloGroup
                                  orderby voziloGroup.Count() descending
                                  select $"{voziloGroup.Key.marka} {voziloGroup.Key.model}").FirstOrDefault();

            string najTekst = string.Join(" ", najRezervisano);
            lblAuto.Text = "Naše najpopularnije vozilo je " + najTekst;

            try
            {
                kategorija.Fill(ds.Kategorija);
                vozilo.Fill(ds.Vozilo);
                klijent.Fill(ds.Klijent);
                rezervacija.Fill(ds.Rezervacija);

                dataGridView1.DataSource = ds.Vozilo;

                cbKategorija.DataSource = ds.Kategorija;
                cbKategorija.DisplayMember = "Naziv";
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
