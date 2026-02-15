using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Clinic.Views.Admin.SecondaryWindows;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;
using LiveCharts.Wpf;
using LiveCharts;
using Microsoft.EntityFrameworkCore;
using Clinic.Views.Doctor.SecondaryWindows;
using Clinic.DBModels;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.Defaults;
using System.Linq;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.SKCharts;
using SkiaSharp;


namespace Clinic.Views.Admin
{
	/// <summary>
	/// Логика взаимодействия для FinancialPage.xaml
	/// </summary>
	public partial class FinancialPage : Page
	{
		public ObservableCollection<FinancialAccounting> FinancialAccountings { get; set; } = new ObservableCollection<FinancialAccounting>();
		public ObservableCollection<ISeries> SeriesCollection { get; set; } = new ObservableCollection<ISeries>();
		public ObservableCollection<Appointment> appointmentData { get; set; } = new ObservableCollection<Appointment>();

		private Employee employee;

		public FinancialPage(Employee employeeID)
		{
			InitializeComponent();

			DataContext = this;

			this.employee = employeeID;
		}

		private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshFinancialAccountings();
		}

		public void RefreshFinancialAccountings()
		{
			if (((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content != null && ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content != null)
			{
				string searchText = searchTextBox.Text.ToLower();
				string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content.ToString();
				bool ascendingOrder = ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content.ToString() == "За зростанням";

				var selectedTypes = TypesListBox.SelectedItems.Cast<string>().ToList();
				FinancialAccountings.Clear();
				List<FinancialAccounting> newFinancialAccountings;
				using (var context = new ClinicContext())
				{
					newFinancialAccountings = context.FinancialAccountings
					   .Where(fin =>
					   (string.IsNullOrEmpty(searchText) ||
					   fin.TransactionDescription.ToLower().Contains(searchText) ||
					   fin.TransactionType.ToLower().Contains(searchText))
					   && (!selectedTypes.Any() || selectedTypes.Contains(fin.TransactionType)))
					   .OrderByProperty(sortCriteria switch
					   {
						   "Датою" => nameof(FinancialAccounting.TransactionDate),
						   "Типом" => nameof(FinancialAccounting.TransactionType),
						   "Сумою" => nameof(FinancialAccounting.Amount),
						   _ => nameof(FinancialAccounting.TransactionDate), // Значення за замовчуванням для сортування
					   }, ascendingOrder)
					   .ToList();
				}



				foreach (var financialAccounting in newFinancialAccountings)
				{
					FinancialAccountings.Add(financialAccounting);
				}

				appointmentData.Clear();
				List<Appointment> newAppointments;
				using (var context = new ClinicContext())
				{
					newAppointments = context.Appointments.Include(a => a.AppointmentServices).ThenInclude(aps => aps.ServiceAppointment).Where(a => a.Status == "Закінчено" && a.TotalAmountPaid != null).ToList();
				}
				foreach (var appointment in newAppointments)
				{
					appointmentData.Add(appointment);
				}
				RefreshChartData();
			}
		}


		public void RefreshCriteria()
		{
			using (var context = new ClinicContext())
			{
				TypesListBox.Items.Clear();
				var Criteria = context.FinancialAccountings.Select(f => f.TransactionType).Distinct().ToList();
				foreach (string? criteria in Criteria)
				{
					TypesListBox.Items.Add(criteria);
				}
			}
		}

		public void RefreshChartData()
		{
			SeriesCollection.Clear();
			// Отримання даних з бази даних
			using (var context = new ClinicContext())
			{
				var year = DateTime.Now.AddMonths(-12).Year;
				var month = DateTime.Now.AddMonths(-12).Month;

				var today = DateTime.Today;
				var start = today.AddMonths(-11);
				var end = today;
				DateOnly startDate = new DateOnly(start.Year, start.Month, start.Day);
				DateOnly endDate = new DateOnly(end.Year, end.Month, end.Day);

				// Отримати фінансові операції за останні 12 місяців
				var financialDataIncome = context.FinancialAccountings
					.Where(f => f.TransactionDate >= new DateOnly(year, month, 1) && f.TransactionType == "Дохід")
					.GroupBy(f => new { f.TransactionDate.Value.Year, f.TransactionDate.Value.Month })
					.Select(group => new
					{
						Year = group.Key.Year,
						Month = group.Key.Month,
						TotalIncome = group.Sum(f => f.Amount)
					})
					.ToList();
				var financialDataExpenses = context.FinancialAccountings
					.Where(f => f.TransactionDate >= new DateOnly(year, month, 1) && f.TransactionType == "Витрати")
					.GroupBy(f => new { f.TransactionDate.Value.Year, f.TransactionDate.Value.Month })
					.Select(g => new KeyValuePair<DateTime, decimal>(new DateTime(g.Key.Year, g.Key.Month, 1), (decimal)g.Sum(f => f.Amount)))

					.ToList();
				// Отримати доходи з послуг за останні 12 місяців
				var appointmentData = context.Appointments
					.Include(a => a.AppointmentServices)
							.ThenInclude(ss => ss.ServiceAppointment)
					.Where(a => a.Date >= new DateOnly(year, month, 1) && a.Status == "Закінчено")
					.GroupBy(a => new { a.Date.Value.Year, a.Date.Value.Month })
					.Select(group => new
					{
						Year = group.Key.Year,
						Month = group.Key.Month,
						TotalIncome = group.Sum(a => a.TotalAmountPaid)
					})
					.ToList();

				// Об'єднання даних за місяцями
				var mergedDataIncome = appointmentData
					.GroupJoin(financialDataIncome,
						f => new { f.Year, f.Month },
						a => new { a.Year, a.Month },
						(f, a) => new { f, a })
					.SelectMany(
						x => x.a.DefaultIfEmpty(), // Використовуємо DefaultIfEmpty(), щоб уникнути null
						(x, a) => new KeyValuePair<DateTime, decimal>(new DateTime(x.f.Year, x.f.Month, 1), (decimal)(x.f.TotalIncome ?? 0) + (a?.TotalIncome ?? 0)))
					.ToList();

				// Заповнення всіх місяців у періоді з нульовими значеннями, якщо їх немає у вибірці
				var currentDate = startDate;
				while (currentDate <= endDate)
				{
					if (!mergedDataIncome.Any(vp => vp.Key.Year == currentDate.Year && vp.Key.Month == currentDate.Month))
					{
						mergedDataIncome.Add(new KeyValuePair<DateTime, decimal>(new DateTime(currentDate.Year, currentDate.Month, 1), 0));
					}
					if (!financialDataExpenses.Any(vp => vp.Key.Year == currentDate.Year && vp.Key.Month == currentDate.Month))
					{
						financialDataExpenses.Add(new KeyValuePair<DateTime, decimal>(new DateTime(currentDate.Year, currentDate.Month, 1), 0));
					}
					currentDate = currentDate.AddMonths(1);
				}

				mergedDataIncome.Sort((x, y) => x.Key.CompareTo(y.Key));
				financialDataExpenses.Sort((x, y) => x.Key.CompareTo(y.Key));
				// Візуалізація даних на графіку
				// Підготовка даних для графіка
				SeriesCollection.Add(
					new LineSeries<DateTimePoint>
					{
						Name = "Доходи",
						Values = new ObservableCollection<DateTimePoint>(mergedDataIncome.Select(x => new DateTimePoint(x.Key, (double?)x.Value)))
					});
				SeriesCollection.Add(new LineSeries<DateTimePoint>
				{
					Name = "Витрати",
					Values = new ObservableCollection<DateTimePoint>(financialDataExpenses.Select(x => new DateTimePoint(x.Key, (double?)x.Value)))

				}); ;

				chart.Series = SeriesCollection;
			}
		}

		public LiveChartsCore.SkiaSharpView.Axis[] XAxes { get; set; } =
		{
			new DateTimeAxis(TimeSpan.FromDays(30), date => date.ToString("MM/yy"))
		};
		private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshFinancialAccountings();
		}

		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			RefreshFinancialAccountings();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			searchTextBox.Text = string.Empty;
			sortOrderComboBox.SelectedIndex = 0;
			sortCriteriaComboBox.SelectedIndex = 0;
			TypesListBox.SelectedItems.Clear();
			RefreshCriteria();
			RefreshFinancialAccountings();

		}


