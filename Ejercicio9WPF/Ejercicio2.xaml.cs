using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ejercicio9WPF
{
    public partial class Ejercicio2 : Window
    {
        public Ejercicio2()
        {
            InitializeComponent();

            // Grid contenedor
            Grid grid = new Grid();

            // Botón con letra en negrita
            Button boton = new Button
            {
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(10)
            };

            // WrapPanel con los tres TextBlock
            WrapPanel panel = new WrapPanel();
            panel.Children.Add(new TextBlock { Text = "Texto verde ", Foreground = Brushes.Green });
            panel.Children.Add(new TextBlock { Text = "Texto azul ", Foreground = Brushes.Blue });
            panel.Children.Add(new TextBlock { Text = "Texto sin formato" });

            boton.Content = panel;
            grid.Children.Add(boton);
            this.Content = grid;
        }
    }
}
