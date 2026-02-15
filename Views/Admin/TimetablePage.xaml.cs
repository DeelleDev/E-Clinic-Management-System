using Clinic.DBModels;

using Clinic.Views.Admin.SecondaryWindows;
using iText.Kernel.Pdf.Canvas.Parser.ClipperLib;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Admin
{
    /// <summary>
    /// Логика взаимодействия для TimetablePage.xaml
    /// </summary>
    public partial class TimetablePage : System.Windows.Controls.Page
	{
		private int weekNumber = 0;
		string[] daysOfWeekNamesUkrainian = new string[] { "Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця", "Субота", "Неділя" };
		private Employee employee;

		public ObservableCollection<EmployeeSchedule> Timetable { get; set; } = new ObservableCollection<EmployeeSchedule>();

		public TimetablePage(Employee employee)
		{
			InitializeComponent();

			// Отримати номер тижня
			DateTime currentDate = DateTime.Now;
			System.Globalization.CultureInfo cultureInfo = System.Globalization.CultureInfo.CurrentCulture;
			System.Globalization.Calendar calendar = cultureInfo.Calendar;
			weekNumber = calendar.GetWeekOfYear(currentDate, cultureInfo.DateTimeFormat.CalendarWeekRule, cultureInfo.DateTimeFormat.FirstDayOfWeek);
			DataContext = this;


			this.employee = employee;
		}



		public void RefreshSchedule()
		{
			if (((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content != null && ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content != null)
			{
				string searchText = searchTextBox.Text.ToLower();
				string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content.ToString();
				bool ascendingOrder = ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content.ToString() == "За зростанням";

				var selectedSpecialties = specialtiesListBox.SelectedItems.Cast<string>().ToList();
				var selectedDepartments = departmentsListBox.SelectedItems.Cast<string>().ToList();

				Timetable.Clear();
				using (var context = new ClinicContext())
				{
					var employeesWithSchedule = context.Employees
						.Include(emp => emp.EmployeeSpecialty)
						.Where(emp =>
							(string.IsNullOrEmpty(searchText) ||
							emp.LastName.ToLower().Contains(searchText) ||
							emp.FirstName.ToLower().Contains(searchText) ||
							emp.MiddleName.ToLower().Contains(searchText) ||
							emp.EmployeeSpecialty.Name.ToLower().Contains(searchText) ||
							emp.Department.ToLower().Contains(searchText))
							&& emp.Role.ToLower().Contains("лікар") && (!selectedSpecialties.Any() || selectedSpecialties.Contains(emp.EmployeeSpecialty.Name)) && (!selectedDepartments.Any() || selectedDepartments.Contains(emp.Department))
							&& emp.Active == true)
						.OrderByProperty(sortCriteria switch
						{
							"ID" => nameof(Employee.EmployeeId),
							"Прізвищем" => nameof(Employee.LastName),
							"Спеціальністю" => nameof(Employee.EmployeeSpecialtyId),
							"Відділом" => nameof(Employee.Department),
							"Роллю" => nameof(Employee.Role),
							_ => nameof(Employee.EmployeeId), // Значення за замовчуванням для сортування
						}, ascendingOrder)
						.Select(emp => new EmployeeSchedule
						{
							Employee = emp,
							ScheduleForWeek = context.Schedules
								.Where(s => s.ScheduleEmployeeId == emp.EmployeeId && s.WeekNumber <= weekNumber)
								.Include(s => s.Times)
								.OrderByDescending(sch => sch.WeekNumber)
								.FirstOrDefault()
						});

					foreach (var employeeSchedule in employeesWithSchedule)
					{
						if (employeeSchedule.ScheduleForWeek != null)
						{
							var WeekNumber = employeeSchedule.ScheduleForWeek.WeekNumber;
							employeeSchedule.ScheduleForWeek.Times = employeeSchedule.ScheduleForWeek.Times.Where(t => t.Status == "Активний" || WeekNumber == weekNumber).ToList();
						}
						Timetable.Add(employeeSchedule);
					}

				}
			}
		}

		//Important:Видалити якщо немає записів, якщо є змінити статус часу та записів на скасований 
		private void DeleteButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою 
			Time dataObject = button.DataContext as Time;

			

			if (dataObject != null && dataObject.Weekday != null)
			{

				if (dataObject.Status == "Неактивний") return;
				using (var context = new ClinicContext())
				{

					// Перевірка наявності записів на цей час
					var existingAppointments = context.Appointments
						.Where(a => a.AppointmentEmployeeId == dataObject.TimeSchedule.ScheduleEmployeeId && a.Date == GetDateByWeekAndDay((int)dataObject.TimeSchedule.WeekNumber, (int)dataObject.Weekday) &&
									a.StartTime >= dataObject.StartTime && a.EndTime <= dataObject.EndTime && a.Status == "Заплановано")
						.ToList();

					if (existingAppointments.Any())
					{
						// Якщо є записи на цей час, запитайте підтвердження
						MessageBoxResult result = MessageBox.Show($"На цей час вже є записи пацієнтів. Якщо змінити час будуть скасовані {existingAppointments.Count} записів. Продовжити?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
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

					bool isExistingAppointments = existingAppointments.Any();

					if (dataObject.TimeSchedule.WeekNumber != weekNumber)
					{
						// Створюємо копію розкладу з іншим номером тижня
						var copiedSchedule = new Schedule
						{
							ScheduleEmployeeId = dataObject.TimeSchedule.ScheduleEmployeeId,
							CreationDate = DateOnly.FromDateTime(DateTime.Now),
							WeekNumber = weekNumber
						};

						// Копіюємо всі часи (Times) з поточного розкладу в копію
						foreach (var time in dataObject.TimeSchedule.Times)
						{


							var copiedTime = new Time
							{
								TimeScheduleId = copiedSchedule.ScheduleId,
								Weekday = time.Weekday,
								StartTime = time.StartTime,
								EndTime = time.EndTime,
								AppointmentTime = time.AppointmentTime,
								Status = time.Status
							};

							if (time.TimeId == dataObject.TimeId && !isExistingAppointments)
							{
								continue;
							}
							else if (time.TimeId == dataObject.TimeId)
							{
								copiedTime.Status = "Неактивний";
							}

							// Додаємо копію часу до копії розкладу
							copiedSchedule.Times.Add(copiedTime);

							// Додаємо копію часу до контексту
							context.Times.Add(copiedTime);

						}

						// Додаємо копію розкладу до контексту
						context.Schedules.Add(copiedSchedule);

					}
					else
					{
						// Видаляємо час з поточного розкладу
						var existingTime = context.Times.FirstOrDefault(t => t.TimeId == dataObject.TimeId);
						if (isExistingAppointments)
						{
							existingTime.Status = "Неактивний";
						}
						else
							context.Times.Remove(existingTime);
					}

					// Зберігаємо зміни в базі даних
					context.SaveChanges();
				}
				// Додаємо лог
				ActionLog.AddLog(employee.EmployeeId, "Видалення", $"Видалено час з розкладу {dataObject.TimeSchedule.ScheduleEmployee.ShortNameAndSpecialty}: {dataObject.StartTime} - {dataObject.EndTime} у день {daysOfWeekNamesUkrainian[(int)(dataObject.Weekday - 1)]} тиждень №{dataObject.TimeSchedule.WeekNumber}");
				MessageBox.Show("Час успішно видалено.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				RefreshSchedule();
			}
		}

		private DateOnly? GetDateByWeekAndDay(int weekNumber, int weekDay)
		{
			// Визначаємо перший день року (01 січня) та його день тижня
			DateTime startOfYear = new DateTime(DateTime.Now.Year, 1, 1);
			int startDayOfWeek = (int)startOfYear.DayOfWeek;

			// Визначаємо дату першого дня тижня відповідно до номера тижня та дня тижня
			DateTime firstWeekDay = startOfYear.AddDays(7 * (weekNumber - 1) - startDayOfWeek + weekDay);

			return new DateOnly(firstWeekDay.Year, firstWeekDay.Month, firstWeekDay.Day);
		}
		private void EditButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою 
			Time dataObject = button.DataContext as Time;

			if (dataObject != null && dataObject.Weekday != null)
			{
				if (dataObject.Status == "Неактивний") return;

				TimeWindow addTimeWindow = new TimeWindow(dataObject.TimeSchedule, dataObject.TimeSchedule.ScheduleEmployee.FullName + " " + daysOfWeekNamesUkrainian[(int)(dataObject.Weekday - 1)], weekNumber, dataObject);


				if (addTimeWindow.ShowDialog() == true)
				{
					TimeOnly startTime = addTimeWindow.startTime;
					TimeOnly endTime = addTimeWindow.endTime;
					TimeOnly appointmentTime = addTimeWindow.appointmentTime;
					string status = dataObject.Status;

					using (var context = new ClinicContext())
					{

						if (dataObject.TimeSchedule.WeekNumber != weekNumber)
						{
							// Створюємо копію розкладу з іншим номером тижня
							var copiedSchedule = new Schedule
							{
								ScheduleEmployeeId = dataObject.TimeSchedule.ScheduleEmployeeId,
								CreationDate = DateOnly.FromDateTime(DateTime.Now),
								WeekNumber = weekNumber
							};

							// Копіюємо всі часи (Times) з поточного розкладу в копію
							foreach (var time in dataObject.TimeSchedule.Times)
							{
								var copiedTime = new Time
								{
									TimeScheduleId = copiedSchedule.ScheduleId,
									Weekday = time.Weekday,
									StartTime = time.StartTime,
									EndTime = time.EndTime,
									AppointmentTime = time.AppointmentTime,
									Status = time.Status
								};

								if (time.TimeId == dataObject.TimeId && status == "Неактивний")
								{

									copiedTime.Status = status;

									// Додаємо копію часу до копії розкладу
									copiedSchedule.Times.Add(copiedTime);

									// Додаємо копію часу до контексту
									context.Times.Add(copiedTime);

									var newTime = new Time
									{
										TimeScheduleId = dataObject.TimeSchedule.ScheduleId,
										Weekday = int.Parse(button.Tag.ToString()),
										StartTime = startTime,
										EndTime = endTime,
										AppointmentTime = appointmentTime,
										Status = "Активний"
									};
									copiedSchedule.Times.Add(newTime);
									context.Times.Add(newTime);

								}
								else if (time.TimeId == dataObject.TimeId)
								{
									copiedTime.StartTime = startTime;
									copiedTime.EndTime = endTime;
									copiedTime.AppointmentTime = appointmentTime;


									// Додаємо копію часу до копії розкладу
									copiedSchedule.Times.Add(copiedTime);

									// Додаємо копію часу до контексту
									context.Times.Add(copiedTime);
								}
							}

							// Додаємо копію розкладу до контексту
							context.Schedules.Add(copiedSchedule);


						}
						else
						{

							if (status == "Неактивний")
							{

								var existingTime = context.Times.FirstOrDefault(t => t.TimeId == dataObject.TimeId);
								existingTime.Status = status;
								var newTime = new Time
								{
									TimeScheduleId = dataObject.TimeSchedule.ScheduleId,
									Weekday = int.Parse(button.Tag.ToString()),
									StartTime = startTime,
									EndTime = endTime,
									AppointmentTime = appointmentTime,
									Status = "Активний"
								};
								existingTime.TimeSchedule.Times.Add(newTime);
								context.Times.Add(newTime);

							}
							else
							{

								var existingTime = context.Times.FirstOrDefault(t => t.TimeId == dataObject.TimeId);

								// Оновлюємо дані часу
								existingTime.StartTime = startTime;
								existingTime.EndTime = endTime;
								existingTime.AppointmentTime = appointmentTime;
							}
						}
						// Зберігаємо зміни в базі даних
						context.SaveChanges();
					}
					ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Змінено час {dataObject.TimeSchedule.ScheduleEmployee.ShortNameAndSpecialty}: {dataObject.StartTime} - {dataObject.EndTime} у день {daysOfWeekNamesUkrainian[(int)(dataObject.Weekday - 1)]} тиждень №{dataObject.TimeSchedule.WeekNumber}");
					MessageBox.Show("Час успішно відредаговано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshSchedule();
				}

			}
		}
		private void AddButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			EmployeeSchedule dataObject = button.DataContext as EmployeeSchedule;

			if (dataObject != null)
			{
				TimeWindow addTimeWindow = new TimeWindow(dataObject.ScheduleForWeek, dataObject.Employee.FullName + " " + daysOfWeekNamesUkrainian[int.Parse(button.Tag.ToString()) - 1], weekNumber, int.Parse(button.Tag.ToString()));


				if (addTimeWindow.ShowDialog() == true)
				{
					TimeOnly startTime = addTimeWindow.startTime;
					TimeOnly endTime = addTimeWindow.endTime;
					TimeOnly appointmentTime = addTimeWindow.appointmentTime;


					using (var context = new ClinicContext())
					{
						if (dataObject.ScheduleForWeek == null)
						{
							// Створюємо новий розклад
							dataObject.ScheduleForWeek = new Schedule
							{
								ScheduleEmployeeId = dataObject.Employee.EmployeeId,
								CreationDate = DateOnly.FromDateTime(DateTime.Now),
								WeekNumber = weekNumber
							};

							// Додаємо розклад до контексту
							context.Schedules.Add(dataObject.ScheduleForWeek);

						}
						else if (dataObject.ScheduleForWeek.WeekNumber != weekNumber)
						{
							// Створюємо копію розкладу з іншим номером тижня
							var copiedSchedule = new Schedule
							{
								ScheduleEmployeeId = dataObject.ScheduleForWeek.ScheduleEmployeeId,
								CreationDate = DateOnly.FromDateTime(DateTime.Now),
								WeekNumber = weekNumber
							};

							// Копіюємо всі часи (Times) з поточного розкладу в копію
							foreach (var time in dataObject.ScheduleForWeek.Times)
							{
								var copiedTime = new Time
								{
									TimeScheduleId = copiedSchedule.ScheduleId,
									Weekday = time.Weekday,
									StartTime = time.StartTime,
									EndTime = time.EndTime,
									AppointmentTime = time.AppointmentTime,
									Status = time.Status
								};

								// Додаємо копію часу до копії розкладу
								copiedSchedule.Times.Add(copiedTime);

								// Додаємо копію часу до контексту
								context.Times.Add(copiedTime);
							}

							// Додаємо копію розкладу до контексту
							context.Schedules.Add(copiedSchedule);

							// Замінюємо поточний розклад на копію
							dataObject.ScheduleForWeek = copiedSchedule;
						}

						var newTime = new Time
						{
							TimeScheduleId = dataObject.ScheduleForWeek.ScheduleId, // Посилання на розклад
							Weekday = int.Parse(button.Tag.ToString()), // Номер дня тижня
							StartTime = startTime, // Початковий час
							EndTime = endTime, // Кінцевий час
							AppointmentTime = appointmentTime, // Час прийому
							Status = "Активний"
						};
						dataObject.ScheduleForWeek.Times.Add(newTime);
						// Додаємо час до контексту
						context.Times.Add(newTime);

						// Зберігаємо зміни в базі даних
						context.SaveChanges();
					}
					ActionLog.AddLog(employee.EmployeeId, "Додавання", $"Додано час: {startTime} - {endTime} у день {daysOfWeekNamesUkrainian[int.Parse(button.Tag.ToString()) - 1]} тиждень №{weekNumber}");
					MessageBox.Show("Час успішно додано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshSchedule();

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
			RefreshSchedule();
		}
		private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshSchedule();
		}
		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			RefreshSchedule();
		}
		private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			searchTextBox.Text = string.Empty;
			sortOrderComboBox.SelectedIndex = 0;
			sortCriteriaComboBox.SelectedIndex = 0;
			specialtiesListBox.SelectedItems.Clear();
			departmentsListBox.SelectedItems.Clear();
			RefreshCriteria();
			RefreshSchedule();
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

		public class EmployeeSchedule
		{
			public Employee Employee { get; set; }
			public Schedule? ScheduleForWeek { get; set; }
		}

		private void ButtonPrevious_Click(object sender, RoutedEventArgs e)
		{
			weekNumber--;
			updateHeaders();
			RefreshSchedule();
		}

		private void ButtonNext_Click(object sender, RoutedEventArgs e)
		{
			weekNumber++;
			updateHeaders();
			RefreshSchedule();
		}
		public void updateHeaders()
		{
			DateTime currentDate = DateTime.Now;
			System.Globalization.CultureInfo cultureInfo = System.Globalization.CultureInfo.CurrentCulture;
			System.Globalization.Calendar calendar = cultureInfo.Calendar;
			selectedWeekLabel.Content = GetDatesOfWeek(calendar.GetYear(currentDate), weekNumber)[0].ToString() + " - " + GetDatesOfWeek(calendar.GetYear(currentDate), weekNumber)[6].ToString();



			for (int i = 1; i < 8; i++)
			{
				((TextBlock)((Border)headersGrid.Children[i]).Child).Text = daysOfWeekNamesUkrainian[i - 1].ToString() + "\n" + GetDatesOfWeek(calendar.GetYear(currentDate), weekNumber)[i - 1].ToString();
			}
		}
		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Timetable, selectedWeekLabel.Content.ToString());

		}
	}
}
