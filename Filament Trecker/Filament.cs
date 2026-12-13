using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;




    namespace Filament_Trecker
    {
        public class Filament
        {
            public string Name { get; set; }
            public string Material { get; set; }
            public string Type { get; set; }
            public string Color { get; set; }
            public double Price { get; set; }
            public double FullWeight { get; set; }
            public double LeftWeight { get; set; }
            public DateTime? LastDried { get; set; }
        }
    }
