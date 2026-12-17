using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pizzarendeleswpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public class Pizza
        { 
            public string Pizzaadatai {get; set;}
            public int Ár {get; set; }
            public int Kalória {get; set; }
            public int Fehérje { get; set; }
           public int Szénhidrát { get; set; }

            public Pizza(string pizzaadatai,int ar,int kaloria,int feherje,int szenhidrat)
            {
                Pizzaadatai = pizzaadatai;
                this.Ár = ar;
                this.Kalória = kaloria;
                this.Fehérje = feherje;
                this.Szénhidrát = szenhidrat;
            }
        }
        public List<Pizza> pizzák = new List<Pizza>();

        private void hozzaad(object sender, RoutedEventArgs e)
        {
            string tetel = "";
            int ar = 0;
            int kaloria = 0;
            int feherje = 0;
            int szenhidrat = 0;
            if (m27.IsChecked == true)
            {
                tetel += "27cm-es pizza ";
                ar += 2000;
                kaloria += 1500;
                feherje += 50;
                szenhidrat += 200;
            }
            else if (m32.IsChecked == true)
            {
                tetel += "32cm-es pizza ";
                ar += 4000;
                kaloria += 2000;
                feherje += 80;
                szenhidrat += 300;
            }
            else if (m50.IsChecked == true)
            {
                tetel += "50cm-es pizza ";
                ar += 6000;
                kaloria += 3000;
                feherje += 120;
                szenhidrat += 400;
            }
            else
                tetel += "Nincs pizza méret kiválasztva.";
            tetel += " " +alap.Text + " alap, ";
            if (sajt.IsChecked == true)
            {
                tetel += "extra sajttal";
                ar += 500;
                kaloria += 200;
                feherje += 10;
                szenhidrat += 10;
            }
            if (udito.IsChecked == true)
            {
                ar += 500;
                kaloria += 150;
                feherje += 5;
                szenhidrat += 30;

            }
            if (laktoz.IsChecked == true)
            {
                ar += 1000;
                kaloria += 100;
                feherje += 5;
                szenhidrat += 20;
            }

            pizzák.Add(new Pizza(tetel,ar,kaloria,feherje,szenhidrat));
            dataGrid.ItemsSource = pizzák;
            dataGrid.Items.Refresh();
        }

        private void rendelesLead(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rendelés leadva!");
            pizzák.Clear();
            dataGrid.Items.Refresh();
        }

        private void rendelestorlese(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rendelés törölve!");
            pizzák.Clear();
            dataGrid.Items.Refresh();
        }
    }
}