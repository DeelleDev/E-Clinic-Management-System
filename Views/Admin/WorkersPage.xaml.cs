using Clinic.Views.Admin.SecondaryWindows;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.Drawing.Slicer.Style;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Net.Mail;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using static Clinic.Views.Admin.TimetablePage;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;
using System.Text;
using System.Security.Cryptography;
using Clinic.DBModels;


namespace Clinic.Views.Admin
{

	/// <summary>
	/// Логика взаимодействия для WorkersPage.xaml
	/// </summary>
	public partial class WorkersPage : Page
	{
		private Employee employee;

        private string myName = "your_name";
        private string myEmail = "your_email@gmail.com";
        private string myPassword = "your_app_password";

        public ObservableCollection<Employee> Employees { get; set; } = new ObservableCollection<Employee>();

		public WorkersPage(Employee employee)
		{
			InitializeComponent();
			DataContext = this;
			this.employee = employee;
		}



		public void RefreshWorkers()
		{
			if (((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content != null && ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content != null)
			{
				string searchText = searchTextBox.Text.ToLower();
				string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content.ToString();
				bool ascendingOrder = ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content.ToString() == "За зростанням";

				var selectedSpecialties = specialtiesListBox.SelectedItems.Cast<string>().ToList();
				var selectedDepartments = departmentsListBox.SelectedItems.Cast<string>().ToList();

				Employees.Clear();
				using (var context = new ClinicContext())
				{
					var newEmployees = new ObservableCollection<Employee>(context.Employees
						.Include(emp => emp.EmployeeSpecialty)
						.Where(emp =>
							(string.IsNullOrEmpty(searchText) ||
							emp.LastName.ToLower().Contains(searchText) ||
							emp.FirstName.ToLower().Contains(searchText) ||
							emp.MiddleName.ToLower().Contains(searchText) ||
							emp.Role.ToLower().Contains(searchText) ||
							emp.EmployeeSpecialty.Name.ToLower().Contains(searchText) ||
							emp.Department.ToLower().Contains(searchText) ||
							emp.Email.ToLower().Contains(searchText) ||
							emp.Phone.ToLower().Contains(searchText))
							&& (!selectedSpecialties.Any() || selectedSpecialties.Contains(emp.EmployeeSpecialty.Name)) && (!selectedDepartments.Any()
							|| selectedDepartments.Contains(emp.Department)))
						.OrderByDescending(emp => emp.Active) // Сначала сортируем по активному статусу (активные будут вверху)
						.ThenByProperty(sortCriteria switch
						{
							"ID" => nameof(Employee.EmployeeId),
							"Прізвищем" => nameof(Employee.LastName),
							"Спеціальністю" => nameof(Employee.EmployeeSpecialtyId),
							"Відділом" => nameof(Employee.Department),
							"Роллю" => nameof(Employee.Role),
							_ => nameof(Employee.EmployeeId),
						}, ascendingOrder)

						.ToList());

					foreach (var employee in newEmployees)
					{
						Employees.Add(employee);
					}

				}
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
			RefreshWorkers();
		}
		private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshWorkers();
		}

		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			RefreshWorkers();
		}

		private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			searchTextBox.Text = string.Empty;
			sortOrderComboBox.SelectedIndex = 0;
			sortCriteriaComboBox.SelectedIndex = 0;
			specialtiesListBox.SelectedItems.Clear();
			departmentsListBox.SelectedItems.Clear();
			RefreshCriteria();
			RefreshWorkers();
		}

