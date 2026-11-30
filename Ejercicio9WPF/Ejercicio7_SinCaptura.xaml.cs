using System.Windows;

namespace Ejercicio9WPF
{
    public partial class Ejercicio7_SinCaptura : Window
    {
        public Ejercicio7_SinCaptura()
        {
            InitializeComponent();
        }

        // La excepción no se captura: la aplicación se cierra de forma abrupta
        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            int[] numeros = new int[3];
            numeros[5] = 10; // IndexOutOfRangeException
        }
    }
}
