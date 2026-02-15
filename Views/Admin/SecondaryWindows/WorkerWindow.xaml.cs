using Clinic.Controls;

using System.Net.Mail;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MessageBox = System.Windows.MessageBox;
using Clinic.DBModels;


namespace Clinic.Views.Admin.SecondaryWindows
{
	/// <summary>
	/// Логика взаимодействия для WorkerWindow.xaml
	/// </summary>
	public partial class WorkerWindow : Window
	{
		public string LastName { get; private set; }
		public string FirstName { get; private set; }
		public string MiddleName { get; private set; }
		public string Role { get; private set; }
		public string Specialty { get; private set; }
		public string Department { get; private set; }
		public string Email { get; private set; }
		public string Phone { get; private set; }
		public string Password { get; private set; }
		public decimal? Salary { get; private set; }
		public Employee employee { get; private set; }

		public WorkerWindow()
		{
			InitializeComponent();
			RefreshHints();
			Label.Content = "Додавання нового працівника";
		}

		public WorkerWindow(Employee employee) : this()
		{
			this.employee = employee;
			LastNameTextBox.Text = employee.LastName;
			FirstNameTextBox.Text = employee.FirstName;
			MiddleNameTextBox.Text = employee.MiddleName;

			if (employee.Role == "Лікар") { RoleComboBox.SelectedIndex = 0; }
			else if (employee.Role == "Реєстратура") { RoleComboBox.SelectedIndex = 1; }
			else if (employee.Role == "Адміністратор") { RoleComboBox.SelectedIndex = 2; }
			RoleComboBox.SelectedItem = employee.Role;
			SpecialtyAutoTextBox.Text = employee.EmployeeSpecialty.Name;
			DepartmentAutoTextBox.Text = employee.Department;
			EmailTextBox.Text = employee.Email;
			PhoneTextBox.Text = employee.Phone;
			SalaryDecimalUpDown.Value = employee.Salary;
			Label.Content = "Редагування працівника";
			MessageBox.Show("Увага! Ви збираєтесь змінити важливу інформацію. Будьте уважні, оскільки зміна даних працівника призвиде до її зміни у медичних записах.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}

		public void RefreshHints()
		{
			using (var context = new ClinicContext())
			{
				var specialtiesCriteria = context.Specialties.Select(spec => spec.Name).Distinct().ToList();
				foreach (string? criteria in specialtiesCriteria)
				{

					SpecialtyAutoTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria.Split(' ')));
				}

				var departmentsCriteria = context.Employees.Select(emp => emp.Department).Distinct().ToList();
				foreach (string? criteria in departmentsCriteria)
				{

					DepartmentAutoTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria.Split(' ')));
				}
			}

		}


		private void close(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.DragMove();
		}


		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{

			// Перевірка чи всі поля заповнені
			if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
				string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
				string.IsNullOrWhiteSpace(MiddleNameTextBox.Text) ||
				RoleComboBox.SelectedItem == null ||
				SpecialtyAutoTextBox.Text == null || SpecialtyAutoTextBox.Text.Trim() == "" ||
				DepartmentAutoTextBox.Text == null || DepartmentAutoTextBox.Text.Trim() == "" ||
				string.IsNullOrWhiteSpace(EmailTextBox.Text) ||
				string.IsNullOrWhiteSpace(PhoneTextBox.Text) ||
				SalaryDecimalUpDown.Value == null)
			{
				MessageBox.Show("Будь ласка, заповніть всі поля", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			// Перевірка на відповідність формату email
			if (!IsValidEmail(EmailTextBox.Text))
			{
				MessageBox.Show("Введіть коректну адресу електронної пошти", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			// Перевірка на відповідність формату номера телефону
			if (!IsValidPhone(PhoneTextBox.Text))
			{
				MessageBox.Show("Введіть коректний номер телефону", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}


			// Підтвердження для редагування даних
			if (employee != null)
			{
				MessageBoxResult result = MessageBox.Show("Ви впевнені, що хочете зберегти зміни?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
			}
			LastName = LastNameTextBox.Text;
			FirstName = FirstNameTextBox.Text;
			MiddleName = MiddleNameTextBox.Text;
			Role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString();
			Specialty = SpecialtyAutoTextBox.Text;
			Department = DepartmentAutoTextBox.Text;
			Email = EmailTextBox.Text;
			Salary = SalaryDecimalUpDown.Value;

			string phone = PhoneTextBox.Text;
			string pattern = @"^\+?3?8?";
			string replacement = "";
			phone = Regex.Replace(phone, pattern, replacement);
			Phone = phone;



			DialogResult = true;


		}


		// Метод для перевірки коректності формату email
		private bool IsValidEmail(string email)
		{

			if (employee == null)
			{
				bool isEmailDuplicate;
				using (var context = new ClinicContext())
				{
					isEmailDuplicate = context.Employees.Any(emp => emp.Email == email);
				}

				if (isEmailDuplicate)
				{
					MessageBox.Show("Працівник з такою електронною поштою вже існує в базі даних", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
					return false;
				}
			}
			try
			{
				var addr = new System.Net.Mail.MailAddress(email);
				return addr.Address == email;
			}
			catch
			{
				return false;
			}
		}

		// Метод для перевірки коректності формату номера телефону
		private bool IsValidPhone(string phone)
		{

			return Regex.Match(phone, @"^\+?3?8?(0\d{9})$").Success;
		}

	}
}