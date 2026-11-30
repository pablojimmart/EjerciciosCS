using System.Windows;

namespace Ejercicio9WPF
{
    public partial class Ejercicio3 : Window
    {
        public Ejercicio3()
        {
            InitializeComponent();
        }

        // 1º se ejecuta el manejador del botón
        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Has hecho clic en el botón.");
            // No ponemos e.Handled = true, así el evento sigue subiendo al StackPanel
        }

        // 2º el evento sube (bubbling) hasta el StackPanel contenedor
        private void StackPanel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Evento Button.Click (bubbling): el evento se lanza en el botón " +
                            "y después sube por el árbol de elementos hasta sus contenedores, " +
                            "en este caso el StackPanel, salvo que se marque e.Handled = true.");
        }
    }
}
