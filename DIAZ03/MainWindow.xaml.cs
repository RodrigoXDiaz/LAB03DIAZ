// MainWindow.xaml.cs
using LAB03DIAZ;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DIAZ03wpf
{
    public partial class MainWindow : Window
    {
        private StudentRepository _repo = new StudentRepository();
        private List<Student> _allStudents;

        public MainWindow()
        {
            InitializeComponent();
            _allStudents = _repo.GetStudentsDisconnected(); // Obtener los datos al inicio
            dgStudents.ItemsSource = _allStudents; // Mostrar todos los estudiantes
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                // Si el campo de búsqueda está vacío, muestra todos los estudiantes
                dgStudents.ItemsSource = _allStudents;
            }
            else
            {
                // Filtra la lista de estudiantes por nombre
                var filteredStudents = _allStudents.Where(s => s.Name.ToLower().Contains(searchText.ToLower())).ToList();
                dgStudents.ItemsSource = filteredStudents;
            }
        }
    }
}