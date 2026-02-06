using System.Windows;

namespace DefineVehicleClassApp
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



        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Vehicle vehicle = new Vehicle(                
                VehicleNameTB.Text,
                 VehicleModelTB.Text,
                 int.TryParse(VehicleYearTB.Text, out int year) ? year : 0
             );            
            VehiclesListBox.Items.Add(vehicle);
            VehicleNameTB.Clear();
            VehicleModelTB.Clear();
            VehicleYearTB.Clear();
        }
    }

    public class Vehicle
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public Vehicle(string make, string model, int year)
        {
            Make = make;
            Model = model;
            Year = year;
        }
        public override string ToString()
        {
            return $"{Year} {Make} {Model}";
        }
    }
}