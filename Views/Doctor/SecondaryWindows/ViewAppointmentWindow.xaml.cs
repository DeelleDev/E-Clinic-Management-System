using Clinic.DBModels;

using Clinic.Views.Admin.SecondaryWindows;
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
using System.Windows.Shapes;

namespace Clinic.Views.Doctor.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для AppointmentWindow.xaml
    /// </summary>
    public partial class ViewAppointmentWindow : Window
	{
		public ObservableCollection<Diagnosis> Diagnoses { get; set; } = new ObservableCollection<Diagnosis>();
		public ObservableCollection<Service> Services { get; set; } = new ObservableCollection<Service>();
		public ObservableCollection<Examination> Examinations { get; set; } = new ObservableCollection<Examination>();
		public ObservableCollection<PrescribedMedication> Medications { get; set; } = new ObservableCollection<PrescribedMedication>();
		public Appointment Appointment { get; set; }
		string? ClinicalDiagnosis { get; set; }
		string? Comment { get; set; }

		public ViewAppointmentWindow(Appointment appointment)
		{
			InitializeComponent();
			DataContext = this;
			Appointment = appointment;
			Label.Content = "Перегляд запису";

			// Заповнення колекцій діагнозів
			if (appointment.DiagnosisList != null)
			{
				foreach (var item in appointment.DiagnosisList)
				{
					Diagnoses.Add(item);
				}
			}

			// Заповнення колекцій послуг
			if (appointment.ServicesList != null)
			{
				foreach (var item in appointment.ServicesList)
				{
					Services.Add(item);
				}
			}

			// Заповнення колекцій обстежень
			if (appointment.ExaminationsList != null)
			{
				foreach (var item in appointment.ExaminationsList)
				{
					Examinations.Add(item);
				}
			}

			// Заповнення колекцій призначених лікарських засобів
			if (appointment.PrescribedMedications != null)
			{
				foreach (var item in appointment.PrescribedMedications)
				{
					Medications.Add(item);
				}
			}
			ClinicalDiagnosisTexBox.Text = appointment.ClinicalDiagnosis;

			CommentTextBox.Text = appointment.Comment;

			ClinicalDiagnosis = appointment.ClinicalDiagnosis;
			Comment = appointment.Comment;
		}

		private void close(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.DragMove();
		}
		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(Appointment);
		}

	}
}