		private void AddButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			WorkerWindow addWorkerWindow = new WorkerWindow();
			if (addWorkerWindow.ShowDialog() == true)
			{
				string lastName = addWorkerWindow.LastName;
				string firstName = addWorkerWindow.FirstName;
				string middleName = addWorkerWindow.MiddleName;
				string role = addWorkerWindow.Role;
				string specialtyName = addWorkerWindow.Specialty;//
				string department = addWorkerWindow.Department;
				string email = addWorkerWindow.Email;
				string phone = addWorkerWindow.Phone;
				string password = GenerateTemporaryPassword(10);
				decimal? salary = addWorkerWindow.Salary;

				using (var context = new ClinicContext())
				{
					// Отримати ID спеціальності, якщо вона вже існує в базі даних
					int specialtyId = context.Specialties
						.Where(s => s.Name == specialtyName)
						.Select(s => s.SpecialtyId)
						.FirstOrDefault();

					// Якщо спеціальність не існує, створити нову спеціальність
					if (specialtyId == 0)
					{
						// Створити новий об'єкт спеціальності та додати його до контексту бази даних
						Specialty newSpecialty = new Specialty { Name = specialtyName };
						context.Specialties.Add(newSpecialty);
						// Зберегти зміни в базі даних
						context.SaveChanges();
						// Отримати ID новоствореної спеціальності
						specialtyId = newSpecialty.SpecialtyId;
					}
					Employee newEmployee = new Employee
					{
						LastName = lastName,
						FirstName = firstName,
						MiddleName = middleName,
						Role = role,
						EmployeeSpecialtyId = specialtyId,
						Department = department,
						Email = email,
						Phone = phone,
						Password = PasswordHash(password),
						Salary = salary,
						Active = true,
						MustChangePassword = true
					};
					// Додавання працівника до контексту бази даних та збереження змін
					context.Employees.Add(newEmployee);
					context.SaveChanges();
					SendMail(email, password, firstName);
				}
				ActionLog.AddLog(employee.EmployeeId, "Додавання", $"Додано нового працівника: {firstName} {lastName}");
				MessageBox.Show("Працівник успішно доданий. Тимчасовий пароль відправлено на його електронну пошту.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				RefreshWorkers();
			}
		}

		private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;
			// Отримуємо дані, які пов'язані з кнопкою
			Employee dataObject = button.DataContext as Employee;
			if (dataObject != null)
			{
				WorkerWindow addWorkerWindow = new WorkerWindow(dataObject);
				if (addWorkerWindow.ShowDialog() == true)
				{
					string lastName = addWorkerWindow.LastName;
					string firstName = addWorkerWindow.FirstName;
					string middleName = addWorkerWindow.MiddleName;
					string role = addWorkerWindow.Role;
					string specialtyName = addWorkerWindow.Specialty;//
					string department = addWorkerWindow.Department;
					string email = addWorkerWindow.Email;
					string phone = addWorkerWindow.Phone;
					string password = addWorkerWindow.Password;
					decimal? salary = addWorkerWindow.Salary;
					using (var context = new ClinicContext())
					{
						// Отримати ID спеціальності, якщо вона вже існує в базі даних
						int specialtyId = context.Specialties
							.Where(s => s.Name == specialtyName)
							.Select(s => s.SpecialtyId)
							.FirstOrDefault();
						// Якщо спеціальність не існує, створити нову спеціальність
						if (specialtyId == 0)
						{
							// Створити новий об'єкт спеціальності та додати його до контексту бази даних
							Specialty newSpecialty = new Specialty { Name = specialtyName };
							context.Specialties.Add(newSpecialty);
							// Зберегти зміни в базі даних
							context.SaveChanges();
							// Отримати ID новоствореної спеціальності
							specialtyId = newSpecialty.SpecialtyId;
						}
						var existingEmployee = context.Employees.FirstOrDefault(t => t.EmployeeId == dataObject.EmployeeId);
						existingEmployee.LastName = lastName;
						existingEmployee.FirstName = firstName;
						existingEmployee.MiddleName = middleName;
						existingEmployee.Role = role;
						existingEmployee.EmployeeSpecialtyId = specialtyId;
						existingEmployee.Email = email;
						existingEmployee.Phone = phone;
						existingEmployee.Salary = salary;
						// Зберігаємо зміни в базі даних
						context.SaveChanges();
					}
					ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Змінено дані працівника: {firstName} {lastName}");
					MessageBox.Show("Дані працівника успішно зміненні.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshWorkers();
				}
			}
		}
		private void DeleteButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;
			// Отримуємо дані, які пов'язані з кнопкою
			Employee dataObject = button.DataContext as Employee;
			if (dataObject != null)
			{
				if (dataObject != null)
				{
					// Перевірка, чи користувач не видає сам себе
					if (employee.EmployeeId == dataObject.EmployeeId || dataObject.EmployeeId == 0)
					{
						MessageBox.Show("Ви не можете видалити себе з системи!", "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
						return;
					}
					// Попередження перед видаленням
					MessageBoxResult result = MessageBox.Show($"Ви впевнені, що хочете видалити працівника '{dataObject.FullName}'?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
					if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
					using (var context = new ClinicContext())
					{
						// Перевіряємо, чи є зв'язані записи у таблиці AppointmentService
						bool hasLinkedAppointment = context.Appointments.Any(app => app.AppointmentEmployeeId == dataObject.EmployeeId);
						if (hasLinkedAppointment)
						{
							// Якщо є зв'язані записи, виводимо повідомлення і припиняємо видалення
							MessageBox.Show("Неможливо видалити робітника, оскільки він має зв'язані записи у медичних картках пацієнтів.", "Помилка видалення", MessageBoxButton.OK, MessageBoxImage.Error);
							return;
						}
						// Видаляємо робочий графік (Schedule) робітника
						var schedule = context.Schedules.FirstOrDefault(s => s.ScheduleEmployeeId == dataObject.EmployeeId);
						if (schedule != null)
						{
							// Видаляємо Times з графіка роботи
							context.Times.RemoveRange(schedule.Times);
							// Видаляємо робочий графік
							context.Schedules.Remove(schedule);
						}
						// Видаляємо робітника
						context.Employees.Remove(dataObject);
						context.SaveChanges();
					}
					ActionLog.AddLog(employee.EmployeeId, "Видалення", $"Видалено працівника: {dataObject.FirstName} {dataObject.LastName}");
					MessageBox.Show("Працівник успішно видалений.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					// Оновлюємо список робітників
					RefreshWorkers();
				}
			}
		}
		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Employees);
		}

