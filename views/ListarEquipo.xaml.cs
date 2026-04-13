using MantenedorEquipos.clases;
using MantenedorEquipos.RepoStatic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    /// Lógica de interacción para ListarEquipo.xaml
    /// </summary>
    public partial class ListarEquipo : Window
    {
        public ListarEquipo()
        {
            InitializeComponent();
            loadTable();
        }
        private void loadTable()
        {
            dataGridEquipos.ItemsSource = null;
            dataGridEquipos.ItemsSource = RepositorioEquipos.ListaEquipos;
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Equipo equipoSeleccionado = btn.Tag as Equipo;

            if (equipoSeleccionado != null)
            {
                RepositorioEquipos.ListaEquipos.Remove(equipoSeleccionado);
                loadTable();
                MessageBox.Show("Equipo eliminado.");
            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Equipo equipoSeleccionado = btn.Tag as Equipo;

            if (equipoSeleccionado != null)
            {
                
                //Actualizar ventanaActualizar = new Actualizar(equipoSeleccionado);
                //sventanaActualizar.ShowDialog();
                loadTable(); // refresca al volver
            }
        }
        }
    }


