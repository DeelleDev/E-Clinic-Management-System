using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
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
using Clinic.Views.Admin;
using Clinic.Views.Registry;
using Clinic.RegistryPages.Records;
using Clinic.Doctor.Medcard;
using Clinic.Views.Doctor;
using Clinic.DBModels;
using Clinic.Views.Doctor.SecondaryWindows;


namespace Clinic
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
	{
		public ArchivePage ArchivePage { get; set; }
		public ExaminationPage ExaminationPage { get; set; }
		public HomePage HomePage { get; set; }
		public LogPage LogPage { get; set; }
		public ServicesPage ServicesPage { get; set; }
		public TimetablePage TimetablePage { get; set; }
		public WorkersPage WorkersPage { get; set; }
		public StatisticPage StatisticPage { get; set; }
		public FinancialPage Finance { get; private set; }
		public DoctorPatientsPage DoctorPatientsPage { get; set; }
		public MyListRecordsPage MyListRecordsPage { get; set; }

		public PatientsPage PatientsPage { get; set; }
		public ListRecordsPage ListRecordsPage { get; set; }
		public RecordsPage RecordsPage { get; set; }
		public ServicesRegistryPage ServicesRegistryPage { get; set; }
		public Employee Employee { get; internal set; }

		public MainWindow()
		{
			InitializeComponent();
			using (var contex = new ClinicContext())
			{
				Employee = contex.Employees.First();
			}

			Frame.NavigationUIVisibility = NavigationUIVisibility.Hidden;

			HomeButton.Visibility = Visibility.Visible;
			EmployeesButton.Visibility = Visibility.Visible;
			DoctorScheduleButton.Visibility = Visibility.Visible;
			ServicesButton.Visibility = Visibility.Visible;
			ExaminationButton.Visibility = Visibility.Visible;
			FinanceButton.Visibility = Visibility.Visible;
			ReportsButton.Visibility = Visibility.Visible;
			ArchiveButton.Visibility = Visibility.Visible;
			LogButton.Visibility = Visibility.Visible;



			ServicesRegistryButton.Visibility = Visibility.Collapsed;
			PatientsButton.Visibility = Visibility.Collapsed;
			RecordsButton.Visibility = Visibility.Collapsed;
			ListRecordsButton.Visibility = Visibility.Collapsed;

			ListRecordPatientsButton.Visibility = Visibility.Collapsed;
			DocPatientsButton.Visibility = Visibility.Collapsed;

			ArchivePage = new ArchivePage(Employee);
			ExaminationPage = new ExaminationPage(Employee);
			HomePage = new HomePage();
			LogPage = new LogPage();
			ServicesPage = new ServicesPage(Employee);
			TimetablePage = new TimetablePage(Employee);
			WorkersPage = new WorkersPage(Employee);
			Finance = new FinancialPage(Employee);
			StatisticPage = new StatisticPage();
		}

		public MainWindow(Employee employee)
		{
			InitializeComponent();

			Employee = employee;
			
			Frame.NavigationUIVisibility = NavigationUIVisibility.Hidden;

			switch (Employee.Role)
			{
				case "Адміністратор":
					HomeButton.Visibility = Visibility.Collapsed;
					EmployeesButton.Visibility = Visibility.Visible;
					DoctorScheduleButton.Visibility = Visibility.Visible;
					ServicesButton.Visibility = Visibility.Visible;
					ExaminationButton.Visibility = Visibility.Visible;
					FinanceButton.Visibility = Visibility.Visible;
					ReportsButton.Visibility = Visibility.Visible;
					ArchiveButton.Visibility = Visibility.Visible;
					LogButton.Visibility = Visibility.Visible;



					ServicesRegistryButton.Visibility = Visibility.Collapsed;
					PatientsButton.Visibility = Visibility.Collapsed;
					RecordsButton.Visibility = Visibility.Collapsed;
					ListRecordsButton.Visibility = Visibility.Collapsed;

					ListRecordPatientsButton.Visibility = Visibility.Collapsed;
					DocPatientsButton.Visibility = Visibility.Collapsed;

					ArchivePage = new ArchivePage(Employee);
					ExaminationPage = new ExaminationPage(Employee);
					HomePage = new HomePage();
					LogPage = new LogPage();
					ServicesPage = new ServicesPage(Employee);
					TimetablePage = new TimetablePage(Employee);
					WorkersPage = new WorkersPage(Employee);
					Finance = new FinancialPage(Employee);
					StatisticPage = new StatisticPage();

					Frame.NavigationService.Navigate(WorkersPage);
					Label.Content = "Працівники";
					WorkersPage.RefreshWorkers();
					WorkersPage.RefreshCriteria();
					break;
				case "Лікар":
					HomeButton.Visibility = Visibility.Collapsed;

					EmployeesButton.Visibility = Visibility.Collapsed;
					DoctorScheduleButton.Visibility = Visibility.Collapsed;
					ExaminationButton.Visibility = Visibility.Collapsed;
					FinanceButton.Visibility = Visibility.Collapsed;
					ArchiveButton.Visibility = Visibility.Collapsed;
					LogButton.Visibility = Visibility.Collapsed;
					ServicesButton.Visibility = Visibility.Collapsed;

					ServicesRegistryButton.Visibility = Visibility.Collapsed;
					PatientsButton.Visibility = Visibility.Collapsed;
					RecordsButton.Visibility = Visibility.Collapsed;
					ListRecordsButton.Visibility = Visibility.Collapsed;

					ListRecordPatientsButton.Visibility = Visibility.Visible;
					DocPatientsButton.Visibility = Visibility.Visible;

					ReportsButton.Visibility = Visibility.Collapsed;

					MyListRecordsPage = new MyListRecordsPage(Employee);
					DoctorPatientsPage = new DoctorPatientsPage();
					Frame.NavigationService.Navigate(MyListRecordsPage);
					Label.Content = "Записи пацієнтів";
					MyListRecordsPage.RefreshRecords();
					break;
				case "Реєстратура":
					HomeButton.Visibility = Visibility.Collapsed;

					EmployeesButton.Visibility = Visibility.Collapsed;
					DoctorScheduleButton.Visibility = Visibility.Collapsed;
					ExaminationButton.Visibility = Visibility.Collapsed;
					FinanceButton.Visibility = Visibility.Collapsed;
					ArchiveButton.Visibility = Visibility.Collapsed;
					LogButton.Visibility = Visibility.Collapsed;
					ServicesButton.Visibility = Visibility.Collapsed;

					ServicesRegistryButton.Visibility = Visibility.Visible;
					PatientsButton.Visibility = Visibility.Visible;
					RecordsButton.Visibility = Visibility.Visible;
					ListRecordsButton.Visibility = Visibility.Visible;

					ListRecordPatientsButton.Visibility = Visibility.Collapsed;
					DocPatientsButton.Visibility = Visibility.Collapsed;

					ReportsButton.Visibility = Visibility.Collapsed;

					PatientsPage = new PatientsPage(Employee);
					ListRecordsPage = new ListRecordsPage(Employee);
					RecordsPage = new RecordsPage(Employee);
					ServicesRegistryPage = new ServicesRegistryPage();

					Frame.NavigationService.Navigate(PatientsPage);
					Label.Content = "Пацієнти";
					ServicesRegistryPage.RefreshServices();
					break;
			}
		}

		private void close(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
		{
			try
			{
				this.DragMove();
			} catch { }
		}

		private void Home_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(HomePage);
			Frame.Source = new Uri("/Views/Admin/HomePage.xaml", UriKind.Relative);
			Label.Content = "Головна";

		}


		//Адміністратор
		private void Timetable_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(TimetablePage);
			Label.Content = "Розклад Лікарів";
			TimetablePage.RefreshSchedule();
			TimetablePage.RefreshCriteria();
			TimetablePage.updateHeaders();
		}
		private void Records_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(RecordsPage);
			Label.Content = "Запис Пацієнтів";
			RecordsPage.RefreshRecords();
			RecordsPage.RefreshCriteria();

		}
		private void Log_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(LogPage);
			Label.Content = "Журнал дій";
			LogPage.RefreshLogs();
			LogPage.RefreshCriteria();

		}
		private void Archive_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(ArchivePage);
			Label.Content = "Архівація та відновлення";

		}
		private void Employees_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(WorkersPage);
			Label.Content = "Працівники";
			WorkersPage.RefreshWorkers();
			WorkersPage.RefreshCriteria();

		}
		private void Examination_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(ExaminationPage);
			Label.Content = "Список обстежень";
			ExaminationPage.RefreshExaminations();
			ExaminationPage.RefreshCriteria();

		}
		private void Services_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(ServicesPage);
			Label.Content = "Список послуг";
			ServicesPage.RefreshServices();
			ServicesPage.RefreshCriteria();

		}
		private void Finance_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(Finance);
			Label.Content = "Фінансовий облік";
			Finance.RefreshFinancialAccountings();
			Finance.RefreshCriteria();
		}
		private void Reports_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(StatisticPage);
			Label.Content = "Статистика клініки";
			StatisticPage.DisplayPatientVisitsPerMonth();
			StatisticPage.DisplayPatientAgeDistribution();
			StatisticPage.DisplayPopularServices();
			StatisticPage.DisplayDoctorAppointments();

		}

		//Реєстратура
		private void RecordPatients_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(RecordsPage);
			Label.Content = "Запис пацієнтів";
			RecordsPage.RefreshRecords();
		}
		private void ListRecordsPatients_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(ListRecordsPage);
			Label.Content = "Записи пацієнтів";
			ListRecordsPage.RefreshRecords();	
		}
		private void ServicesRegistry_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(ServicesRegistryPage);
			Label.Content = "Список послуг";
			ServicesRegistryPage.RefreshServices();
		}
		private void Patients_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(PatientsPage);
			Label.Content = "Пацієнти";
			ServicesRegistryPage.RefreshServices();
		}

		//Лікар
		private void MyListRecordsPatients_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(MyListRecordsPage);
			Label.Content = "Записи пацієнтів";
			MyListRecordsPage.RefreshRecords();
		}

		private void DocPatients_Click(object sender, RoutedEventArgs e)
		{
			Frame.NavigationService.Navigate(DoctorPatientsPage);
			Label.Content = "Пацієнти";
			DoctorPatientsPage.RefreshPatients();
		}


	}
}
