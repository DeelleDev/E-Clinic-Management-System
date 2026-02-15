using Clinic.Controls;
using Clinic.DBModels;
using Clinic.RegistryPages.Records;

using System;
using System.Collections.Generic;
using System.Data;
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
using static Clinic.Controls.AutoCompleteTextBox;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Registry.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для SlotWindow.xaml
    /// </summary>
    public partial class SlotWindow : Window
	{


		public int MedicalCardId { get; private set; }

		public int PatientId { get; private set; }

		public int EmployeeId { get; private set; }

		public DateOnly? date { get; private set; }

		private Appointment Appointment;

		public TimeOnly? StartTime { get; private set; }

		public TimeOnly? EndTime { get; private set; }
		public Patient patient { get; private set; }

		public Employee employee { get; private set; }
		public List<string> servicesList { get; private set; } = new List<string>();
		public string Status { get; private set; }

		public SlotWindow()
		{
			InitializeComponent();
			RefreshHints();
			NameTextBox.Selection += Name_Selected;
			PhoneTextBox.Selection += Phone_Selected;
			EmailTextBox.Selection += Email_Selected;

			NameTextBox.InputTextChanged += Name_TextChanged;
			PhoneTextBox.InputTextChanged += Phone_TextChanged;
			EmailTextBox.InputTextChanged += Email_TextChanged;
		}
		public SlotWindow(Slot slot) : this()
		{
			Label.Content = "Створення запису на прийом";
			employee = slot.Record.Employee;
			DoctorTextBox.Text = slot.Record.Employee.FullName;
			DateTextBox.Text = slot.Record.Day.ToString() + " " + slot.StartTime + " - " + slot.EndTime;
			date = slot.Record.Day;
			StartTime = slot.StartTime;
			EndTime = slot.EndTime;
			servicesListBox.Items.Clear();
			foreach (string? criteria in slot.Record.Employee.EmployeeSpecialty.ServicesList)
			{
				servicesListBox.Items.Add(criteria);
			}

			StatusComboBox.SelectedItem = "Заплановано";
			StatusComboBox.IsEnabled = false;


		}

		public SlotWindow(Appointment appointment) : this()
		{
			Label.Content = "Редагування запису на прийом";

			setPatient(appointment.AppointmentPatient);


			datePicker.SelectedDate = datePicker.SelectedDate = new DateTime(appointment.AppointmentPatient.DateOfBirth.Value.Year, appointment.AppointmentPatient.DateOfBirth.Value.Month, appointment.AppointmentPatient.DateOfBirth.Value.Day);
			MedcardTextBox.Text = appointment.AppointmentMedicalCard.MedicalCardId.ToString();
			DoctorTextBox.Text = appointment.AppointmentEmployee.FullName;
			DateTextBox.Text = appointment.Date.ToString() + " " + appointment.StartTime + " - " + appointment.EndTime;
			employee = appointment.AppointmentEmployee;
			date = appointment.Date;
			Appointment = appointment;
			servicesListBox.Items.Clear();
			foreach (string? criteria in appointment.AppointmentEmployee.EmployeeSpecialty.ServicesList)
			{
				servicesListBox.Items.Add(criteria);
			}
			if(appointment.ServicesList != null)
			foreach (string? criteria in appointment.ServicesList.Select(s => s.Name).ToList())
			{
				servicesListBox.SelectedItems.Add(criteria);
			}



			NameTextBox.IsEnabled = false;
			PhoneTextBox.IsEnabled = false;
			EmailTextBox.IsEnabled = false;
			datePicker.IsEnabled = false;
			MedcardTextBox.IsEnabled = false;
			DoctorTextBox.IsEnabled = false;
			DateTextBox.IsEnabled = false;
			ComboBoxItem selected = null;
			foreach (ComboBoxItem item in StatusComboBox.Items)
			{
				if(item.Content.ToString() == appointment.Status.ToString())
				{
					selected = item;
					break;
				}
			}
			StatusComboBox.SelectedItem = selected;
			StatusComboBox.Visibility = Visibility.Visible;
			StatusComboBox.IsEnabled = true;

			MessageBox.Show("Увага! Зміни, які ви збираєтеся внести, можуть вплинути на важливі аспекти системи. Будьте обережні та перевірте всі дані перед збереженням.", "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);

		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{

			// Перевірка чи всі поля заповнені
			if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
				string.IsNullOrWhiteSpace(PhoneTextBox.Text) ||
				string.IsNullOrWhiteSpace(EmailTextBox.Text) ||
				datePicker.SelectedDate == null ||
				datePicker.SelectedDate >= DateTime.Today ||
								string.IsNullOrWhiteSpace(MedcardTextBox.Text) ||
				string.IsNullOrWhiteSpace(DoctorTextBox.Text) ||
				string.IsNullOrWhiteSpace(DateTextBox.Text))
			{
				MessageBox.Show("Будь ласка, заповніть всі поля", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			// Підтвердження для редагування даних
			if (Appointment != null)
			{
				MessageBoxResult result = MessageBox.Show("Ви впевнені, що хочете зберегти зміни?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
			}

			if ((ComboBoxItem)StatusComboBox.SelectedItem != null && ((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString() == "Скасовано")
			{
				MessageBoxResult result = MessageBox.Show("Змінюючи статус на 'Скасовано', редагування запису буде недоступне. Ви впевнені, що хочете продовжити?", "Підтвердження зміни статусу", MessageBoxButton.YesNo, MessageBoxImage.Warning);

				if (result == MessageBoxResult.No || result == MessageBoxResult.Cancel || result == MessageBoxResult.None || result == MessageBoxResult.OK)
				{ return; }
			}



			MedicalCardId = int.Parse(MedcardTextBox.Text);
			PatientId = patient.PatientId;
			EmployeeId = employee.EmployeeId;
			if ((ComboBoxItem)StatusComboBox.SelectedItem != null)
			Status = ((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString();

			foreach (string? criteria in servicesListBox.SelectedItems)
			{
				servicesList.Add(criteria);
			}

			DialogResult = true;


		}

		private void Email_TextChanged(object? sender, EventArgs e)
		{
			NameTextBox.Text = string.Empty;
			PhoneTextBox.Text = string.Empty;
			datePicker.SelectedDate = null;
			MedcardTextBox.Text = string.Empty;
		}

		private void Phone_TextChanged(object? sender, EventArgs e)
		{
			NameTextBox.Text = string.Empty;
			EmailTextBox.Text = string.Empty;
			datePicker.SelectedDate = null;
			MedcardTextBox.Text = string.Empty;
		}

		private void Name_TextChanged(object? sender, EventArgs e)
		{
			PhoneTextBox.Text = string.Empty;
			EmailTextBox.Text = string.Empty;
			datePicker.SelectedDate = null;
			MedcardTextBox.Text = string.Empty;

		}

		private void Email_Selected(object? sender, mySelectionChangedEventArgs e)
		{
			var searchPatient = FindPatientByEmail(e.SelectedItem.ToString());
			if (searchPatient != null)
			{
				setPatient(searchPatient);
			}
		}

		private void Phone_Selected(object? sender, mySelectionChangedEventArgs e)
		{
			var searchPatient = FindPatientByPhone(e.SelectedItem.ToString());
			if (searchPatient != null)
			{
				setPatient(searchPatient);
			}
		}

		private void Name_Selected(object? sender, mySelectionChangedEventArgs e)
		{

			var searchPatient = FindPatientByName(e.SelectedItem.ToString());
			if (searchPatient != null)
			{
				setPatient(searchPatient);
			}

		}



		public void setPatient(Patient searchPatient)
		{


			NameTextBox.InputTextChanged -= Name_TextChanged;
			PhoneTextBox.InputTextChanged -= Phone_TextChanged;
			EmailTextBox.InputTextChanged -= Email_TextChanged;
			patient = searchPatient;

			NameTextBox.Text = searchPatient.FullName;
			PhoneTextBox.Text = searchPatient.Phone;
			EmailTextBox.Text = searchPatient.Email;
			datePicker.SelectedDate = datePicker.SelectedDate = new DateTime(searchPatient.DateOfBirth.Value.Year, searchPatient.DateOfBirth.Value.Month, searchPatient.DateOfBirth.Value.Day);
			using (var context = new ClinicContext())
			{
				MedcardTextBox.Text = context.MedicalCards.Where(mc => mc.MedicalCardPatientId == searchPatient.PatientId).Select(mc => mc.MedicalCardId).FirstOrDefault().ToString();
			}


			NameTextBox.InputTextChanged += Name_TextChanged;
			PhoneTextBox.InputTextChanged += Phone_TextChanged;
			EmailTextBox.InputTextChanged += Email_TextChanged;
		}
		public Patient FindPatientByName(string fullName)
		{
			using (var context = new ClinicContext())
			{
				var names = fullName.Split(' '); // Розділити ПІБ на окремі частини

				// Отримати прізвище, ім'я та по батькові
				string lastName = names[0];
				string firstName = names.Length > 1 ? names[1] : string.Empty;
				string middleName = names.Length > 2 ? names[2] : string.Empty;

				// Знайти пацієнта за ПІБ
				var patient = context.Patients.FirstOrDefault(p =>
					p.LastName == lastName && p.FirstName == firstName && p.MiddleName == middleName);

				return patient;
			}
		}

		public Patient FindPatientByPhone(string phoneNumber)
		{
			using (var context = new ClinicContext())
			{
				// Знайти пацієнта за номером телефону
				var patient = context.Patients.FirstOrDefault(p => p.Phone == phoneNumber);
				return patient;
			}
		}

		public Patient FindPatientByEmail(string email)
		{
			using (var context = new ClinicContext())
			{
				// Знайти пацієнта за електронною поштою
				var patient = context.Patients.FirstOrDefault(p => p.Email == email);
				return patient;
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

		public void RefreshHints()
		{
			using (var context = new ClinicContext())
			{
				var Names = context.Patients.Select(pat => pat.FullName).Distinct().ToList();
				foreach (string? criteria in Names)
				{

					NameTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria.Split(' ')));
				}

				var Phones = context.Patients.Select(pat => pat.Phone).Distinct().ToList();
				foreach (string? criteria in Phones)
				{

					PhoneTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria));
				}


				var Emails = context.Patients.Select(pat => pat.Email).Distinct().ToList();
				foreach (string? criteria in Emails)
				{

					EmailTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria));
				}
			}

		}
	}
}
