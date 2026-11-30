using System.Windows;
using System.Windows.Input;

namespace Ejercicio8
{
    public partial class Ejercicio5 : Window
    {
        public Ejercicio5()
        {
            InitializeComponent();
        }

        // Botón 1: evento Click
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Evento Button.Click - Un evento de acción directa");
        }

        // Botón 2: evento MouseEnter
        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Evento MouseEnter - Detecta cuando el ratón entra en el botón");
        }

        // Botón 3: evento MouseRightButtonDown
        private void Button_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Evento Button_MouseRightButtonDown - Un evento de clic específico con el botón derecho");
        }
    }
}
