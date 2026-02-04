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
    public partial class Form5 : Form
    {
        RentACarDBDataSet ds;
        RentACarDBDataSetTableAdapters.KategorijaTableAdapter kategorija;
        RentACarDBDataSetTableAdapters.VoziloTableAdapter vozilo;
        RentACarDBDataSetTableAdapters.KlijentTableAdapter klijent;
        RentACarDBDataSetTableAdapters.RezervacijaTableAdapter rezervacija;

        public Form5()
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
            Form4 form4 = new Form4();
            form4.ShowDialog();
            this.Close();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            btnSnimi.Visible = false;

            try
            {
                kategorija.Fill(ds.Kategorija);
                vozilo.Fill(ds.Vozilo);
                klijent.Fill(ds.Klijent);
                rezervacija.Fill(ds.Rezervacija);

                dataGridView1.DataSource = ds.Vozilo;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            int id = (int)numericUpDown1.Value;

            var rezultat = ds.Rezervacija.Select($"id_rezervacija = {id}");

            if (rezultat.Length == 0)
            {
                MessageBox.Show("Tražena rezervacija ne postoji.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable filter = ds.Rezervacija.Clone();
            foreach (DataRow red in rezultat)
            {
                filter.ImportRow(red);
            }

            dataGridView1.DataSource = filter;
            dataGridView1.Visible = true;
            btnIzmeni.Visible = false;
            btnSnimi.Visible = true;
        }

        private void btnIzbrisi_Click(object sender, EventArgs e)
        {
            int id = (int)numericUpDown1.Value;

            var rezultat = ds.Rezervacija.Select($"id_rezervacija = {id}");

            if (rezultat.Length == 0)
            {
                MessageBox.Show("Tražena rezervacija ne postoji.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var rezervacijaBrisanje = rezultat[0];
                rezervacijaBrisanje.Delete();
                rezervacija.Update(ds.Rezervacija);
                MessageBox.Show("Uspešno ste obrisali rezervaciju.", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                (dataGridView1.DataSource as DataTable).Rows.Remove(rezervacijaBrisanje);
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSnimi_Click(object sender, EventArgs e)
        {
            try
            {
                rezervacija.Update(ds.Rezervacija);
                btnSnimi.Enabled = false;
                MessageBox.Show("Izmene su uspešno sačuvane", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                rezervacija.Fill(ds.Rezervacija);
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
