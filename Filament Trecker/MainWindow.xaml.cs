using System.IO;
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

namespace Filament_Trecker
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string filename = @"C:\Users\tomas\Documents\Duál\Pireli.gcode";
        public MainWindow()
        {
            InitializeComponent();
            string filename = @"C:\Users\tomas\Documents\Duál\Pireli.gcode";
            string textGcode = File.ReadAllText(filename);
            double F1Minushodnota1 = 0;
            double F1Minushodnota2 = 0;
            double F1Minushodnota3 = 0;
            double F1Minushodnota4 = 0;
            double F1Minushodnota5 = 0;
            double F1Minushodnota6 = 0;
            if (textGcode.Contains("filament used [g] ="))
            {
                int zaciatok = textGcode.IndexOf("filament used [g] =") + "filament used [g] =".Length;
                int koniec = textGcode.IndexOf('\n', zaciatok);

                string riadokCisel = textGcode.Substring(zaciatok, koniec - zaciatok);
                string[] kusky = riadokCisel.Split(',');

                F1Minushodnota1 = double.Parse(kusky[0].Trim());
                F1Minushodnota2 = double.Parse(kusky[1].Trim());
                F1Minushodnota3 = double.Parse(kusky[2].Trim());
                F1Minushodnota4 = double.Parse(kusky[3].Trim());
                F1Minushodnota5 = double.Parse(kusky[4].Trim());
                F1Minushodnota6 = double.Parse(kusky[5].Trim());
            }
          
        }
        public Filament filament = new Filament();
        
        List<Filament> filaments = new List<Filament>();

        




        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
