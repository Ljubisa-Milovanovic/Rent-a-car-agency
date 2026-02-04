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
    public partial class Form4 : Form
    {
        RentACarDBDataSet ds;
        RentACarDBDataSetTableAdapters.KategorijaTableAdapter kategorija;
        RentACarDBDataSetTableAdapters.VoziloTableAdapter vozilo;
        RentACarDBDataSetTableAdapters.KlijentTableAdapter klijent;
        RentACarDBDataSetTableAdapters.RezervacijaTableAdapter rezervacija;

        public Form4()
        {
            InitializeComponent();
            ds = new RentACarDBDataSet();
            kategorija = new RentACarDBDataSetTableAdapters.KategorijaTableAdapter();
            vozilo = new RentACarDBDataSetTableAdapters.VoziloTableAdapter();
            klijent = new RentACarDBDataSetTableAdapters.KlijentTableAdapter();
            rezervacija = new RentACarDBDataSetTableAdapters.RezervacijaTableAdapter();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form5 form5 = new Form5();
            form5.ShowDialog();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            try
            {
                kategorija.Fill(ds.Kategorija);
                vozilo.Fill(ds.Vozilo);
                klijent.Fill(ds.Klijent);
                rezervacija.Fill(ds.Rezervacija);

                dataGridView1.DataSource = ds.Vozilo;

                cbAutomobil.DataSource = ds.Vozilo;
                cbAutomobil.DisplayMember = "id_vozila";
                cbVozacka.DataSource = ds.Kategorija;
                cbVozacka.DisplayMember = "Naziv";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRezervisi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbIme.Text) || string.IsNullOrWhiteSpace(tbPrezime.Text) || string.IsNullOrWhiteSpace(tbAdresa.Text) || string.IsNullOrWhiteSpace(tbTelefon.Text))
            {
                MessageBox.Show("Morate popuniti sva polja!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } else
            {
                if (int.TryParse(tbTelefon.Text, out int tel))
                {
                    var rezultat = from k in ds.Klijent
                                   where k.ime.Equals(tbIme.Text) &&
                                   k.prezime.Equals(tbPrezime.Text) &&
                                   k.telefon.Equals(tbTelefon.Text)
                                   select k.id_klijenta;

                    int IDklijenta;
                    if (rezultat.Any())
                    {
                        IDklijenta = rezultat.First();
                    } else
                    {
                        klijent.Insert(tbIme.Text, tbPrezime.Text, tbAdresa.Text, tbTelefon.Text, cbVozacka.Text);
                        klijent.Fill(ds.Klijent);
                        rezultat = from k in ds.Klijent
                                   where k.ime.Equals(tbIme.Text) &&
                                   k.prezime.Equals(tbPrezime.Text) &&
                                   k.telefon.Equals(tbTelefon.Text)
                                   select k.id_klijenta;
                        IDklijenta = rezultat.First();
                    }

                    string IDvozila = cbAutomobil.Text;
                    string kategorija = cbVozacka.Text;
                    DateTime pocetni = dateTimePicker1.Value;
                    DateTime krajnji = dateTimePicker2.Value;

                    if (pocetni >= krajnji)
                    {
                        MessageBox.Show("Početni datum ne može biti posle krajnjeg datuma!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var vozilo = from v in ds.Vozilo
                                 where v.id_vozila == int.Parse(IDvozila)
                                 select v;

                    if (!vozilo.Any())
                    {
                        MessageBox.Show("Izabrano vozilo ne postoji.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var vozila = vozilo.First();
                    string kategorijaBaza = ds.Kategorija.Where(k => k.id_kategorije == vozila.id_kategorije).Select(k => k.naziv).FirstOrDefault();

                    if (kategorijaBaza != kategorija)
                    {
                        MessageBox.Show("Nemate dozvolu da bi imali ovo vozilo.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    TimeSpan trajanje = krajnji - pocetni;
                    double brSati = trajanje.TotalHours;

                    var rezervacije = from rez in ds.Rezervacija
                                      where rez.id_vozila == int.Parse(IDvozila) &&
                                      ((rez.datumVreme_pocetka < krajnji && rez.datumVreme_kraja > pocetni) ||
                                      (rez.datumVreme_kraja > pocetni && rez.datumVreme_pocetka < krajnji))
                                      select rez;

                    if (rezervacije.Any())
                    {
                        MessageBox.Show("Vozilo je već rezervisano.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int cena = vozila.cena_po_satu;
                    int ukupno = cena * (int)brSati;

                    rezervacija.Insert(int.Parse(IDvozila), IDklijenta, pocetni, krajnji, ukupno);
                    rezervacija.Fill(ds.Rezervacija);

                    var id = from r in ds.Rezervacija
                             where r.id_vozila == int.Parse(IDvozila) &&
                             r.id_klijenta == IDklijenta &&
                             r.datumVreme_pocetka == pocetni &&
                             r.datumVreme_kraja == krajnji
                             select r.id_rezervacija;

                    int? IDrezervacije = id.FirstOrDefault();

                    if (IDrezervacije.HasValue)
                    {
                        MessageBox.Show("Uspešno ste napravili rezervaciju.", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbAutomobil.SelectedIndex = 0;
                        tbIme.Clear();
                        tbPrezime.Clear();
                        tbAdresa.Clear();
                        tbTelefon.Clear();
                        cbVozacka.SelectedIndex = 0;
                    } else
                    {
                        MessageBox.Show("Došlo je do greške.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                } else
                {
                    MessageBox.Show("Broj telefona nije ispravan.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
