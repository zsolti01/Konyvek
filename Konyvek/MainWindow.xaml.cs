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
            string konyvekString = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<List<Konyv>>(konyvekString);
            dGrid.ItemsSource = konyvek;
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void FajlbaIras()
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

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            Konyv ujKonyv = new Konyv(cimTextBox.Text, szerzoTextBox.Text.Split(','), new Kiado(kiadoNevTextBox.Text, int.Parse(kiadoKiadaseveTextBox.Text), kiadoOrszagTextBox.Text), int.Parse(oldalszamTextBox.Text), kategoriakTextBox.Text.Split(','), int.Parse(arTextBox.Text), elkeszultComboBox.Text);
            konyvek.Add(ujKonyv);
            FajlbaIras();
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            if (dGrid.SelectedItem is Konyv)
            {
                var konyv = dGrid.SelectedItem as Konyv;
                konyvek.Remove(konyv);
                FajlbaIras();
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
                    elkeszultComboBox.Text = k.elkeszult;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
