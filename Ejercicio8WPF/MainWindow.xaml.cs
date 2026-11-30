using System.Windows;
using System.Windows.Controls;

namespace Ejercicio8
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
                _   => new Ejercicio5()
            };
            ventana.Show();
        }
    }
}
