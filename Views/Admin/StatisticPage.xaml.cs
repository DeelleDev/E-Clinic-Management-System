using Clinic.DBModels;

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
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveCharts.Defaults;
using DateTimePoint = LiveChartsCore.Defaults.DateTimePoint;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using LiveCharts.Wpf;
using LiveCharts;
using Microsoft.EntityFrameworkCore;
namespace Clinic.Views.Admin
{
	/// <summary>
	/// Логика взаимодействия для StatisticPage.xaml
	/// </summary>
	public partial class StatisticPage : Page
	{

		// Колекції серій та міток для кожного графіка
		public ObservableCollection<ISeries> PatientVisitsPerMonthSeriesCollection { get; set; } = new ObservableCollection<ISeries>();
		public ObservableCollection<ISeries> PatientAgeDistributionSeriesCollection { get; set; } = new ObservableCollection<ISeries>();
		public ObservableCollection<ISeries> PopularServicesSeriesCollection { get; set; } = new ObservableCollection<ISeries>();

		public ObservableCollection<ISeries> DoctorAppointmentsSeriesCollection { get; set; } = new ObservableCollection<ISeries>();

		public ObservableCollection<KeyValuePair<string, int>> PatientVisitsPerMonth { get; set; } = new ObservableCollection<KeyValuePair<string, int>>();
		public ObservableCollection<KeyValuePair<string, int>> PatientAgeDistribution { get; set; } = new ObservableCollection<KeyValuePair<string, int>>();
		public ObservableCollection<KeyValuePair<string, int>> PopularServices { get; set; } = new ObservableCollection<KeyValuePair<string, int>>();
		public ObservableCollection<KeyValuePair<string, int>> DoctorAppointments { get; set; } = new ObservableCollection<KeyValuePair<string, int>>();

		public StatisticPage()
		{
			InitializeComponent();
			DataContext = this;
			datePicker2.SelectedDate = DateTime.Now;
			datePicker4.SelectedDate = DateTime.Now;

			datePicker1.SelectedDateChanged += datePicker_DateChanged1;
			datePicker2.SelectedDateChanged += datePicker_DateChanged1;
			datePicker3.SelectedDateChanged += datePicker_DateChanged2;
			datePicker4.SelectedDateChanged += datePicker_DateChanged2;

		}

		// Метод для відображення кількості відвідувань пацієнтів за кожен місяць за останні 12 місяців
		public void DisplayPatientVisitsPerMonth()
		{
			PatientVisitsPerMonth.Clear();
			PatientVisitsPerMonthSeriesCollection.Clear();
			var today = DateTime.Today;
			var start = today.AddMonths(-11);
			var end = today;
			DateOnly startDate = new DateOnly(start.Year, start.Month, start.Day);
			DateOnly endDate = new DateOnly(end.Year, end.Month, end.Day);

			using (var context = new ClinicContext())
			{
				var visitsPerMonth = context.Appointments
				.Where(a => a.Date >= startDate && a.Date <= endDate && a.Status == "Закінчено")
				.GroupBy(a => new { Year = a.Date.Value.Year, Month = a.Date.Value.Month })
				.OrderBy(g => g.Key.Year)
				.ThenBy(g => g.Key.Month)
				.Select(g => new KeyValuePair<DateTime, int>(new DateTime(g.Key.Year, g.Key.Month, 1), g.Count()))
				.ToList();

				// Заповнення всіх місяців у періоді з нульовими значеннями, якщо їх немає у вибірці
				var currentDate = startDate;
				while (currentDate <= endDate)
				{
					if (!visitsPerMonth.Any(vp => vp.Key.Year == currentDate.Year && vp.Key.Month == currentDate.Month))
					{
						visitsPerMonth.Add(new KeyValuePair<DateTime, int>(new DateTime(currentDate.Year, currentDate.Month, 1), 0));
					}
					currentDate = currentDate.AddMonths(1);
				}

				visitsPerMonth.Sort((x, y) => x.Key.CompareTo(y.Key));

				var visitsPerMonthLineSeries = new LineSeries<DateTimePoint>
				{
					Values = new ObservableCollection<DateTimePoint>(visitsPerMonth.Select(x => new DateTimePoint(x.Key, x.Value)))
				};
				PatientVisitsPerMonthSeriesCollection.Add(visitsPerMonthLineSeries);


				foreach (var visit in visitsPerMonth)
					PatientVisitsPerMonth.Add(new KeyValuePair<string, int>(visit.Key.ToString("MM.yyyy"), visit.Value));
			}
		}


