
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Clinic.Views.Admin.SecondaryWindows;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;
using Microsoft.EntityFrameworkCore;
using Clinic.DBModels;


namespace Clinic.Views.Admin
{
    /// <summary>
    /// Логика взаимодействия для ExaminationPage.xaml
    /// </summary>
    public partial class ExaminationPage : Page
	{
		private Employee employee;

		public ObservableCollection<Examination> Examinations { get; set; } = new ObservableCollection<Examination>();

		public ExaminationPage(Employee employee)
		{
			InitializeComponent();

			DataContext = this;
			this.employee = employee;
		}

		private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshExaminations();
		}

		public void RefreshExaminations()
		{
			if (((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content != null && ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content != null)
			{
				string searchText = searchTextBox.Text.ToLower();
				string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content.ToString();
				bool ascendingOrder = ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content.ToString() == "За зростанням";

				var selectedCategories = examinationsListBox.SelectedItems.Cast<string>().ToList();
				Examinations.Clear();
				using (var context = new ClinicContext())
				{
					var newExaminations = context.Examinations

						.Include(ex => ex.AppointmentExaminations)
						.Where(exam => (string.IsNullOrEmpty(searchText) || exam.Name.ToLower().Contains(searchText) || exam.Category.ToLower().Contains(searchText))
							&& (!selectedCategories.Any() || selectedCategories.Contains(exam.Category)))
						.OrderByProperty(sortCriteria switch
						{
							"ID" => nameof(Examination.ExaminationId),
							"Назвою" => nameof(Examination.Name),
							"Категорією" => nameof(Examination.Category),
							_ => nameof(Examination.ExaminationId), // Значення за замовчуванням для сортування
						}, ascendingOrder)
						.ToList();
						



					foreach (var examination in newExaminations)
					{
						Examinations.Add(examination);
					}

				}
			}
		}


		public void RefreshCriteria()
		{
			using (var context = new ClinicContext())
			{
				examinationsListBox.Items.Clear();
				var Criteria = context.Examinations.Select(exam => exam.Category).Distinct().ToList();
				foreach (string? criteria in Criteria)
				{
					examinationsListBox.Items.Add(criteria);
				}
			}
		}

		private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshExaminations();
		}

		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			RefreshExaminations();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			searchTextBox.Text = string.Empty;
			sortOrderComboBox.SelectedIndex = 0;
			sortCriteriaComboBox.SelectedIndex = 0;
			examinationsListBox.SelectedItems.Clear();
			RefreshCriteria();
			RefreshExaminations();

		}


		private void AddButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			ExaminationWindow addExaminationWindow = new ExaminationWindow();

			if (addExaminationWindow.ShowDialog() == true)
			{
				string name = addExaminationWindow.ExaminationName;
				string category = addExaminationWindow.Category;
				using (var context = new ClinicContext())
				{
					Examination newExamination = new Examination
					{
						Name = name,
						Category = category
					};

					// Додавання працівника до контексту бази даних та збереження змін
					context.Examinations.Add(newExamination);
					context.SaveChanges();

				}
				ActionLog.AddLog(employee.EmployeeId, "Додавання", $"Додано нове обстеження: {name}");
				MessageBox.Show("Нове обстеження успішно додано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

				RefreshExaminations();
			}

		}

		private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Examination dataObject = button.DataContext as Examination;

			if (dataObject != null)
			{
				ExaminationWindow addExaminationWindow = new ExaminationWindow(dataObject);

				if (addExaminationWindow.ShowDialog() == true)
				{
					string name = addExaminationWindow.ExaminationName;
					string category = addExaminationWindow.Category;

					using (var context = new ClinicContext())
					{
						var existingExamination = context.Examinations.FirstOrDefault(t => t.ExaminationId == dataObject.ExaminationId);

						existingExamination.Name = name;
						existingExamination.Category = category;

						// Зберігаємо зміни в базі даних
						context.SaveChanges();
					}
					ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Змінено обстеження: {name}");
					MessageBox.Show("Обстеження успішно відредаговано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshExaminations();
				}
			}
		}
		private void DeleteButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Examination dataObject = button.DataContext as Examination;

			if (dataObject != null)
			{
				// Попередження перед видаленням
				MessageBoxResult result = MessageBox.Show($"Ви впевнені, що хочете видалити обстеження '{dataObject.Name}'?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;

				using (var context = new ClinicContext())
				{
					// Перевіряємо, чи є зв'язані записи у таблиці AppointmentService
					bool hasLinkedAppointmentServices = context.AppointmentExaminations.Any(ae => ae.ExaminationAppointmentId == dataObject.ExaminationId);

					if (hasLinkedAppointmentServices)
					{
						// Якщо є зв'язані записи, виводимо повідомлення і припиняємо видалення
						MessageBox.Show("Неможливо видалити обстеження, оскільки воно має зв'язані записи у медичних картках пацієнтів.", "Помилка видалення", MessageBoxButton.OK, MessageBoxImage.Error);
						return;
					}

					// Видаляємо обстеження, якщо немає зв'язаних записів
					context.Examinations.Remove(dataObject);
					context.SaveChanges();
				}
				// Додаємо лог
				ActionLog.AddLog(employee.EmployeeId, "Видалення", $"Видалено обстеження: {dataObject.Name}");
				MessageBox.Show("Обстеження успішно видалено.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				// Оновлюємо список послуг
				RefreshExaminations();
			}
		}

		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Examinations);

		}
	}



}
