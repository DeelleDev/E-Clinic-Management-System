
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;
using Window = System.Windows.Window;

namespace Clinic.Views.Doctor.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для AppointmentWindow.xaml
    /// </summary>
    public partial class AppointmentWindow : Window
	{
		public ObservableCollection<Diagnosis> Diagnoses { get; set; } = new ObservableCollection<Diagnosis>();
		public ObservableCollection<Service> Services { get; set; } = new ObservableCollection<Service>();
		public ObservableCollection<Examination> Examinations { get; set; } = new ObservableCollection<Examination>();
		public ObservableCollection<PrescribedMedication> Medications { get; set; } = new ObservableCollection<PrescribedMedication>();
		public Appointment Appointment { get; set; }
		public string? ClinicalDiagnosis { get; set; }
		public string? Comment { get; set; }
		public string? Status { get; set; }
		public AppointmentWindow(Appointment appointment)
		{
			InitializeComponent();
			DataContext = this;
			Appointment = appointment;
			Label.Content = "Редагування запису";

			if (appointment.Status != "Заплановано") nullPatientButton.Visibility = Visibility.Hidden;

			MessageBox.Show("Увага! Ви збираєтеся редагувати медичні дані пацієнта. Будьте обережні та перевірте всю інформацію, оскільки неправильні дані можуть призвести до неправильної діагностики та лікування.", "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);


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

			DescriptionTextBox.Text = appointment.Comment;
			ClinicalDiagnosis = appointment.ClinicalDiagnosis;
			Comment = appointment.Comment;
		}

		private void AddDiagnosisButton_Click(object sender, RoutedEventArgs e)
		{
			AddDiagnosisWindow addDiagnosisWindow = new AddDiagnosisWindow();
			if (addDiagnosisWindow.ShowDialog() == true)
			{
				Diagnosis diagnosis = addDiagnosisWindow.DataObject;
				Diagnoses.Add(diagnosis);
			}
		}

		private void AddServiceButton_Click(object sender, RoutedEventArgs e)
		{
			AddServiceWindow addServiceWindow = new AddServiceWindow((int)Appointment.AppointmentEmployee.EmployeeSpecialtyId);
			if (addServiceWindow.ShowDialog() == true)
			{
				Service service = addServiceWindow.DataObject;
				Services.Add(service);
			}
		}

		private void AddExaminationButton_Click(object sender, RoutedEventArgs e)
		{
			AddExaminationWindow addExaminationWindow = new AddExaminationWindow();
			if (addExaminationWindow.ShowDialog() == true)
			{
				Examination examination = addExaminationWindow.DataObject;
				Examinations.Add(examination);
			}
		}

		private void AddMedicationButton_Click(object sender, RoutedEventArgs e)
		{
			AddMedicationWindow addMedicationnWindow = new AddMedicationWindow();
			if (addMedicationnWindow.ShowDialog() == true)
			{
				string name = addMedicationnWindow.MedicationName;
				string duration = addMedicationnWindow.Duration;
				string comment = addMedicationnWindow.Comment;

				PrescribedMedication medication = new PrescribedMedication { 
				MedicationName = name,
				Duration = duration,
				Comment = comment
				};
				Medications.Add(medication);
			}
		}

		private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			var DataObject = button.DataContext;

			if (DataObject is PrescribedMedication)
			{
				PrescribedMedication dataObject = DataObject as PrescribedMedication;
				AddMedicationWindow addMedicationnWindow = new AddMedicationWindow(dataObject);


				if (addMedicationnWindow.ShowDialog() == true)
				{
					string name = addMedicationnWindow.Name;
					string duration = addMedicationnWindow.Duration;
					string comment = addMedicationnWindow.Comment;

					// Знаходимо індекс сервісу, який ми хочемо замінити в колекції
					int index = Medications.IndexOf(dataObject);

					if (index != -1)
					{
						Medications[index].MedicationName = name;
						Medications[index].Duration = duration;
						Medications[index].Comment = comment;
					}

				}
			}
			else if (DataObject is Examination)
			{
				Examination dataObject = DataObject as Examination;
				AddExaminationWindow addExaminationWindow = new AddExaminationWindow(dataObject);


				if (addExaminationWindow.ShowDialog() == true)
				{
					Examination examination = addExaminationWindow.DataObject;

					// Знаходимо індекс сервісу, який ми хочемо замінити в колекції
					int index = Examinations.IndexOf(dataObject);

					if (index != -1)
					{
						// Видаляємо старий сервіс з колекції
						Examinations.RemoveAt(index);

						// Додаємо новий сервіс на його місце
						Examinations.Insert(index, examination);
					}

				}
			}
			else if (DataObject is Service)
			{
				Service dataObject = DataObject as Service;
				AddServiceWindow addServiceWindow = new AddServiceWindow(85, dataObject);


				if (addServiceWindow.ShowDialog() == true)
				{
					Service service = addServiceWindow.DataObject;

					// Знаходимо індекс сервісу, який ми хочемо замінити в колекції
					int index = Services.IndexOf(dataObject);

					if (index != -1)
					{
						// Видаляємо старий сервіс з колекції
						Services.RemoveAt(index);

						// Додаємо новий сервіс на його місце
						Services.Insert(index, service);
					}

				}
			}
			else if (DataObject is Diagnosis)
			{
				Diagnosis dataObject = DataObject as Diagnosis;
				AddDiagnosisWindow addDiagnosisWindow = new AddDiagnosisWindow(dataObject);


				if (addDiagnosisWindow.ShowDialog() == true)
				{
					Diagnosis diagnosis = addDiagnosisWindow.DataObject;

					// Знаходимо індекс сервісу, який ми хочемо замінити в колекції
					int index = Diagnoses.IndexOf(dataObject);

					if (index != -1)
					{
						// Видаляємо старий сервіс з колекції
						Diagnoses.RemoveAt(index);

						// Додаємо новий сервіс на його місце
						Diagnoses.Insert(index, diagnosis);
					}

				}
			}
		}


		private void DeleteButton_Click(object sender, System.Windows.RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			var dataObject = button.DataContext;

			if (dataObject is PrescribedMedication)
			{
				PrescribedMedication Service = dataObject as PrescribedMedication;
				Medications.Remove(Service);
			}
			else if (dataObject is Examination)
			{
				Examination Service = dataObject as Examination;
				Examinations.Remove(Service);
			}
			else if (dataObject is Service)
			{
				Service Service = dataObject as Service;
				Services.Remove(Service);

			}
			else if (dataObject is Diagnosis)
			{
				Diagnosis Service = dataObject as Diagnosis;
				Diagnoses.Remove(Service);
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

		private void nullPatient_Click(object sender, RoutedEventArgs e)
		{
			MessageBoxResult result = MessageBox.Show("Змінюючи статус на 'Відсутній', редагування запису буде недоступне. Ви впевнені, що хочете продовжити?", "Підтвердження зміни статусу", MessageBoxButton.YesNo, MessageBoxImage.Warning);

			if (result == MessageBoxResult.No || result == MessageBoxResult.Cancel || result == MessageBoxResult.None || result == MessageBoxResult.OK)
			{ return; }

			Status = "Відсутній";

			DialogResult = true;
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			// Підтвердження для редагування даних
			if (Appointment != null)
			{
				MessageBoxResult result = MessageBox.Show("Ви впевнені, що хочете зберегти зміни?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
			}
			Status = "Закінчено";
			ClinicalDiagnosis = ClinicalDiagnosisTexBox.Text;
			Comment = DescriptionTextBox.Text;
			DialogResult = true;


		}
	}
}