		// Метод для відображення розподілу пацієнтів за віковими групами
		public void DisplayPatientAgeDistribution()
		{
			PatientAgeDistribution.Clear();
			PatientAgeDistributionSeriesCollection.Clear();
			var ageGroups = new List<string> { "0-18", "19-35", "36-50", "51-65", "66+" };
			using (var context = new ClinicContext())
			{
				var patients = context.Patients.ToList(); // Отримати всіх пацієнтів

				var patientsByAgeGroup = patients
					.Select(p => new
					{
						AgeGroup = CalculateAgeGroup(p.DateOfBirth),
					})
					.GroupBy(p => p.AgeGroup)
					.Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
					.OrderBy(x => ageGroups.IndexOf(x.Key))
					.ToList();


				foreach (var group in patientsByAgeGroup)
				{

					PatientAgeDistributionSeriesCollection.Add(

					new PieSeries<int>
					{
						Values = new List<int> { group.Value },
						DataLabelsPaint = new SolidColorPaint(SKColors.Black),
						DataLabelsSize = 22,
						DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
						DataLabelsFormatter = point => group.Key

					});
					PatientAgeDistribution.Add(group);

				}
			}
		}

		// Метод для відображення найпопулярніших послуг за вказаний період
		public void DisplayPopularServices()
		{
			DateOnly startDate = new DateOnly(datePicker1.SelectedDate.Value.Year, datePicker1.SelectedDate.Value.Month, datePicker1.SelectedDate.Value.Day);
			DateOnly endDate = new DateOnly(datePicker2.SelectedDate.Value.Year, datePicker2.SelectedDate.Value.Month, datePicker2.SelectedDate.Value.Day);
			PopularServices.Clear();
			PopularServicesSeriesCollection.Clear();
			using (var context = new ClinicContext())
			{
				var popularServices = context.AppointmentServices
					.Include(aps => aps.ServiceAppointment)
					.Include(aps => aps.AppointmentServiceNavigation)
					.Where(aps => aps.AppointmentServiceNavigation.Date >= startDate && aps.AppointmentServiceNavigation.Date <= endDate && aps.AppointmentServiceNavigation.Status == "Закінчено")
					.GroupBy(aps => aps.ServiceAppointment.Name)
					.Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
					.Take(5)
					.ToList();

				popularServices = popularServices.OrderByDescending(x => x.Value).ToList();
				var popularServicesSeries =
					new ColumnSeries<int>
					{
						Values = new ChartValues<int>(popularServices.Select(x => x.Value)),
					};
				PopularServicesSeriesCollection.Add(popularServicesSeries);


				foreach (var service in popularServices)
					PopularServices.Add(new KeyValuePair<string, int>(service.Key.ToString(), service.Value));
			}
		}
		// Метод для відображення кількості звернень до лікарів за вказаний період
		public void DisplayDoctorAppointments()
		{
			DateOnly startDate = new DateOnly(datePicker3.SelectedDate.Value.Year, datePicker3.SelectedDate.Value.Month, datePicker3.SelectedDate.Value.Day);
			DateOnly endDate = new DateOnly(datePicker4.SelectedDate.Value.Year, datePicker4.SelectedDate.Value.Month, datePicker4.SelectedDate.Value.Day);
			DoctorAppointments.Clear();
			DoctorAppointmentsSeriesCollection.Clear();
			using (var context = new ClinicContext())
			{
				var doctorAppointments = context.Appointments
				.Include(app => app.AppointmentEmployee)
				.ThenInclude(app => app.EmployeeSpecialty)
				.Where(a => a.Date >= startDate && a.Date <= endDate && a.Status == "Закінчено")
				.GroupBy(a => new { a.AppointmentEmployee.FirstName, a.AppointmentEmployee.LastName, a.AppointmentEmployee.EmployeeSpecialty.Name })
				.Select(g => new KeyValuePair<string, int>($"{g.Key.FirstName} {g.Key.LastName} ({g.Key.Name})", g.Count()))
				.ToList();
				doctorAppointments = doctorAppointments.OrderByDescending(x => x.Value).ToList();
				var DoctorAppointmentsSeries =
				new ColumnSeries<int>
					{
						Values = new ChartValues<int>(doctorAppointments.Select(x => x.Value))
					};
				DoctorAppointmentsSeriesCollection.Add (DoctorAppointmentsSeries);

				foreach (var appointment in doctorAppointments)
					DoctorAppointments.Add(new KeyValuePair<string, int>(appointment.Key.ToString(), appointment.Value));
			}
		}

		// Метод для розрахунку вікової групи на основі дати народження
		private string CalculateAgeGroup(DateOnly? dateOfBirth)
		{
			var age = DateTime.Today.Year - dateOfBirth.Value.Year;
			if (new DateTime(dateOfBirth.Value.Year, dateOfBirth.Value.Month, dateOfBirth.Value.Day) > DateTime.Today.AddYears(-age)) age--;

			if (age <= 18) return "0-18";
			else if (age <= 35) return "19-35";
			else if (age <= 50) return "36-50";
			else if (age <= 65) return "51-65";
			else return "66+";
		}
		public LiveChartsCore.SkiaSharpView.Axis[] XAxes { get; set; } =
		{
		new DateTimeAxis(TimeSpan.FromDays(30), date => date.ToString("MM/yy"))
		};

		private void datePicker_DateChanged1(object sender, SelectionChangedEventArgs e)
		{
			DisplayPopularServices();
		}
		private void datePicker_DateChanged2(object sender, SelectionChangedEventArgs e)
		{
			DisplayDoctorAppointments();
		}
	}
}