		private void AddButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			FinancialAccountingWindow addFinancialAccountingWindow = new FinancialAccountingWindow();

			if (addFinancialAccountingWindow.ShowDialog() == true)
			{
				DateOnly transactionDate = addFinancialAccountingWindow.TransactionDate;
				string transactionType = addFinancialAccountingWindow.TransactionType;
				string transactionDescription = addFinancialAccountingWindow.TransactionDescription;
				decimal amount = addFinancialAccountingWindow.Amount;

				using (var context = new ClinicContext())
				{
					FinancialAccounting newFinancialAccounting = new FinancialAccounting
					{
						TransactionDate = transactionDate,
						TransactionType = transactionType,
						TransactionDescription = transactionDescription,
						Amount = amount,
						ManagerId = employee.EmployeeId
					};

					// Додавання працівника до контексту бази даних та збереження змін
					context.FinancialAccountings.Add(newFinancialAccounting);
					context.SaveChanges();

				}
				// Додаємо лог
				ActionLog.AddLog(employee.EmployeeId, "Додавання", $"Додано нову фінансову транзакцію: {transactionDescription}");
				MessageBox.Show("Фінансову транзакцію успішно додано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				RefreshFinancialAccountings();
			}

		}

		private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			FinancialAccounting dataObject = button.DataContext as FinancialAccounting;

