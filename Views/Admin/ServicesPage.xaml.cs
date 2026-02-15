
using Clinic.DBModels;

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
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Admin
{
    /// <summary>
    /// Логика взаимодействия для ServicesRegistryPage.xaml
    /// </summary>
    public partial class ServicesPage : Page
	{
		private Employee employee;

		public ObservableCollection<Service> Serviceses { get; set; } = new ObservableCollection<Service>();

		public ServicesPage(Employee employee)
		{
			InitializeComponent();
			DataContext = this;

			this.employee = employee;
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
							&& ((!selectedSpecialties.Any() || serv.SpecialtyServices.Any(ss => selectedSpecialties.Contains(ss.ServiceSpecialty.Name)))
								&& (!selectedCategories.Any() || selectedCategories.Contains(serv.Category))))
						.OrderByProperty(sortCriteria switch
						{
							"ID" => nameof(Service.ServiceId),
							"Прізвищем" => nameof(Service.Category),
							"Спеціальністю" => nameof(Service.SpecialtyServices.Count),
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

		public void RefreshCriteria()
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

		private void AddButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{



			ServiceWindow addServiceWindow = new ServiceWindow();


			if (addServiceWindow.ShowDialog() == true)
			{
				string serviceName = addServiceWindow.serviceName;
				string description = addServiceWindow.Description;
				string category = addServiceWindow.Category;
				decimal cost = addServiceWindow.Cost;
				List<string> specialties = addServiceWindow.Specialties;

				using (var context = new ClinicContext())
				{
					// Створюємо новий об'єкт Service
					var newService = new Service
					{
						Name = serviceName,
						Description = description,
						Category = category,
						Cost = cost
					};

					// Додаємо нову послугу до контексту
					context.Services.Add(newService);

					// Зберігаємо зміни в базі даних
					context.SaveChanges();

					// Додавання спеціальностей до нової послуги
					foreach (var specialtyName in specialties)
					{
						// Знайдемо спеціальність у базі даних за її ім'ям
						var specialty = context.Specialties.FirstOrDefault(s => s.Name == specialtyName);
						if (specialty != null)
						{
							// Створюємо зв'язок між послугою та спеціальністю
							var serviceSpecialty = new SpecialtyService { ServiceSpecialtyId = newService.ServiceId, SpecialtyServiceId = specialty.SpecialtyId };
							// Додаємо зв'язок до контексту
							context.SpecialtyServices.Add(serviceSpecialty);
						}

					}

					// Зберігаємо зміни до контексту бази даних
					context.SaveChanges();
				}
				// Додаємо лог
				ActionLog.AddLog(employee.EmployeeId, "Додавання", $"Додано нову послугу: {serviceName}");
				MessageBox.Show("Послугу успішно додано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				RefreshServices();
			}

		}

		private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Service dataObject = button.DataContext as Service;


			if (dataObject != null)
			{
				ServiceWindow updateServiceWindow = new ServiceWindow(dataObject);


				if (updateServiceWindow.ShowDialog() == true)
				{
					string serviceName = updateServiceWindow.serviceName;
					string description = updateServiceWindow.Description;
					string category = updateServiceWindow.Category;
					decimal cost = updateServiceWindow.Cost;
					List<string> specialties = updateServiceWindow.Specialties;

					using (var context = new ClinicContext())
					{
						// Отримати послугу за її ідентифікатором
						var serviceToUpdate = context.Services.FirstOrDefault(s => s.ServiceId == dataObject.ServiceId);
						if (serviceToUpdate != null)
						{
							// Оновити властивості послуги
							serviceToUpdate.Name = serviceName;
							serviceToUpdate.Description = description;
							serviceToUpdate.Category = category;
							serviceToUpdate.Cost = cost;

							// Оновити спеціальності послуги

							// Спочатку видалити всі попередні зв'язки між послугою та спеціальностями
							foreach (var specialtyService in context.SpecialtyServices.Where(ss => ss.ServiceSpecialtyId == serviceToUpdate.ServiceId).ToList())
							{
								context.SpecialtyServices.Remove(specialtyService);
							}

							// Додати нові зв'язки для обраного списку спеціальностей
							foreach (var specialtyName in specialties)
							{
								var specialty = context.Specialties.FirstOrDefault(s => s.Name == specialtyName);
								if (specialty != null)
								{
									var serviceSpecialty = new SpecialtyService { ServiceSpecialty = serviceToUpdate, SpecialtyServiceNavigation = specialty };
									context.SpecialtyServices.Add(serviceSpecialty);
								}
							}

							// Позначити об'єкт для оновлення в контексті EF Core
							context.Update(serviceToUpdate);

							// Зберегти зміни до бази даних
							context.SaveChanges();
						}
					}
					ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Змінено послугу: {serviceName}");
					MessageBox.Show("Послугу успішно відредаговано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshServices();

				}
			}
		}


		private void DeleteButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Service dataObject = button.DataContext as Service;

			if (dataObject != null)
			{
				// Попередження перед видаленням
				MessageBoxResult result = MessageBox.Show($"Ви впевнені, що хочете видалити послугу '{dataObject.Name}'?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
				using (var context = new ClinicContext())
				{
					// Перевіряємо, чи є зв'язані записи у таблиці AppointmentService
					bool hasLinkedAppointmentServices = context.AppointmentServices.Any(aps => aps.ServiceAppointmentId == dataObject.ServiceId);

					if (hasLinkedAppointmentServices)
					{
						// Якщо є зв'язані записи, виводимо повідомлення і припиняємо видалення
						MessageBox.Show("Неможливо видалити послугу, оскільки вона має зв'язані записи у медичних картках пацієнтів.", "Помилка видалення", MessageBoxButton.OK, MessageBoxImage.Error);
						return;
					}

					// Спочатку видалити всі попередні зв'язки між послугою та спеціальностями
					foreach (var specialtyService in context.SpecialtyServices.Where(ss => ss.ServiceSpecialtyId == dataObject.ServiceId).ToList())
					{
						context.SpecialtyServices.Remove(specialtyService);
					}

					// Видаляємо послугу, якщо немає зв'язаних записів
					context.Services.Remove(dataObject);
					context.SaveChanges();
				}
				// Додаємо лог
				ActionLog.AddLog(employee.EmployeeId, "Видалення", $"Видалено послугу: {dataObject.Name}");
				MessageBox.Show("Послугу успішно видалено.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				// Оновлюємо список послуг
				RefreshServices();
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

		private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			searchTextBox.Text = string.Empty;
			sortOrderComboBox.SelectedIndex = 0;
			sortCriteriaComboBox.SelectedIndex = 0;
			specialtiesListBox.SelectedItems.Clear();
			categoriesListBox.SelectedItems.Clear();
			RefreshCriteria();
			RefreshServices();
		}
		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Serviceses);

		}
	}
}
