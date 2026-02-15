using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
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
using static Clinic.Views.Admin.TimetablePage;
using System.Xml;
using Clinic.Views.Admin.SecondaryWindows;
using Clinic.Views.Registry.SecondaryWindows;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;
using Clinic.DBModels;


namespace Clinic.RegistryPages.Records
{
    /// <summary>
    /// Логика взаимодействия для RecordsPage.xaml
    /// </summary>
    public partial class RecordsPage : Page
	{
		public ObservableCollection<DoctorRecord> DoctorsRecords { get; set; } = new ObservableCollection<DoctorRecord>();
		private int weekNumber = 0;
		string[] daysOfWeekNamesUkrainian = ["Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця", "Субота", "Неділя"];
		private Employee employee;

		public RecordsPage(Employee employee)
		{
			InitializeComponent();
			DataContext = this;

			// Отримати номер тижня
			DateTime currentDate = DateTime.Now;
			System.Globalization.CultureInfo cultureInfo = System.Globalization.CultureInfo.CurrentCulture;
			System.Globalization.Calendar calendar = cultureInfo.Calendar;
			weekNumber = calendar.GetWeekOfYear(currentDate, cultureInfo.DateTimeFormat.CalendarWeekRule, cultureInfo.DateTimeFormat.FirstDayOfWeek);
			DataContext = this;
			RefreshCriteria();
			RefreshRecords();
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

				var selectedDepartments = departmentsListBox.SelectedItems.Cast<string>().ToList();

				DoctorsRecords.Clear();
				List<Employee> employees;
				using (var context = new ClinicContext())
				{
					employees = context.Employees
						.Include(emp => emp.EmployeeSpecialty)
									.ThenInclude(sp => sp.SpecialtyServices)
												.ThenInclude(ss => ss.ServiceSpecialty)
						.Where(emp =>
							(string.IsNullOrEmpty(searchText) ||
							emp.LastName.ToLower().Contains(searchText) ||
							emp.FirstName.ToLower().Contains(searchText) ||
							emp.MiddleName.ToLower().Contains(searchText) ||
							emp.Role.ToLower().Contains(searchText) ||
							emp.EmployeeSpecialty.Name.ToLower().Contains(searchText) ||
							emp.Department.ToLower().Contains(searchText) ||
							emp.Email.ToLower().Contains(searchText) ||
							emp.Phone.ToLower().Contains(searchText) ||
							emp.EmployeeSpecialty.SpecialtyServices.Any(ss => ss.ServiceSpecialty.Name.ToLower().Contains(searchText)))
							&& (!selectedSpecialties.Any() || selectedSpecialties.Contains(emp.EmployeeSpecialty.Name))
							&& (!selectedServices.Any() || selectedServices.Contains(emp.EmployeeSpecialty.Name))
							&& (!selectedDepartments.Any() || selectedDepartments.Contains(emp.Department))
							&& emp.Active == true && emp.Role == "Лікар")
						.OrderByProperty(sortCriteria switch
						{
							"ID" => nameof(Employee.EmployeeId),
							"Прізвищем" => nameof(Employee.LastName),
							"Спеціальністю" => nameof(Employee.EmployeeSpecialtyId),
							"Відділом" => nameof(Employee.Department),
							_ => nameof(Employee.EmployeeId), // Значення за замовчуванням для сортування
						}, ascendingOrder)
						.ToList();



				}

				foreach (var doctor in employees)
				{
					DoctorsRecords.Add(new DoctorRecord(doctor, GetSlots(doctor)));
				}
			}
		}

