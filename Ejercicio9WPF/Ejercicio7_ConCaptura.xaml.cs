using System;
using System.Windows;

namespace Ejercicio9WPF
{
    public partial class Ejercicio7_ConCaptura : Window
    {
        public Ejercicio7_ConCaptura()
        {
            InitializeComponent();
        }

        // La excepción se captura con try/catch: la aplicación sigue funcionando
        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] numeros = new int[3];
                numeros[5] = 10; // IndexOutOfRangeException
            }
            catch (IndexOutOfRangeException ex)
            {
                MessageBox.Show("Excepción capturada: " + ex.Message,
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
