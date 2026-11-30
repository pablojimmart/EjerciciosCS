using System.Windows;

namespace Ejercicio9WPF
{
    public partial class Ejercicio9 : Window
    {
        public Ejercicio9()
        {
            InitializeComponent();
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Email: contacto@ejemplo.com\nTeléfono: 600 000 000",
                            "Información de contacto");
        }
    }
}