		public List<Record> GetSlots(Employee employee)
		{
			using (var context = new ClinicContext())
			{


				var records = new List<Record>();

				DateTime currentDate = DateTime.Now;
				System.Globalization.CultureInfo cultureInfo = System.Globalization.CultureInfo.CurrentCulture;
				System.Globalization.Calendar calendar = cultureInfo.Calendar;

				for (int w = weekNumber; w < weekNumber + 2; w++)
				{
					var workingHours = context.Schedules.Include(s => s.Times)
					.Where(sch => sch.ScheduleEmployeeId == employee.EmployeeId && sch.WeekNumber <= w)
					.OrderByDescending(sch => sch.WeekNumber)
					.Select(sch => sch.ScheduleByDay)
					.FirstOrDefault();


					int numberDay = 0;
					if (workingHours == null)
					{
						for (int i = 0; i < 7; i++)
						{
							DateOnly day = GetDatesOfWeek(calendar.GetYear(currentDate), w)[i];
							Record record = new Record(day, daysOfWeekNamesUkrainian[i].ToString(), employee);
							records.Add(record);
						}

					}
					else
					{
						foreach (var workingHour in workingHours.Values.ToList())
						{
							DateOnly day = GetDatesOfWeek(calendar.GetYear(currentDate), w)[numberDay];
							Record record = new Record(day, daysOfWeekNamesUkrainian[numberDay].ToString(), employee);

							var appointments = context.Appointments
								.Where(app => app.AppointmentEmployeeId == employee.EmployeeId && app.Date == day)
								.ToList();


							foreach (var Hour in workingHour)
							{
								for (TimeOnly? i = Hour.StartTime; i < Hour.EndTime; i = i.Value.AddMinutes(Hour.AppointmentTime.Value.Minute))
								{
									if (!appointments.Any(app => app.StartTime == i) && day >= new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day) && i >= new TimeOnly(DateTime.Now.Hour, DateTime.Now.Minute))
									{
										record.Slots.Add(new Slot(i, i.Value.AddMinutes(Hour.AppointmentTime.Value.Minute), true, record));
									}
									else
									{
										//record.Slots.Add(new Slot(i, i.Value.AddMinutes(Hour.AppointmentTime.Value.Minute), false, record));

									}
								}

							}
							records.Add(record);

							numberDay++;
						}
					}
				}
				return records;
			}
		}


		public void RefreshCriteria()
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
			RefreshCriteria();
			RefreshRecords();
		}

		private void NextRecord_Click(object sender, MouseButtonEventArgs e)
		{
			Border senderBorder = sender as Border;

			Grid parent = senderBorder.Parent as Grid;
			Border PreviousRecordButton = parent.Children[6] as Border;
			StackPanel MoreButton = parent.Children[12] as StackPanel;

			for (int i = 0; i < 5; i++)
			{
				if (parent.Children[i] is Border border && parent.Children[i + 7] is WrapPanel wrapPanel)
				{
					if (border.Child is TextBlock textBlock && wrapPanel.Children[0] is ItemsControl control)
					{
						DoctorRecord dataContext = textBlock.DataContext as DoctorRecord;
						List<Record> Records = dataContext.Records;
						int curentIndex = int.Parse(textBlock.Tag as string);

						textBlock.Text = Records[curentIndex + 1].Date.ToString();
						textBlock.Tag = $"{curentIndex + 1}";
						wrapPanel.Tag = $"{curentIndex + 1}";


						List<Slot> Slots = Records[curentIndex + 1].Slots;
						var limitedSlots = Slots.Take(10);

						if (MoreButton.Tag as string == "True")
						{
							control.ItemsSource = Slots;
						}
						else
						{
							control.ItemsSource = limitedSlots;

						}


						if (curentIndex + 1 == 13)
						{
							senderBorder.Visibility = Visibility.Hidden;
						}
						if (curentIndex + 1 == 1)
						{
							PreviousRecordButton.Visibility = Visibility.Visible;
						}
					}

				}
			}

		}

		private void PreviousRecord_Click(object sender, MouseButtonEventArgs e)
		{
			Border senderBorder = sender as Border;

			Grid parent = senderBorder.Parent as Grid;
			Border NextRecordButton = parent.Children[5] as Border;
			StackPanel MoreButton = parent.Children[12] as StackPanel;

			for (int i = 0; i < 5; i++)
			{
				if (parent.Children[i] is Border border && parent.Children[i + 7] is WrapPanel wrapPanel)
				{
					if (border.Child is TextBlock textBlock && wrapPanel.Children[0] is ItemsControl control)
					{
						DoctorRecord dataContext = textBlock.DataContext as DoctorRecord;
						List<Record> Records = dataContext.Records;
						int curentIndex = int.Parse(textBlock.Tag as string);

						textBlock.Text = Records[curentIndex - 1].Date.ToString();
						textBlock.Tag = $"{curentIndex - 1}";
						wrapPanel.Tag = $"{curentIndex - 1}";


						List<Slot> Slots = Records[curentIndex - 1].Slots;
						var limitedSlots = Slots.Take(10);

						if (MoreButton.Tag as string == "True")
						{
							control.ItemsSource = Slots;
						}
						else
						{
							control.ItemsSource = limitedSlots;

						}

						if (curentIndex - 1 == 12)
						{
							NextRecordButton.Visibility = Visibility.Visible;
						}
						if (curentIndex - 1 == 0)
						{
							senderBorder.Visibility = Visibility.Hidden;
						}
					}

				}
			}

		}


		private void MoreButton_Initialized(object sender, EventArgs e)
		{
			StackPanel MoreButton = sender as StackPanel;
			Grid parent = MoreButton.Parent as Grid;

			for (int i = 0; i < 5; i++)
			{
				if (parent.Children[i + 7] is WrapPanel wrapPanel)
				{
					if (wrapPanel.Children[0] is ItemsControl control)
					{
						DoctorRecord dataContext = control.DataContext as DoctorRecord;
						int curentIndex = int.Parse(wrapPanel.Tag as string);

						List<Slot> Slots = dataContext.Records[curentIndex].Slots;
						var limitedSlots = Slots.Take(10);

						control.ItemsSource = limitedSlots;

					}

				}
			}

		}

		private void MoreButton_Click(object sender, MouseButtonEventArgs e)
		{
			StackPanel MoreButton = sender as StackPanel;
			Grid parent = MoreButton.Parent as Grid;

			for (int i = 0; i < 5; i++)
			{
				if (parent.Children[i + 7] is WrapPanel wrapPanel)
				{
					if (wrapPanel.Children[0] is ItemsControl control)
					{
						DoctorRecord dataContext = control.DataContext as DoctorRecord;
						int curentIndex = int.Parse(wrapPanel.Tag as string);

						List<Slot> Slots = dataContext.Records[curentIndex].Slots;
						var limitedSlots = Slots.Take(10);

						if (MoreButton.Tag as string == "True")
						{
							control.ItemsSource = limitedSlots;
							MoreButton.Tag = "False";

						}
						else
						{
							control.ItemsSource = Slots;
							MoreButton.Tag = "True";
						}
					}

				}
			}
		}

		public List<DateOnly> GetDatesOfWeek(int year, int weekNumber)
		{
			// Почати з першого дня року
			DateTime jan1 = new DateTime(year, 1, 1);
			// Знайти перший день тижня (може бути попередній рік)
			int daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
			DateTime firstTuesday = jan1.AddDays(daysOffset);
			// Знайти номер тижня першого дня
			int firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(firstTuesday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
			// Знайти різницю між номером тижня першого дня і заданим тижнем
			int weekNum = weekNumber - firstWeek;
			// Знайти дату понеділка цього тижня
			DateTime startOfWeek = firstTuesday.AddDays(weekNum * 7);

			// Створити список для зберігання дат тижня
			List<DateOnly> datesOfWeek = new List<DateOnly>();
			// Додати до списку дати всі дні тижня
			for (int i = 0; i < 7; i++)
			{
				datesOfWeek.Add(new DateOnly(startOfWeek.AddDays(i).Year, startOfWeek.AddDays(i).Month, startOfWeek.AddDays(i).Day));
			}
			return datesOfWeek;
		}

		private void Slot_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{

			// Отримуємо кнопку, яка була натиснута
			Border button = sender as Border;

			// Отримуємо дані, які пов'язані з кнопкою
			Slot dataObject = button.DataContext as Slot;

			SlotWindow addSlotWindow = new SlotWindow(dataObject);


			if (addSlotWindow.ShowDialog() == true)
			{

				int MedicalCardId = addSlotWindow.MedicalCardId;
				int PatientId = addSlotWindow.PatientId;
				int EmployeeId = addSlotWindow.EmployeeId;
				DateOnly? date = addSlotWindow.date;
				TimeOnly? StartTime = addSlotWindow.StartTime;
				TimeOnly? EndTime = addSlotWindow.EndTime;

				List<string> services = addSlotWindow.servicesList;


				using (var context = new ClinicContext())
				{

					Appointment newAppointment = new Appointment
					{
						AppointmentMedicalCardId = MedicalCardId,
						AppointmentPatientId = PatientId,
						AppointmentEmployeeId = EmployeeId,
						Date = date,
						StartTime = StartTime,
						EndTime = EndTime,
						Status = "Заплановано"
					};

					context.Appointments.Add(newAppointment);
					context.SaveChanges();

					foreach (var service in services)
					{
						var existingService = context.Services.FirstOrDefault(s => s.Name == service);
						if (existingService != null)
						{
							AppointmentService appointmentService = new AppointmentService
							{
								AppointmentServiceId = newAppointment.AppointmentId,
								ServiceAppointmentId = existingService.ServiceId
							};
							context.AppointmentServices.Add(appointmentService);
						}
						else
						{
							continue;
						}

					}
					context.SaveChanges();

				}
				ActionLog.AddLog(employee.EmployeeId, "Додавання", $"Додано новий запис на прийом до лікаря {addSlotWindow.employee.ShortNameAndSpecialty}: {date}, {StartTime}-{EndTime}, {addSlotWindow.patient.LastName} {addSlotWindow.patient.FirstName}");
				MessageBox.Show("Запис на прийом успішно додано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				RefreshRecords();

			}
		}
	}


	public class DoctorRecord
	{
		public Employee Employee { get; set; }
		public List<Record> Records { get; set; }
		public DoctorRecord(Employee employee, List<Record> records)
		{
			Employee = employee;
			Records = records;
		}

	}
	public class Record
	{
		public DateOnly Day { get; set; }
		public string DayOfWeek { get; set; }
		public Employee Employee { get; set; }

		public List<Slot> Slots { get; set; } = new List<Slot>();

		public Record(DateOnly day, string dayOfWeek, Employee employee)
		{
			Day = day;
			DayOfWeek = dayOfWeek;
			Employee = employee;

		}

		public string Date => DayOfWeek + "\n" + Day.ToString();
	}
	public class Slot
	{
		public Record Record { get; set; }

		public TimeOnly? StartTime { get; set; }

		public TimeOnly? EndTime { get; set; }

		public string Time => StartTime.ToString();


		public bool Active { get; set; }

		public Slot(TimeOnly? startTime, TimeOnly? endTime, bool active, Record record)
		{
			StartTime = startTime;
			EndTime = endTime;
			Active = active;
			Record = record;
		}
	}
}


