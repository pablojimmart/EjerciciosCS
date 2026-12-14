using System.Windows;
using System.Windows.Controls;
using Cinekistan.Database;
using Cinekistan.Models;

namespace Cinekistan
{
    public partial class Ejercicio14 : Window
    {
        private const string Todos = "Todos";

        public Ejercicio14()
        {
            InitializeComponent();
            Db.Inicializar();
            ActualizarPrecio();
            Estado_Checked(this, null);
            CargarFormatos();
            CargarPeliculas();
        }

        // ---------- Formato y precio ----------

        private void Formato_Checked(object sender, RoutedEventArgs e)
        {
            ActualizarPrecio();
        }

        private string FormatoSeleccionado()
        {
            if (rbDvd?.IsChecked == true) return "DVD";
            if (rbBluray?.IsChecked == true) return "Blu-ray";
            return "Streaming";
        }

        private double PrecioDe(string formato)
        {
            switch (formato)
            {
                case "DVD": return 9.99;
                case "Blu-ray": return 14.99;
                default: return 3.99;
            }
        }

        private void ActualizarPrecio()
        {
            // Durante InitializeComponent el TextBlock todavía no existe
            if (txtPrecio == null) return;
            txtPrecio.Text = "Precio: " + PrecioDe(FormatoSeleccionado()).ToString("0.00") + " €";
        }

        // ---------- Estado ----------

        private void Estado_Checked(object sender, RoutedEventArgs e)
        {
            // Si la película está pendiente todavía no tiene sentido ponerle nota
            if (sliderNota == null) return;
            bool vista = rbVista.IsChecked == true;
            sliderNota.IsEnabled = vista;
            txtNota.IsEnabled = vista;
            if (!vista) sliderNota.Value = 0;
        }

        private string EstadoSeleccionado()
        {
            return rbVista.IsChecked == true ? "Vista" : "Pendiente";
        }

        // ---------- Listados ----------

        private void CargarPeliculas()
        {
            string formato = lstFormatos.SelectedItem as string;
            if (string.IsNullOrEmpty(formato) || formato == Todos)
                lstPeliculas.ItemsSource = PeliculaDb.ObtenerTodas();
            else
                lstPeliculas.ItemsSource = PeliculaDb.ObtenerPorFormato(formato);
        }

        private void CargarFormatos()
        {
            string seleccionado = lstFormatos.SelectedItem as string;
            var formatos = new List<string> { Todos };
            formatos.AddRange(PeliculaDb.ObtenerFormatos());
            lstFormatos.ItemsSource = formatos;
            lstFormatos.SelectedItem = formatos.Contains(seleccionado) ? seleccionado : Todos;
        }

        private void lstFormatos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CargarPeliculas();
        }

        // Al seleccionar una película se muestran sus datos en el formulario
        private void lstPeliculas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstPeliculas.SelectedItem is Pelicula p)
            {
                txtTitulo.Text = p.Titulo;
                txtDirector.Text = p.Director;
                txtAnio.Text = p.Anio.ToString();
                txtPin.Password = p.Pin;
                txtPin2.Password = p.Pin;
                rbStreaming.IsChecked = p.Formato == "Streaming";
                rbDvd.IsChecked = p.Formato == "DVD";
                rbBluray.IsChecked = p.Formato == "Blu-ray";
                rbVista.IsChecked = p.Estado == "Vista";
                rbPendiente.IsChecked = p.Estado != "Vista";
                sliderNota.Value = p.Nota;
                btnEliminar.IsEnabled = true;
            }
            else
            {
                btnEliminar.IsEnabled = false;
            }
        }

        // ---------- Confirmación ----------

        private void chkConfirmar_Checked(object sender, RoutedEventArgs e)
        {
            btnAnadir.IsEnabled = true;
        }

        private void chkConfirmar_Unchecked(object sender, RoutedEventArgs e)
        {
            btnAnadir.IsEnabled = false;
        }

        // ---------- Botones ----------

        // Insertar nueva película en SQLite
        private void btnAnadir_Click(object sender, RoutedEventArgs e)
        {
            string titulo = txtTitulo.Text.Trim();
            string director = txtDirector.Text.Trim();

            if (titulo == "" || director == "")
            {
                MessageBox.Show("El título y el director son obligatorios.", "Datos incompletos",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int anio) || anio < 1888 || anio > DateTime.Now.Year)
            {
                MessageBox.Show("Introduce un año válido (entre 1888 y " + DateTime.Now.Year + ").", "Año incorrecto",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (txtPin.Password == "" || txtPin.Password != txtPin2.Password)
            {
                MessageBox.Show("Los dos PIN deben coincidir y no pueden estar vacíos.", "PIN incorrecto",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string formato = FormatoSeleccionado();
            var pelicula = new Pelicula
            {
                Titulo = titulo,
                Director = director,
                Anio = anio,
                Pin = txtPin.Password,
                Formato = formato,
                Precio = PrecioDe(formato),
                Estado = EstadoSeleccionado(),
                Nota = (int)sliderNota.Value
            };

            PeliculaDb.Insertar(pelicula);
            MessageBox.Show("«" + titulo + "» se ha añadido a tu filmografía.", "Película añadida",
                MessageBoxButton.OK, MessageBoxImage.Information);

            CargarFormatos();
            CargarPeliculas();
            LimpiarFormulario();
        }

        // Eliminar la película seleccionada
        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (lstPeliculas.SelectedItem is not Pelicula p) return;

            var respuesta = MessageBox.Show("¿Seguro que quieres eliminar «" + p.Titulo + "»?", "Eliminar película",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (respuesta != MessageBoxResult.Yes) return;

            PeliculaDb.Eliminar(p.Id);
            CargarFormatos();
            CargarPeliculas();
            LimpiarFormulario();
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            lstPeliculas.SelectedItem = null;
            txtTitulo.Clear();
            txtDirector.Clear();
            txtAnio.Clear();
            txtPin.Clear();
            txtPin2.Clear();
            rbStreaming.IsChecked = true;
            rbPendiente.IsChecked = true;
            sliderNota.Value = 0;
            chkConfirmar.IsChecked = false;
            btnEliminar.IsEnabled = false;
            txtTitulo.Focus();
        }
    }
}