		private void ActiveButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Employee dataObject = button.DataContext as Employee;

			if (dataObject != null)
			{
				using (var context = new ClinicContext())
				{
					var existingEmployee = context.Employees.FirstOrDefault(t => t.EmployeeId == dataObject.EmployeeId);

					if (existingEmployee.Role == "Лікар")
					{
						// Перевірка наявності записів для лікаря
						var existingAppointments = context.Appointments
							.Where(a => a.AppointmentEmployeeId == existingEmployee.EmployeeId && a.Status == "Заплановано")
							.ToList();

						if (existingAppointments.Any())
						{
							// Якщо є записи на цей час, запитайте підтвердження
							MessageBoxResult result = MessageBox.Show($"У цього лікаря є записи пацієнтів. Якщо змінити сстатус лікаря будуть скасовані {existingAppointments.Count} записів. Продовжити?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
							if (result == MessageBoxResult.No || result == MessageBoxResult.None || result == MessageBoxResult.Cancel)
							{
								return;
							}

							// Оновлюємо статус для кожного запису
							foreach (var appointment in existingAppointments)
							{
								appointment.Status = "Відмінити";
							}

						}
					}
					if (existingEmployee.Active == true)
					{
						existingEmployee.Active = false;
					}
					else
					{
						existingEmployee.Active = true;
					}
					// Зберігаємо зміни в базі даних
					context.SaveChanges();
				}
				RefreshWorkers();
			}
		}

        // TODO: Move credentials to appsettings.json or User Secrets for production
        private void SendMail(string email, string pass, string name)
		{
            MailAddress from = new MailAddress(myEmail, myName);
			MailAddress to = new MailAddress(email);
			MailMessage m = new MailMessage(from, to);
			m.Subject = "Ласкаво просимо до системи E-Clinic!";
			m.Body = $"<h2>Шановний(а) {name},</h2>" +
					 "<p>Вас було успішно зареєстровано в системі E-Clinic адміністратором.</p>" +
					 $"<p>Ваш логін для входу: {email}</p>" +
					 $"<p>Ваш тимчасовий пароль для входу: {pass}</p>" +
					 "<p>Будь ласка, зверніться до адміністратора для отримання подальшої інформації.</p>" +
					 "<p>З повагою,</p>" +
					 "<p>Команда E-Clinic</p>";
			m.IsBodyHtml = true;
			SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
			smtp.Credentials = new NetworkCredential(myEmail, myPassword);
			smtp.EnableSsl = true;
			smtp.Send(m);
		}
		public string GenerateTemporaryPassword(int length = 10)
		{
			const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";
			var random = new Random();
			var password = new string(Enumerable.Repeat(chars, length)
				.Select(s => s[random.Next(s.Length)]).ToArray());
			return password;
		}
		private string PasswordHash(string password)
		{
			using (var sha256 = SHA256.Create())
			{
				var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
				var hashString = Convert.ToBase64String(hashBytes);

				return hashString;
			}
		}
	}

}


