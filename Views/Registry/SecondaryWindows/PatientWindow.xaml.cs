using Clinic.Controls;
using Clinic.DBModels;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Registry.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для PatientWindow.xaml
    /// </summary>
    public partial class PatientWindow : Window
    {

		public string LastName { get; private set; }
		public string FirstName { get; private set; }
		public string MiddleName { get; private set; }
		public DateOnly DateOfBirth { get; private set; }
		public string Address { get; private set; }
		public string Email { get; private set; }
		public string Phone { get; private set; }
		public Patient patient { get; private set; }

		public PatientWindow()
        {
            InitializeComponent();
			Label.Content = "Додавання нового пацієнта";

		}
		public PatientWindow(Patient patient) : this()
		{
			this.patient = patient;
			LastNameTextBox.Text = patient.LastName;
			FirstNameTextBox.Text = patient.FirstName;
			MiddleNameTextBox.Text = patient.MiddleName;
			datePicker.SelectedDate = new DateTime(patient.DateOfBirth.Value.Year, patient.DateOfBirth.Value.Month, patient.DateOfBirth.Value.Day);
			AddressTextBox.Text = patient.Address;
			EmailTextBox.Text = patient.Email;
			PhoneTextBox.Text = patient.Phone;
			Label.Content = "Редагування пацієнта";
			MessageBox.Show("Увага! Зміни, які ви збираєтеся внести, можуть вплинути на важливі аспекти системи. Будьте обережні та перевірте всі дані перед збереженням.", "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);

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
				string.IsNullOrWhiteSpace(PhoneTextBox.Text) ||
				string.IsNullOrWhiteSpace(AddressTextBox.Text) ||
				!IsValidEmail(EmailTextBox.Text) ||
				datePicker.SelectedDate == null || 
				datePicker.SelectedDate >= DateTime.Today)

			{
				MessageBox.Show("Будь ласка, заповніть всі поля", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}


			// Перевірка на відповідність формату номера телефону
			if (!IsValidPhone(PhoneTextBox.Text))
			{
				MessageBox.Show("Введіть коректний номер телефону", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			// Підтвердження для редагування даних
			if (patient != null)
			{
				MessageBoxResult result = MessageBox.Show("Ви впевнені, що хочете зберегти зміни?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
			}

			LastName = LastNameTextBox.Text;
			FirstName = FirstNameTextBox.Text;
			MiddleName = MiddleNameTextBox.Text;
			DateOfBirth = new DateOnly (datePicker.SelectedDate.Value.Year, datePicker.SelectedDate.Value.Month, datePicker.SelectedDate.Value.Day);
			Address = AddressTextBox.Text;
			Email = EmailTextBox.Text;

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
