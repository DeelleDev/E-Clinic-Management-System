
using Clinic.DBModels;
using Clinic.RegistryPages.Records;

using Clinic.Views.Admin.SecondaryWindows;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Clinic.Views.Registry
{
    /// <summary>
    /// Логика взаимодействия для ServicesRegistryPage.xaml
    /// </summary>
    public partial class ServicesRegistryPage : Page
    {
        public ObservableCollection<Service> Serviceses { get; set; } = new ObservableCollection<Service>();

        public ServicesRegistryPage()
        {
            InitializeComponent();
            DataContext = this;
            RefreshServices();
            RefreshCriteria();
        }

		public void RefreshServices()
        {
            if (((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content != null && ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content != null)
            {
                string searchText = searchTextBox.Text.ToLower();
                string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content.ToString();
                bool ascendingOrder = ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content.ToString() == "За зростанням";

                var selectedSpecialties = specialtiesListBox.SelectedItems.Cast<string>().ToList();
                var selectedCategories = categoriesListBox.SelectedItems.Cast<string>().ToList();

                Serviceses.Clear();
                using (var context = new ClinicContext())
                {
                    var newServices = new ObservableCollection<Service>(context.Services
                        .Include(serv => serv.SpecialtyServices)
                        .ThenInclude(ss => ss.SpecialtyServiceNavigation)
                        .Where(serv =>
                            (string.IsNullOrEmpty(searchText) ||
                            serv.Name.ToLower().Contains(searchText) ||
                            serv.Category.ToLower().Contains(searchText) ||
                            serv.Description.Contains(searchText) ||
                            serv.SpecialtyServices.Any(ss => ss.ServiceSpecialty.Name.ToLower().Contains(searchText)))
                            && (!selectedSpecialties.Any() || serv.SpecialtyServices.Any(ss => selectedSpecialties.Contains(ss.SpecialtyServiceNavigation.Name)))
                                && (!selectedCategories.Any() || selectedCategories.Contains(serv.Category)))
                        .OrderByProperty(sortCriteria switch
                        {
                            "ID" => nameof(Service.ServiceId),
                            "Назвою" => nameof(Service.Name),
                            "Категорією" => nameof(Service.Category),
                            "Вартістю" => nameof(Service.Cost),
                            _ => nameof(Service.ServiceId), // Значення за замовчуванням для сортування
                        }, ascendingOrder)

                        .ToList());


                    foreach (var service in newServices)
                    {
                        Serviceses.Add(service);
                    }

                }
            }
        }


        private void RefreshCriteria()
        {
            using (var context = new ClinicContext())
            {
                specialtiesListBox.Items.Clear();
                var specialtiesCriteria = context.SpecialtyServices.Select(serv => serv.SpecialtyServiceNavigation.Name).Distinct().ToList();
                foreach (string? criteria in specialtiesCriteria)
                {
                    specialtiesListBox.Items.Add(criteria);
                }

                categoriesListBox.Items.Clear();
                var departmentsCriteria = context.Services.Select(serv => serv.Category).Distinct().ToList();
                foreach (string? criteria in departmentsCriteria)
                {
                    categoriesListBox.Items.Add(criteria);
                }
            }
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshServices();
        }
        private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshServices();
        }

        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshServices();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            searchTextBox.Text = string.Empty;
            sortOrderComboBox.SelectedIndex = 0;
            sortCriteriaComboBox.SelectedIndex = 0;
            specialtiesListBox.SelectedItems.Clear();
            categoriesListBox.SelectedItems.Clear();
            RefreshCriteria();
            RefreshServices();
        }

		private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			Grid senderGrid = sender as Grid;

			Service Service = (Service)(senderGrid.DataContext);
			MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
			if (mainWindow != null) 
            {
				mainWindow.RecordsPage.ClearFields();
				mainWindow.RecordsPage.searchTextBox.Text = Service.Name;

				mainWindow.Frame.NavigationService.Navigate(mainWindow.RecordsPage);
				mainWindow.Label.Content = "Запис пацієнтів";
			}
		}
		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Serviceses);
		}
	}
}
