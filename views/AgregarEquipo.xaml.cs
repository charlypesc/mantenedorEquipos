using MantenedorEquipos.clases;
using MantenedorEquipos.RepoStatic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MantenedorEquipos.views
{
    /// <summary>
    /// Lógica de interacción para AgregarEquipo.xaml
    /// </summary>
    public partial class AgregarEquipo : Window
    {
        public AgregarEquipo()
        {
            InitializeComponent();
        }

        private void textBoxCantidadJugadores_PreviewTxt(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxNombreEquipo.Text))
            {
                MessageBox.Show("El nombre del equipo es obligatorio.", "Advertencia");
                return;
            }

            Equipo nuevoEquipo = new Equipo(
                textBoxNombreEquipo.Text,
                int.Parse(textBoxCantidadJugadores.Text),
                textBoxNombreDT.Text,
                textBoxTipoEquipo.Text,
                textBoxCapitanEquipo.Text,
                checkBoxTieneSub21.IsChecked == true
            );

            RepositorioEquipos.ListaEquipos.Add(nuevoEquipo);
            MessageBox.Show("Equipo guardado correctamente.");
            this.Close();
        }
    }
}
