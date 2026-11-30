using System.Windows;
using System.Windows.Controls;

namespace Ejercicio9WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Abrir_Click(object sender, RoutedEventArgs e)
        {
            Window ventana = ((Button)sender).Tag switch
            {
                "1" => new Ejercicio1(),
                "2" => new Ejercicio2(),
                "3" => new Ejercicio3(),
                "4" => new Ejercicio4(),
                "5" => new Ejercicio5(),
                "6" => new Ejercicio6(),
                "7a" => new Ejercicio7_SinCaptura(),
                "7b" => new Ejercicio7_ConCaptura(),
                "8" => new Ejercicio8(),
                _   => new Ejercicio9()
            };
            ventana.Show();
        }
    }
}
