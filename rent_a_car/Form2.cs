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
    public partial class Form2 : Form
    {
        RentACarDBDataSet ds;
        RentACarDBDataSetTableAdapters.KategorijaTableAdapter kategorija;
        RentACarDBDataSetTableAdapters.VoziloTableAdapter vozilo;
        RentACarDBDataSetTableAdapters.KlijentTableAdapter klijent;
        RentACarDBDataSetTableAdapters.RezervacijaTableAdapter rezervacija;

        public Form2()
        {
            InitializeComponent();
            ds = new RentACarDBDataSet();
            kategorija = new RentACarDBDataSetTableAdapters.KategorijaTableAdapter();
            vozilo = new RentACarDBDataSetTableAdapters.VoziloTableAdapter();
            klijent = new RentACarDBDataSetTableAdapters.KlijentTableAdapter();
            rezervacija = new RentACarDBDataSetTableAdapters.RezervacijaTableAdapter();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                kategorija.Fill(ds.Kategorija);
                vozilo.Fill(ds.Vozilo);
                klijent.Fill(ds.Klijent);
                rezervacija.Fill(ds.Rezervacija);
                comboBox1.DataSource = ds.Kategorija;
                comboBox1.DisplayMember = "Naziv";
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDodajVozilo_Click(object sender, EventArgs e)
        {
            var kategorija = from k in ds.Kategorija
                             where k.naziv.Equals(comboBox1.Text)
                             select k.id_kategorije;

            string rezultat = String.Join(", ", kategorija);

            vozilo.Insert(int.Parse(rezultat), tbNazivVozila.Text, tbMarka.Text, tbModel.Text, (int)numericUpDown1.Value, (int)numericUpDown2.Value);
            MessageBox.Show("Uspešno ste napravili vozilo.", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tbNazivVozila.Clear();
            tbMarka.Clear();
            tbModel.Clear();
            numericUpDown1.Value = numericUpDown1.Minimum;
            numericUpDown2.Value = numericUpDown2.Minimum;
            comboBox1.SelectedIndex = 0;
        }

        private void btnDodajKategoriju_Click(object sender, EventArgs e)
        {
            try
            {
                var rezultat = from k in ds.Kategorija
                               where k.naziv.Equals(tbNazivKategorije.Text) || k.opis.Equals(tbOpis.Text)
                               select k.id_kategorije;

                bool x = rezultat.Any();

                if (x == false)
                {
                    kategorija.Insert(tbNazivKategorije.Text, tbOpis.Text);
                    kategorija.Fill(ds.Kategorija);

                    MessageBox.Show("Uspešno ste napravili kategoriju.", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tbNazivKategorije.Clear();
                    tbOpis.Clear();
                } else
                {
                    MessageBox.Show("Unesena kategorija već postoji.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