			if (dataObject != null)
			{
				FinancialAccountingWindow editFinancialAccountingWindow = new FinancialAccountingWindow(dataObject);

				if (editFinancialAccountingWindow.ShowDialog() == true)
				{
					DateOnly transactionDate = editFinancialAccountingWindow.TransactionDate;
					string transactionType = editFinancialAccountingWindow.TransactionType;
					string transactionDescription = editFinancialAccountingWindow.TransactionDescription;
					decimal amount = editFinancialAccountingWindow.Amount;

					using (var context = new ClinicContext())
					{
						var existingFinancialAccounting = context.FinancialAccountings.FirstOrDefault(t => t.TransactionId == dataObject.TransactionId);

						existingFinancialAccounting.TransactionDate = transactionDate;
						existingFinancialAccounting.TransactionType = transactionType;
						existingFinancialAccounting.TransactionDescription = transactionDescription;
						existingFinancialAccounting.Amount = amount;
						existingFinancialAccounting.ManagerId = employee.EmployeeId;
						context.SaveChanges();
					}

					ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Змінено фінансову транзакцію: {transactionDescription}");
					MessageBox.Show("Фінансову транзакцію успішно відредаговано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshFinancialAccountings();
				}
			}
		}

		private void DeleteButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			FinancialAccounting dataObject = button.DataContext as FinancialAccounting;
			if (dataObject != null)
			{
				// Попередження перед видаленням
				MessageBoxResult result = MessageBox.Show($"Ви впевнені, що хочете видалити фінансову транзакцію '{dataObject.TransactionDescription}'?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
				using (var context = new ClinicContext())
				{

					// Видаляємо транзакцію, якщо немає зв'язаних записів
					context.FinancialAccountings.Remove(dataObject);
					context.SaveChanges();
				}
				ActionLog.AddLog(employee.EmployeeId, "Видалення", $"Видалено фінансову транзакцію: {dataObject.TransactionDescription}");
				MessageBox.Show("Фінансову транзакцію успішно видалено.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				// Оновлюємо список послуг
				RefreshFinancialAccountings();
			}
		}

		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(FinancialAccountings, new SKCartesianChart
			{
				Width = 1000,
				Height = 600,
				Series = SeriesCollection,
				LegendPosition = LiveChartsCore.Measure.LegendPosition.Right,
				Background = SKColors.White
			});

		}
	}

}
