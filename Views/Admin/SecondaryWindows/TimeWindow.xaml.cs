
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Clinic.DBModels;

using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Admin.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для TimeWindow.xaml
    /// </summary>
    public partial class TimeWindow : Window
	{
		private Schedule? schedule;
		private int WeekNumber;
		private int WeekDay;

		internal TimeOnly startTime;
		internal TimeOnly endTime;
		internal TimeOnly appointmentTime;
		string status;
		public Time DataObject { get; }

		public TimeWindow(Schedule? scheduleForWeek, string info, int weekNumber, int weekDay)
		{
			InitializeComponent();

			this.schedule = scheduleForWeek;
			Info.Content = info;
			WeekNumber = weekNumber;
			WeekDay = weekDay;
		}
		public TimeWindow(Schedule? scheduleForWeek, string info, int weekNumber)
		{
			InitializeComponent();

			this.schedule = scheduleForWeek;
			Info.Content = info;
			WeekNumber = weekNumber;
		}
		public TimeWindow(Schedule? scheduleForWeek, string info, int weekNumber, Time dataObject) : this(scheduleForWeek, info, weekNumber)
		{
			DataObject = dataObject;
			WeekDay = (int)dataObject.Weekday;
			if (dataObject.AppointmentTime != null && dataObject.StartTime != null && dataObject.EndTime != null)
			{
				ComboBoxItem item;
				item = time1.Items
				.OfType<ComboBoxItem>()
				.FirstOrDefault(item => item.Content.ToString() == dataObject.AppointmentTime.Value.Minute.ToString());
				time1.SelectedItem = item;
				item = time2.Items
					.OfType<ComboBoxItem>()
					.FirstOrDefault(item => item.Content.ToString() == dataObject.StartTime.Value.ToString(@"HH\:mm"));
				time2.SelectedItem = item;
				item = time3.Items
					.OfType<ComboBoxItem>()
					.FirstOrDefault(item => item.Content.ToString() == dataObject.EndTime.Value.ToString(@"HH\:mm"));
				time3.SelectedItem = item;
			}
		}

		private void AddTimeButton_Click(object sender, RoutedEventArgs e)
		{
			// Валідація даних
			if (IsValidData())
			{
				status = "Активний";

				if (DataObject != null)
				{
					using (var context = new ClinicContext())
					{
						// Перевірка наявності записів на цей час
						var existingAppointments = context.Appointments
							.Where(a => a.AppointmentEmployeeId == schedule.ScheduleEmployeeId && a.Date == GetDateByWeekAndDay() &&
										a.StartTime >= startTime && a.EndTime <= endTime && a.Status == "Заплановано")
							.ToList();

						if (existingAppointments.Any())
						{
							// Якщо є записи на цей час, запитайте підтвердження
							MessageBoxResult result = MessageBox.Show($"На цей час вже є записи пацієнтів. Якщо змінити час будуть скасовані {existingAppointments.Count} записів. Продовжити?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
							if (result == MessageBoxResult.No || result == MessageBoxResult.None || result == MessageBoxResult.Cancel)
							{
								return;
							}
							status = "Неактивний";
							// Оновлюємо статус для кожного запису
							foreach (var appointment in existingAppointments)
							{
								appointment.Status = "Відмінити";
							}
						}
					}
				}
				ComboBoxItem comboBoxItem1 = time1.SelectedItem as ComboBoxItem;
				ComboBoxItem comboBoxItem2 = time2.SelectedItem as ComboBoxItem;
				ComboBoxItem comboBoxItem3 = time3.SelectedItem as ComboBoxItem;
				appointmentTime = TimeOnly.Parse("0:" + comboBoxItem1.Content.ToString());
				startTime = TimeOnly.Parse(comboBoxItem2.Content.ToString());
				endTime = TimeOnly.Parse(comboBoxItem3.Content.ToString());
				DialogResult = true;
			}
		}

		private bool IsValidData()
		{
			ComboBoxItem comboBoxItem2 = time2.SelectedItem as ComboBoxItem;
			ComboBoxItem comboBoxItem3 = time3.SelectedItem as ComboBoxItem;
			// Перевірка чи встановлені час початку та кінця
			if (comboBoxItem2 == null || comboBoxItem3 == null)
			{
				MessageBox.Show("Будь ласка, виберіть час початку та кінця", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return false;
			}

			// Перевірка на те, чи час початку раніше за час кінця
			if (TimeOnly.Parse(comboBoxItem2.Content.ToString()) >= TimeOnly.Parse(comboBoxItem3.Content.ToString()))
			{
				MessageBox.Show("Час початку повинен бути раніше за час кінця", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return false;
			}
			if (schedule != null)
			{
				foreach (var existingTime in schedule.Times.Where(t => t.Status == "Активний").ToList())
				{
					if (WeekNumber == schedule.WeekNumber && WeekDay == existingTime.Weekday && (DataObject == null || existingTime != DataObject))
					{
						TimeOnly newStartTime = TimeOnly.Parse(comboBoxItem2.Content.ToString());
						TimeOnly newEndTime = TimeOnly.Parse(comboBoxItem3.Content.ToString());
						if ((newStartTime >= existingTime.StartTime && newStartTime < existingTime.EndTime) || // перевірка початку
						(newEndTime > existingTime.StartTime && newEndTime <= existingTime.EndTime) ||   // перевірка кінця
						(newStartTime <= existingTime.StartTime && newEndTime >= existingTime.EndTime))  // перевірка повного перетину
						{

							MessageBox.Show("Часи перетинаються з існуючими часами в базі даних. Виберіть інший час або змініть існуючий.");
							return false;

						}
					}
				}
			}
			return true;
		}

		private void time_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			time2.Items.Clear();
			time3.Items.Clear();
			time2.IsEnabled = true;
			time3.IsEnabled = true;

			ComboBoxItem comboBoxItem = time1.SelectedItem as ComboBoxItem;
			int interval = int.Parse(comboBoxItem.Content.ToString());

			for (int hour = 0; hour < 24; hour++)
			{
				for (int minute = 0; minute < 60; minute += interval) // проміжок кожні 10 хвилин
				{
					string time = $"{hour:D2}:{minute:D2}"; // форматування години та хвилини
					ComboBoxItem item1 = new ComboBoxItem();
					ComboBoxItem item2 = new ComboBoxItem();

					item1.Content = time;
					item2.Content = time;
					time2.Items.Add(item1);
					time3.Items.Add(item2);
				}
			}
		}

		private DateOnly? GetDateByWeekAndDay()
		{
			// Визначаємо перший день року (01 січня) та його день тижня
			DateTime startOfYear = new DateTime(DateTime.Now.Year, 1, 1);
			int startDayOfWeek = (int)startOfYear.DayOfWeek;

			// Визначаємо дату першого дня тижня відповідно до номера тижня та дня тижня
			DateTime firstWeekDay = startOfYear.AddDays(7 * (WeekNumber - 1) - startDayOfWeek + WeekDay-1);

			return new DateOnly(firstWeekDay.Year, firstWeekDay.Month, firstWeekDay.Day);
		}
		private void close(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.DragMove();
		}
	}
}
