using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Konyvek
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();

        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        public void Load()
        {
            try
            {
                string konyvekString = File.ReadAllText("konyvek.json");
                konyvek = JsonSerializer.Deserialize<List<Konyv>>(konyvekString);
                dGrid.ItemsSource = konyvek;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void FajlbaIras()
        {
            try
            {
                dGrid.Items.Refresh();
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string fajlbaIras = JsonSerializer.Serialize(konyvek, options);
                File.WriteAllText("konyvek.json", fajlbaIras);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Konyv ujKonyv = new Konyv(cimTextBox.Text, szerzoTextBox.Text.Split(','), new Kiado(kiadoNevTextBox.Text, int.Parse(kiadoKiadaseveTextBox.Text), kiadoOrszagTextBox.Text), int.Parse(oldalszamTextBox.Text), kategoriakTextBox.Text.Split(','), int.Parse(arTextBox.Text), bool.Parse(elkeszultComboBox.Text));
                konyvek.Add(ujKonyv);
                FajlbaIras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dGrid.SelectedItem is Konyv)
                {
                    var konyv = dGrid.SelectedItem as Konyv;
                    konyvek.Remove(konyv);
                    FajlbaIras();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dGrid.SelectedItem is Konyv)
                {
                    var k = dGrid.SelectedItem as Konyv;
                    cimTextBox.Text = k.cim;
                    szerzoTextBox.Text = string.Join(", ", k.szerzok);
                    kiadoNevTextBox.Text = k.kiado.nev;
                    kiadoKiadaseveTextBox.Text = "" + k.kiado.kiadas_ev;
                    kiadoOrszagTextBox.Text = k.kiado.orszag;
                    oldalszamTextBox.Text = "" + k.oldalszam;
                    kategoriakTextBox.Text = string.Join(", ", k.kategoriak);
                    arTextBox.Text = "" + k.ar;
                    elkeszultComboBox.Text = k.elkeszult.ToString().ToLower();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dGrid.SelectedItem is Konyv)
                {
                    var k = dGrid.SelectedItem as Konyv;
                    k.cim = cimTextBox.Text;
                    k.szerzok = szerzoTextBox.Text.Split(',');
                    k.kiado.nev = kiadoNevTextBox.Text;
                    k.kiado.kiadas_ev = int.Parse(kiadoKiadaseveTextBox.Text);
                    k.kiado.orszag = kiadoOrszagTextBox.Text;
                    k.oldalszam = int.Parse(oldalszamTextBox.Text);
                    k.kategoriak = kategoriakTextBox.Text.Split(',');
                    k.ar = int.Parse(arTextBox.Text);
                    k.elkeszult = bool.Parse(elkeszultComboBox.Text);
                    FajlbaIras();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "szerzok" || e.PropertyName == "kategoriak")
            {
                e.Cancel = true;
            }
        }
    }
}
