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

            public Pizza(string pizzaadatai,int ar)
            {
                Pizzaadatai = pizzaadatai;
                this.Ár = ar;
            }
        }
        public List<Pizza> pizzák = new List<Pizza>();

        private void hozzaad(object sender, RoutedEventArgs e)
        {
            string tetel = "";
            int ar = 0;
            if (m27.IsChecked == true)
            {
                tetel += "27cm-es pizza ";
                ar += 2000;
            }
            else if (m32.IsChecked == true)
            {
                tetel += "32cm-es pizza ";
                ar += 4000;
            }
            else if (m50.IsChecked == true)
            {
                tetel += "50cm-es pizza ";
                ar += 6000;
            }
            else
                tetel += "Nincs pizza méret kiválasztva.";
            tetel += " " +alap.Text + " alap, ";
            if (sajt.IsChecked == true)
            {
                tetel += "extra sajttal";
                ar += 500;
            }

            pizzák.Add(new Pizza(tetel,ar));
            dataGrid.ItemsSource = pizzák;
            dataGrid.Items.Refresh();
        }

        private void rendelesLead(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rendelés leadva!");
            pizzák.Clear();
            dataGrid.Items.Refresh();
        }
    }
}