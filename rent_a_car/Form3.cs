using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace rent_a_car
{
    public partial class Form3 : Form
    {
        RentACarDBDataSet ds;
        RentACarDBDataSetTableAdapters.KategorijaTableAdapter kategorija;
        RentACarDBDataSetTableAdapters.VoziloTableAdapter vozilo;
        RentACarDBDataSetTableAdapters.KlijentTableAdapter klijent;
        RentACarDBDataSetTableAdapters.RezervacijaTableAdapter rezervacija;

        Panel krug;
        Panel legenda;

        public Form3()
        {
            InitializeComponent();
            ds = new RentACarDBDataSet();
            kategorija = new RentACarDBDataSetTableAdapters.KategorijaTableAdapter();
            vozilo = new RentACarDBDataSetTableAdapters.VoziloTableAdapter();
            klijent = new RentACarDBDataSetTableAdapters.KlijentTableAdapter();
            rezervacija = new RentACarDBDataSetTableAdapters.RezervacijaTableAdapter();

            krug = new Panel();
            krug.Size = new Size(150, 150);
            krug.Location = new Point(this.ClientSize.Width - krug.Width - 70, 50);
            Controls.Add(krug);

            legenda = new Panel();
            legenda.Size = new Size(200, krug.Height);
            legenda.Location = new Point(krug.Location.X, krug.Location.Y + krug.Height + 20);
            Controls.Add(legenda);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Close();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            try
            {
                kategorija.Fill(ds.Kategorija);
                vozilo.Fill(ds.Vozilo);
                klijent.Fill(ds.Klijent);
                rezervacija.Fill(ds.Rezervacija);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime pocetni = dateTimePicker1.Value;
            DateTime krajnji = dateTimePicker2.Value;

            var rezervacija = from rez in ds.Rezervacija
                              join voz in ds.Vozilo on rez.id_vozila equals voz.id_vozila
                              join kat in ds.Kategorija on voz.id_kategorije equals kat.id_kategorije
                              where rez.datumVreme_pocetka >= pocetni && rez.datumVreme_kraja <= krajnji
                              select new
                              {
                                  RezervacijaID = rez.id_rezervacija,
                                  DatumPocetni = rez.datumVreme_pocetka,
                                  DatumKrajnji = rez.datumVreme_kraja,
                                  Model = voz.model,
                                  Marka = voz.marka,
                                  Kategorija = kat.naziv
                              };

            dataGridView1.DataSource = rezervacija.ToList();

            crtajKrug(rezervacija);
            crtajLegendu(rezervacija);
        }

        private void crtajKrug(IEnumerable<dynamic> rezervacija)
        {
            var kategorije = rezervacija.GroupBy(r => r.Kategorija)
                .Select(g => new {Kategorija =g.Key, BrojRezervacija = g.Count()})
                .OrderByDescending(x => x.BrojRezervacija)
                .ToList();

            int ukupno = kategorije.Sum(x => x.BrojRezervacija);
            Color[] boje = GenerisiBoje(kategorije.Count);
            float pocetniUgao = 0;
            using (Graphics g = krug.CreateGraphics())
            {
                g.Clear(Color.White);
                
                for (int i = 0; i < kategorije.Count; i++)
                {
                    float ugao = (float)(360.0 * kategorije[i].BrojRezervacija / ukupno);
                    Brush brush = new SolidBrush(boje[i % boje.Length]);
                    g.FillPie(brush, new Rectangle(0, 0, krug.Width, krug.Height), pocetniUgao, ugao);
                    pocetniUgao += ugao;
                }
            }
        }

        private void crtajLegendu(IEnumerable<dynamic> rezervacija)
        {
            var kategorije = rezervacija.GroupBy(r => r.Kategorija)
                .Select(g => new { Kategorija = g.Key, BrojRezervacija = g.Count() })
                .OrderByDescending(x => x.BrojRezervacija)
                .ToList();

            Color[] boje = GenerisiBoje(kategorije.Count);

            legenda.Controls.Clear();
            int y = 20;

            for (int i = 0; i < kategorije.Count; i++)
            {
                Label label = new Label();
                label.AutoSize = true;
                label.Location = new Point(10, y);
                label.Text = $"{kategorije[i].Kategorija} - {kategorije[i].BrojRezervacija} ({(int)(100.0 * kategorije[i].BrojRezervacija / kategorije.Sum(x => x.BrojRezervacija))}%)";
                legenda.Controls.Add(label);

                Panel panelBoja = new Panel();
                panelBoja.Size = new Size(20, 20);
                panelBoja.Location = new Point(label.Right + 5, label.Top + 2);
                panelBoja.BackColor = boje[i % boje.Length];
                legenda.Controls.Add(panelBoja);

                y += label.Height + 5;
            }
        }

        private Color[] GenerisiBoje(int br)
        {
            Random random = new Random();
            Color[] boje = new Color[br];
            for (int i = 0; i < br; i++)
            {
                boje[i] = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
            }

            return boje;
        }
    }
}
