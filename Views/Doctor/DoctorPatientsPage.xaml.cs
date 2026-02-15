using Clinic.DBModels;
using Clinic.Doctor.Medcard;

using Clinic.RegistryPages.Records;

using Clinic.Views.Doctor.SecondaryWindows;
using Clinic.Views.Registry.SecondaryWindows;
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
using Button = System.Windows.Controls.Button;

namespace Clinic.Views.Doctor
{
    /// <summary>
    /// Логика взаимодействия для DoctorPatientsPage.xaml
    /// </summary>
    public partial class DoctorPatientsPage : Page
	{
		public ObservableCollection<Patient> Patients { get; set; } = new ObservableCollection<Patient>();

		public DoctorPatientsPage()
		{
			InitializeComponent();
			DataContext = this;
			RefreshPatients();
		}

		public void RefreshPatients()
		{
			if (((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content != null && ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content != null)
			{
				string searchText = searchTextBox.Text.ToLower();
				string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content.ToString();
				bool ascendingOrder = ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content.ToString() == "За зростанням";

				Patients.Clear();
				using (var context = new ClinicContext())
				{
					var newPatients = new ObservableCollection<Patient>(context.Patients
						.Where(pat =>
							string.IsNullOrEmpty(searchText) ||
							pat.LastName.ToLower().Contains(searchText) ||
							pat.FirstName.ToLower().Contains(searchText) ||
							pat.MiddleName.ToLower().Contains(searchText) ||
							pat.Address.ToLower().Contains(searchText) ||
							pat.Email.ToLower().Contains(searchText) ||
							pat.Phone.ToLower().Contains(searchText))
						.OrderByProperty(sortCriteria switch
						{
							"ID" => nameof(Patient.PatientId),
							"Прізвищем" => nameof(Patient.LastName),
							_ => nameof(Patient.PatientId) // Значення за замовчуванням для сортування
						}, ascendingOrder))
						.ToList();


					foreach (var patient in newPatients)
					{
						Patients.Add(patient);
					}

				}
			}
		}


		private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshPatients();
		}

		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			RefreshPatients();
		}

		private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			searchTextBox.Text = string.Empty;
			sortOrderComboBox.SelectedIndex = 0;
			sortCriteriaComboBox.SelectedIndex = 0;
			RefreshPatients();
		}
		private void ViewButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Patient dataObject = button.DataContext as Patient;
			if (dataObject != null)
			{
				MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
				if (mainWindow != null)
				{
					MedcardPage medcardPage = new MedcardPage(this, dataObject, mainWindow.Employee);
					mainWindow.Frame.NavigationService.Navigate(medcardPage);
					mainWindow.Label.Content = "Медична карта";
				}
			}
		}
		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Patients);
		}
	}
}