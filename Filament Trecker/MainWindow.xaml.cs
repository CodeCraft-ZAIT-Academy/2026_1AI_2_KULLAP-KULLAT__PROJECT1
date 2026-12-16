using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Filament_Trecker
{

    public partial class MainWindow : Window
    {
        List<Filament> filaments = new List<Filament>();
        public MainWindow()
        {
            InitializeComponent();
            ListZoznam.ItemsSource = filaments;
            NacitajFarby();
        }



        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtboxBrand.Text)
           && !string.IsNullOrWhiteSpace(txtPrice.Text) 
           &&  !string.IsNullOrWhiteSpace(txtLeftSpool.Text) &&
           cmbMaterial.SelectedItem is not null &&
             cmbType.SelectedItem is not null)
            {
                string Nazov = txtboxBrand.Text;
                string Matros = (cmbMaterial.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;
                string tip = (cmbType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? cmbType.SelectedItem?.ToString() ?? string.Empty;
                int leftweight = int.Parse(txtLeftSpool.Text);
                double price = double.Parse(txtPrice.Text);

                Filament newfilament = new Filament
                {
                    Name = Nazov,
                    Material = Matros,
                    Type = tip,
                    LeftWeight =leftweight,
                    Price=price,
                    LastDried = dpLastDried.SelectedDate,
                };
                filaments.Add(newfilament);
                ListZoznam.Items.Refresh();
                   
                


            }else
            {
                MessageBox.Show("Nemas vyplnene vsetky udaje!");
            }
        }

        
        
       
        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListZoznam.SelectedItem is Filament vybranyFilament)
            {
                txtboxBrand.Text = vybranyFilament.Name;
                
                
            }
        }

        private void cmbMaterial_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { 

            string zvolenyMaterial = ((ComboBoxItem)cmbMaterial.SelectedItem).Content.ToString();

            if (zvolenyMaterial.Contains("pla", StringComparison.OrdinalIgnoreCase))
            {
                cmbType.Items.Clear();
                
                cmbType.Items.Add("Pla");
                cmbType.Items.Add("Pla+");
                cmbType.Items.Add("Matte Pla");
                cmbType.Items.Add("Silk Pla");
                cmbType.Items.Add("Rapid Pla");
                cmbType.Items.Refresh();

            }
            else if (zvolenyMaterial.Contains("petg", StringComparison.OrdinalIgnoreCase))
            {
                cmbType.Items.Clear();

                cmbType.Items.Add("Petg");
                cmbType.Items.Add("Petg-CF");
                cmbType.Items.Add("Transparent petg");
                cmbType.Items.Refresh();
            }
            else if (zvolenyMaterial.Contains("abs", StringComparison.OrdinalIgnoreCase))
            {
                cmbType.Items.Clear();

                cmbType.Items.Add("ABS+");
                cmbType.Items.Add("ABS CF");
                cmbType.Items.Refresh();
            }
            else if (zvolenyMaterial.Contains("tpu", StringComparison.OrdinalIgnoreCase))
            {
                cmbType.Items.Clear();

                cmbType.Items.Add("TPU 95A");
                cmbType.Items.Add("TPU 85A");
                cmbType.Items.Refresh();
            }

            

           
        }

        private void txtLeftSpool_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (ListZoznam.SelectedItem is Filament vybranyFilament)
            {
                filaments.Remove(vybranyFilament);
                ListZoznam.Items.Refresh();
            }
        }
        
        public List<ColorOption> _farby = new();

        public void NacitajFarby()
        {
            string colors_json = @"C:\Users\xenox\source\Dual\Filament Trecker\Filament Trecker\colors.json";

            if (File.Exists(colors_json))
            {
                string json = File.ReadAllText(colors_json);
                _farby = JsonSerializer.Deserialize<List<ColorOption>>(json) ?? new List<ColorOption>();
                ColorComboBox.ItemsSource = _farby.Select(f => f.Name).ToList();
            }
        }

        public void AktualizujStvorcek(string text)
        {
            var najdena = _farby.FirstOrDefault(f =>
                f.Name.Equals(text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (najdena != null)
            {
                ColorSquare.Background = (Brush)new BrushConverter().ConvertFromString(najdena.Hex)!;
            }
            else
            {
                ColorSquare.Background = Brushes.Transparent;
            }
        }

        public void ColorComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            AktualizujStvorcek(ColorComboBox.Text);

            var zoznam = CollectionViewSource.GetDefaultView(ColorComboBox.ItemsSource);
            if (zoznam == null) return;

            string hladanyText = ColorComboBox.Text;

            zoznam.Filter = polozka =>
                string.IsNullOrWhiteSpace(hladanyText) ||
                polozka.ToString()!.Contains(hladanyText, StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(hladanyText))
            {
                ColorComboBox.IsDropDownOpen = true;
            }
        }

        private void ComboBoxItem_Selected(object sender, RoutedEventArgs e)
        {

        }
    }
}



      