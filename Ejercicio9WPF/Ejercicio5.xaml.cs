using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;

namespace Ejercicio9WPF
{
    public partial class Ejercicio5 : Window
    {
        public Ejercicio5()
        {
            InitializeComponent();
        }

        // Abre el enlace en el navegador predeterminado
        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}
