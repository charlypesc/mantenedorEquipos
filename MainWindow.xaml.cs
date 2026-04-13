using MantenedorEquipos.views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MantenedorEquipos
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void menuItemAgregar_Click(object sender, RoutedEventArgs e)
        {
            AgregarEquipo winwodwAgregar = new AgregarEquipo();
            winwodwAgregar.ShowDialog();
        }

        private void menuItemListarTodos_Click(object sender, RoutedEventArgs e)
        {
            ListarEquipo windowListar = new ListarEquipo();
            windowListar.ShowDialog();
        }

        private void menuItemAcercaDe_Click(object sender, RoutedEventArgs e)
        {
            AcercaDe windowAcercaDe = new AcercaDe();
            windowAcercaDe.ShowDialog();
        }
    }
}