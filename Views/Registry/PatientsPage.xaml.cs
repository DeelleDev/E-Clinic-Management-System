using Clinic.DBModels;

using Clinic.Views.Admin.SecondaryWindows;
using Clinic.Views.Registry.SecondaryWindows;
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
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Registry
{
    /// <summary>
    /// Логика взаимодействия для PatientsPage.xaml
    /// </summary>
    public partial class PatientsPage : Page
	{
		private Employee employee;

		public ObservableCollection<Patient> Patients { get; set; } = new ObservableCollection<Patient>();

		public PatientsPage(Employee employee)
		{
			InitializeComponent();
			DataContext = this;
			RefreshPatients();
			this.employee = employee;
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
		private void AddButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{



			PatientWindow addPatientWindow = new PatientWindow();


			if (addPatientWindow.ShowDialog() == true)
			{
				string lastName = addPatientWindow.LastName;
				string firstName = addPatientWindow.FirstName;
				string middleName = addPatientWindow.MiddleName;
				DateOnly dateOfBirth = addPatientWindow.DateOfBirth;
				string address = addPatientWindow.Address;
				string email = addPatientWindow.Email;
				string phone = addPatientWindow.Phone;


				using (var context = new ClinicContext())
				{

					Patient newPatient = new Patient
					{
						LastName = lastName,
						FirstName = firstName,
						MiddleName = middleName,
						DateOfBirth = dateOfBirth,
						Address = address,
						Email = email,
						Phone = phone
					};

					// Додавання працівника до контексту бази даних та збереження змін
					context.Patients.Add(newPatient);
					context.SaveChanges();


					MedicalCard newMedicalCard = new MedicalCard
					{
						MedicalCardPatientId = newPatient.PatientId,
						CreationDate = DateOnly.FromDateTime(DateTime.Today)
					};

					context.MedicalCards.Add(newMedicalCard);

					context.SaveChanges();


				}
				// Додаємо лог
				ActionLog.AddLog(employee.EmployeeId, "Додавання", $"Додано нового пацієнта: {firstName} {lastName}");
				MessageBox.Show("Пацієнта успішно додано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				RefreshPatients();
			}

		}
		private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Patient dataObject = button.DataContext as Patient;


			if (dataObject != null)
			{
				PatientWindow addPatientWindow = new PatientWindow(dataObject);


				if (addPatientWindow.ShowDialog() == true)
				{
					string lastName = addPatientWindow.LastName;
					string firstName = addPatientWindow.FirstName;
					string middleName = addPatientWindow.MiddleName;
					DateOnly dateOfBirth = addPatientWindow.DateOfBirth;
					string address = addPatientWindow.Address;
					string email = addPatientWindow.Email;
					string phone = addPatientWindow.Phone;


					using (var context = new ClinicContext())
					{

						var existingEmployee = context.Patients.FirstOrDefault(t => t.PatientId == dataObject.PatientId);


						existingEmployee.LastName = lastName;
						existingEmployee.FirstName = firstName;
						existingEmployee.MiddleName = middleName;
						existingEmployee.DateOfBirth = dateOfBirth;
						existingEmployee.Address = address;
						existingEmployee.Email = email;
						existingEmployee.Phone = phone;


						// Зберігаємо зміни в базі даних
						context.SaveChanges();
					}
					ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Змінено дані пацієнта: {firstName} {lastName}");
					MessageBox.Show("Пацієнта успішно відредаговано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshPatients();
				}
			}


		}
		private void DeleteButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Patient dataObject = button.DataContext as Patient;
			if (dataObject != null) {
				// Попередження перед видаленням
				MessageBoxResult result = MessageBox.Show($"Ви впевнені, що хочете видалити пацієнта '{dataObject.FullName}'?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
				bool hasAppointments;
				bool hasMedcardAppointments;
				using (var context = new ClinicContext())
				{
					hasAppointments = context.Appointments.Any(app => app.AppointmentPatientId == dataObject.PatientId);
					MedicalCard medicalCard = context.MedicalCards.Where(mc => mc.MedicalCardPatientId == dataObject.PatientId).FirstOrDefault();
					hasMedcardAppointments = context.Appointments.Any(app => app.AppointmentMedicalCardId == medicalCard.MedicalCardId);

					if (!hasAppointments && !hasMedcardAppointments)
					{
						// Видалення пацієнта та його медичної картки
						context.Patients.Remove(dataObject);
						context.MedicalCards.Remove(medicalCard);

						context.SaveChanges();
					}
					else
					{
						MessageBox.Show("Неможливо видалити пацієнта, оскільки він має записи.");
						return;
					}
				}

				ActionLog.AddLog(employee.EmployeeId, "Видалення", $"Видалено пацієнта: {dataObject.FirstName} {dataObject.LastName}");
				MessageBox.Show("Пацієнта успішно видалено.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				RefreshPatients();
			}
		}

	
		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Patients);
		}
	}
}
