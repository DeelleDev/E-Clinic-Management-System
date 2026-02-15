using Clinic.DBModels;
using Clinic.Doctor.Medcard;

using Clinic.RegistryPages.Records;

using Clinic.Views.Doctor.SecondaryWindows;
using Clinic.Views.Registry.SecondaryWindows;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Reflection.Metadata.Ecma335;
using System.Windows;
using System.Windows.Controls;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;
using Page = System.Windows.Controls.Page;

namespace Clinic.Views.Registry
{
    /// <summary>
    /// Логика взаимодействия для ListRecordsPage.xaml
    /// </summary>
    public partial class ListRecordsPage : Page
	{
		private Employee employee;

		public ObservableCollection<Appointment> Appointments { get; set; } = new ObservableCollection<Appointment>();

		public ListRecordsPage(Employee employee)
		{
			InitializeComponent();
			DataContext = this;
			datePicker1.SelectedDate = DateTime.MinValue;
			datePicker2.SelectedDate = DateTime.MaxValue;
			RefreshRecords();
			RefreshCriteria();
			this.employee = employee;
		}

		public void RefreshRecords()
		{
			if (((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content != null && ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content != null)
			{
				string searchText = searchTextBox.Text.ToLower();
				string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content.ToString();
				bool ascendingOrder = ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content.ToString() == "За зростанням";

				var selectedSpecialties = specialtiesListBox.SelectedItems.Cast<string>().ToList();
				var selectedServices = servicesListBox.SelectedItems.Cast<string>().ToList();
				var selectedStatus = statusListBox.SelectedItems.Cast<string>().ToList();

				var selectedDepartments = departmentsListBox.SelectedItems.Cast<string>().ToList();
				DateOnly dateTime1 = new DateOnly(datePicker1.SelectedDate.Value.Year, datePicker1.SelectedDate.Value.Month, datePicker1.SelectedDate.Value.Day);
				DateOnly dateTime2 = new DateOnly(datePicker2.SelectedDate.Value.Year, datePicker2.SelectedDate.Value.Month, datePicker2.SelectedDate.Value.Day);

				Appointments.Clear();
				List<Appointment> appointments;
				using (var context = new ClinicContext())
				{
					appointments = context.Appointments
						.Include(app => app.AppointmentDiagnoses)
							.ThenInclude(ad => ad.DiagnosisAppointment)
						.Include(app => app.AppointmentServices)
							.ThenInclude(ad => ad.ServiceAppointment)
						.Include(app => app.AppointmentExaminations)
							.ThenInclude(ad => ad.ExaminationAppointment)
						.Include(app => app.AppointmentPatient)
						.Include(app => app.AppointmentMedicalCard)
						.Include(app => app.AppointmentEmployee)
							.ThenInclude(emp => emp.EmployeeSpecialty)
							.ThenInclude(sp => sp.SpecialtyServices)
							.ThenInclude(ss => ss.ServiceSpecialty)
						.Include(app => app.PrescribedMedications)
						.Where(app =>
							((string.IsNullOrEmpty(searchText) ||
							app.AppointmentPatient.LastName.ToLower().Contains(searchText) ||
							app.AppointmentPatient.FirstName.ToLower().Contains(searchText) ||
							app.AppointmentPatient.MiddleName.ToLower().Contains(searchText) ||
							app.AppointmentEmployee.LastName.ToLower().Contains(searchText) ||
							app.AppointmentEmployee.FirstName.ToLower().Contains(searchText) ||
							app.AppointmentEmployee.MiddleName.ToLower().Contains(searchText) ||
							app.AppointmentEmployee.EmployeeSpecialty.Name.ToLower().Contains(searchText) ||
							app.AppointmentEmployee.Department.ToLower().Contains(searchText) ||
							app.Date.ToString().ToLower().Contains(searchText) )&&
							app.AppointmentEmployee.EmployeeSpecialty.SpecialtyServices.Any(ss => ss.ServiceSpecialty.Name.ToLower().Contains(searchText))
							&& (!selectedSpecialties.Any() || selectedSpecialties.Contains(app.AppointmentEmployee.EmployeeSpecialty.Name))
							&& (!selectedServices.Any() || app.AppointmentEmployee.EmployeeSpecialty.SpecialtyServices.Any(ss => selectedServices.Contains(ss.ServiceSpecialty.Name)))
							&& (!selectedStatus.Any() || selectedStatus.Contains(app.Status))
							&& (!selectedDepartments.Any() || selectedDepartments.Contains(app.AppointmentEmployee.Department))
							&& app.Date >= dateTime1 && app.Date <= dateTime2
							&& app.AppointmentEmployee.Active == true))
						.OrderByProperty(sortCriteria switch
						{
							"ID Запису" => nameof(Appointment.AppointmentId),
							"Пацієнтом" => nameof(Appointment.AppointmentPatientId),
							"Лікарем" => nameof(Appointment.AppointmentEmployeeId),
							_ => nameof(Appointment.AppointmentId) // Значення за замовчуванням для сортування
						}, ascendingOrder)
						.OrderByDescending(app => app.Status == "Відмінити")
						.ToList();



				}

				foreach (var appointment in appointments)
				{
					Appointments.Add(appointment);
				}
			}
		}
		private void RefreshCriteria()
		{
			using (var context = new ClinicContext())
			{
				specialtiesListBox.Items.Clear();
				var specialtiesCriteria = context.Employees.Select(emp => emp.EmployeeSpecialty.Name).Distinct().ToList();
				foreach (string? criteria in specialtiesCriteria)
				{
					specialtiesListBox.Items.Add(criteria);
				}

				servicesListBox.Items.Clear();
				var servicesCriteria = context.Services.Select(emp => emp.Name).Distinct().ToList();
				foreach (string? criteria in servicesCriteria)
				{
					servicesListBox.Items.Add(criteria);
				}

				departmentsListBox.Items.Clear();
				var departmentsCriteria = context.Employees.Select(emp => emp.Department).Distinct().ToList();
				foreach (string? criteria in departmentsCriteria)
				{
					departmentsListBox.Items.Add(criteria);
				}

				statusListBox.Items.Clear();
				var statusCriteria = context.Appointments.Select(app => app.Status).Distinct().ToList();
				foreach (string? criteria in statusCriteria)
				{
					statusListBox.Items.Add(criteria);
				}

			}
		}
		private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshRecords();
		}
		private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshRecords();
		}
		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			RefreshRecords();
		}
		private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			ClearFields();
		}

		public void ClearFields()
		{
			searchTextBox.Text = string.Empty;
			sortOrderComboBox.SelectedIndex = 0;
			sortCriteriaComboBox.SelectedIndex = 0;
			specialtiesListBox.SelectedItems.Clear();
			servicesListBox.SelectedItems.Clear();
			departmentsListBox.SelectedItems.Clear();
			statusListBox.SelectedItems.Clear();
			datePicker1.SelectedDate = DateTime.MinValue;
			datePicker2.SelectedDate = DateTime.MaxValue;
			RefreshCriteria();
			RefreshRecords();
		}

		private void AddButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{

			MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
			if (mainWindow != null)
			{
				mainWindow.Frame.NavigationService.Navigate(mainWindow.RecordsPage);
				mainWindow.Label.Content = "Запис пацієнтів";
			}
		}
		private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Appointment dataObject = button.DataContext as Appointment;

			if(dataObject.Status == "Скасовано") { return; }
			SlotWindow addSlotWindow = new SlotWindow(dataObject);

			
			if (addSlotWindow.ShowDialog() == true)
			{

				string status = addSlotWindow.Status;
				List<string> services = addSlotWindow.servicesList;

				using (var context = new ClinicContext())
				{

					var existingAppointment = context.Appointments.FirstOrDefault(t => t.AppointmentId == dataObject.AppointmentId);

					existingAppointment.Status = status;


					// Оновити послуги

					// Спочатку видалити всі попередні зв'язки між послугою та зверненням
					foreach (var appointmentService in context.AppointmentServices.Where(ss => ss.AppointmentServiceId == existingAppointment.AppointmentId).ToList())
					{
						context.AppointmentServices.Remove(appointmentService);
					}
					// Добавляем новые записи о выбранных услугах для данной заявки
					foreach (var service in services)
					{
						var existingService = context.Services.FirstOrDefault(s => s.Name == service);
						if (existingService != null)
						{
							// Создаем новую запись в AppointmentServices и связываем ее с существующей заявкой и выбранной услугой
							AppointmentService appointmentService = new AppointmentService
							{
								AppointmentServiceId = existingAppointment.AppointmentId,
								ServiceAppointmentId = existingService.ServiceId
							};
							context.AppointmentServices.Add(appointmentService);
						}
						else
						{
							continue;
						}
					}
					// Зберігаємо зміни в базі даних
					context.SaveChanges();
				}

				ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Змінено звернення №: {dataObject.AppointmentId}). Статус: {status}");

				MessageBox.Show("Звернення успішно відредаговано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

				RefreshRecords();
			}


		}

		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Appointments);
		}

		private void ViewButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Appointment dataObject = button.DataContext as Appointment;
			if (dataObject != null)
			{
				MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
				if (mainWindow != null)
				{
					ViewAppointmentWindow viewAppointmentWindow = new ViewAppointmentWindow(dataObject);
					viewAppointmentWindow.ShowDialog();
				}
			}
		}
	}
}
