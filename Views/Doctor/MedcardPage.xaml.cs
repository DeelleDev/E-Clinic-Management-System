using Clinic.DBModels;

using Clinic.Views.Admin.SecondaryWindows;
using Clinic.Views.Doctor.SecondaryWindows;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection.Metadata;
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
using Document = Clinic.DBModels.Document;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Doctor.Medcard
{
    /// <summary>
    /// Логика взаимодействия для MedcardPage.xaml
    /// </summary>
    public partial class MedcardPage : Page
	{
		public ObservableCollection<Appointment> Appointments { get; set; } = new ObservableCollection<Appointment>();
		public ObservableCollection<Document> Documents { get; set; } = new ObservableCollection<Document>();

		private Page parent;
		private Employee employee;

		private Patient patient;

		private MedicalCard? medcard;


		public MedcardPage(Page parent, Patient patient, Employee employee)
		{
			InitializeComponent();
			DataContext = this;

			this.patient = patient;
			this.employee = employee;

			PatientNameBirthday.Text = patient.FullName + " " + patient.DateOfBirth;
			PatientPhone.Text = patient.Phone;
			PatientEmail.Text = patient.Email;
			FindMedcard();

			RefreshAppointments();
			RefreshDocuments();
		}

		private void FindMedcard()
		{
			using (var context = new ClinicContext())
			{
				medcard = context.MedicalCards
						.Include(mc => mc.Appointments)
							.ThenInclude(app => app.AppointmentDiagnoses)
							.ThenInclude(ad => ad.DiagnosisAppointment)
						.Include(mc => mc.Appointments)
							.ThenInclude(app => app.AppointmentServices)
							.ThenInclude(ad => ad.ServiceAppointment)
						.Include(mc => mc.Appointments)
							.ThenInclude(app => app.AppointmentExaminations)
							.ThenInclude(ad => ad.ExaminationAppointment)
						.Include(mc => mc.MedicalCardPatient)
						.Include(mc => mc.Appointments)
						.ThenInclude(mc => mc.AppointmentEmployee)
							.ThenInclude(emp => emp.EmployeeSpecialty)
							.ThenInclude(sp => sp.SpecialtyServices)
							.ThenInclude(ss => ss.ServiceSpecialty)
						.Include(mc => mc.Appointments)
						.ThenInclude(app => app.PrescribedMedications)
					.Where(mc => mc.MedicalCardPatientId == patient.PatientId).FirstOrDefault();
			}
			AllergyTextBox.Text = medcard.Allergies;
			ChronicIllnessesTextBox.Text = medcard.ChronicIllnesses;
			NotesTextBox.Text = medcard.Notes;
			MedcardName.Content = $"Медична картка №{medcard.MedicalCardId} від {medcard.CreationDate}";
		}

		public void RefreshAppointments()
		{
			if (medcard != null && ((ComboBoxItem)sortCriteriaComboBox1.SelectedItem).Content != null)
			{
				string searchText = searchTextBox1.Text.ToLower();
				string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox1.SelectedItem).Content.ToString();
				bool ascendingOrder = false;
				bool myapp = (bool)MyToggleButton.IsChecked;
				var selectedSpecialties = specialtiesListBox.SelectedItems.Cast<string>().ToList();


				Appointments.Clear();
				List<Appointment> appointments;
				using (var context = new ClinicContext())
				{
					appointments = context.Appointments
						.Include(app => app.AppointmentDiagnoses)
							.ThenInclude(ad=> ad.DiagnosisAppointment)
						.Include(app => app.AppointmentServices)
							.ThenInclude(ad => ad.ServiceAppointment)
						.Include(app => app.AppointmentExaminations)
							.ThenInclude(ad => ad.ExaminationAppointment)
						.Include(app => app.AppointmentPatient)
						.Include(app => app.AppointmentMedicalCard)
						.Include(app => app.AppointmentEmployee)
							.ThenInclude(emp => emp.EmployeeSpecialty)
							.ThenInclude(sp => sp.SpecialtyServices)
							.ThenInclude(ss => ss.ServiceSpecialty)
						.Include(app => app.PrescribedMedications)
						.Where(app =>
							(string.IsNullOrEmpty(searchText) ||
							app.AppointmentId.ToString().Contains(searchText) ||
							app.AppointmentEmployee.LastName.ToLower().Contains(searchText) ||
							app.AppointmentEmployee.FirstName.ToLower().Contains(searchText) ||
							app.AppointmentEmployee.MiddleName.ToLower().Contains(searchText) ||
							app.AppointmentEmployee.EmployeeSpecialty.Name.ToLower().Contains(searchText) ||
							app.Date.ToString().ToLower().Contains(searchText))&&(
							app.AppointmentPatientId == patient.PatientId
							&& app.Status != "Скасовано"
							&& app.Status != "Відмінити"
							&& app.Status != "Відсутній"
							&& (!myapp ||( app.AppointmentEmployeeId == employee.EmployeeId) == myapp)
							&& (!selectedSpecialties.Any() || selectedSpecialties.Contains(app.AppointmentEmployee.EmployeeSpecialty.Name))))
						.OrderByProperty(sortCriteria switch
						{
							"Датою" => nameof(Appointment.Date),
							"ID Запису" => nameof(Appointment.AppointmentId),
							"Спеціальністю" => nameof(Appointment.AppointmentId),
							_ => nameof(Appointment.AppointmentId)
						}, ascendingOrder)
						.ToList();


				}

				if (MyToggleButton.IsChecked == true)
				{
					appointments = appointments.Where(app => app.AppointmentEmployeeId == employee.EmployeeId).ToList();
				}
				foreach (var appointment in appointments)
				{
					Appointments.Add(appointment);
				}
			}
		}

		public void RefreshDocuments()
		{
			if (medcard != null && ((ComboBoxItem)sortCriteriaComboBox1.SelectedItem).Content != null)
			{
				string searchText = searchTextBox2.Text.ToLower();
				var selectedTypes = TypeListBox.SelectedItems.Cast<string>().ToList();


				Documents.Clear();
				List<Document> docs;
				using (var context = new ClinicContext())
				{
					docs = context.Documents
						.Where(doc =>
							((string.IsNullOrEmpty(searchText) ||
							doc.DocumentName.Contains(searchText) ||
							doc.Date.ToString().ToLower().Contains(searchText) ||
							doc.Description.ToLower().Contains(searchText))
							&& (!selectedTypes.Any() || selectedTypes.Contains(doc.DocumentName))
							&& doc.DocumentMedicalCardId == medcard.MedicalCardId))

						.ToList();


				}
				foreach (var doc in docs)
				{
					Documents.Add(doc);
				}
			}
		}

		private void saveButton_Click(object sender, RoutedEventArgs e)
		{
			using (var context = new ClinicContext())
			{
				var medCard = context.MedicalCards.Where(mc => mc.MedicalCardId == medcard.MedicalCardId).FirstOrDefault();
				medCard.Allergies = AllergyTextBox.Text;
				medCard.ChronicIllnesses = ChronicIllnessesTextBox.Text;
				medCard.Notes = NotesTextBox.Text;

				context.SaveChanges();

			}
			ActionLog.AddLog(employee.EmployeeId, "Редагування", "Редагування медичної картки пацієнта.");
			MessageBox.Show("Медична картка пацієнта успішно оновлена.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
			FindMedcard();
		}

		private void cancelButton_Click(object sender, RoutedEventArgs e)
		{
			AllergyTextBox.Text = medcard.Allergies;
			ChronicIllnessesTextBox.Text = medcard.ChronicIllnesses;
			NotesTextBox.Text = medcard.Notes;
		}
		private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshAppointments();
			RefreshDocuments();
		}
		private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshAppointments();
			RefreshDocuments();
		}

		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			RefreshAppointments();
			RefreshDocuments();
		}

		private void ViewButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Appointment dataObject = button.DataContext as Appointment;


			if (dataObject != null)
			{
				ViewAppointmentWindow viewAppointmentWindow = new ViewAppointmentWindow(dataObject);
				viewAppointmentWindow.ShowDialog();
			}

		}

		private void EditButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Appointment dataObject = button.DataContext as Appointment;


			if (dataObject.AppointmentEmployeeId != employee.EmployeeId && dataObject.AppointmentEmployee.Role == "Лікар")
			{
				MessageBox.Show("Ви не можете редагувати не свої записи.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				return;
			}
			if (dataObject.AppointmentEmployeeId != employee.EmployeeId)
			{
				MessageBox.Show("Ви не можете редагувати записи.", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			if (dataObject != null)
			{
				AppointmentWindow updatAppointmenWindow = new AppointmentWindow(dataObject);
				if (updatAppointmenWindow.ShowDialog() == true)
				{
					if (updatAppointmenWindow.Status == "Закінчено")
					{
						List<Diagnosis> diagnoses = updatAppointmenWindow.Diagnoses.ToList();
						List<Examination> examinations = updatAppointmenWindow.Examinations.ToList();
						List<PrescribedMedication> medications = updatAppointmenWindow.Medications.ToList();
						List<Service> Services = updatAppointmenWindow.Services.ToList();
						string clinicalDiagnosis = updatAppointmenWindow.ClinicalDiagnosis;
						string comment = updatAppointmenWindow.Comment;
						using (var context = new ClinicContext())
						{
							// Отримати послугу за її ідентифікатором
							var appointmentToUpdate = context.Appointments.FirstOrDefault(app => app.AppointmentId == dataObject.AppointmentId);
							if (appointmentToUpdate != null)
							{
								// Оновити діагнози звернення
								appointmentToUpdate.ClinicalDiagnosis = clinicalDiagnosis;

								// Оновити коментар
								appointmentToUpdate.Comment = comment;

								appointmentToUpdate.TotalAmountPaid = Services.Select(s => s.Cost).Sum();

								// Оновити статус
								appointmentToUpdate.Status = "Закінчено";

								// Оновити діагнози звернення
								foreach (var appointmentDiagnosis in context.AppointmentDiagnoses.Where(app => app.AppointmentDiagnosisId == appointmentToUpdate.AppointmentId).ToList())
								{
									context.AppointmentDiagnoses.Remove(appointmentDiagnosis);
								}
								context.SaveChanges();

								foreach (var diagnosіs in diagnoses)
								{
									context.AppointmentDiagnoses.Add(new AppointmentDiagnosis
									{
										DiagnosisAppointmentId = diagnosіs.DiagnosisId,
										AppointmentDiagnosisId = appointmentToUpdate.AppointmentId
									});
								}
								context.SaveChanges();

								// Оновити обстеження
								foreach (var appointmentExamination in context.AppointmentExaminations.Where(app => app.AppointmentExaminationId == appointmentToUpdate.AppointmentId).ToList())
								{
									context.AppointmentExaminations.Remove(appointmentExamination);
								}
								context.SaveChanges();

								foreach (var examination in examinations)
								{
									context.AppointmentExaminations.Add(new AppointmentExamination
									{
										ExaminationAppointmentId = examination.ExaminationId,
										AppointmentExaminationId = appointmentToUpdate.AppointmentId
									});
								}
								context.SaveChanges();

								// Оновити назначені лікарські засоби
								foreach (var appointmentPrescribedMedications in context.PrescribedMedications.Where(app => app.PrescribedAppointmentId == appointmentToUpdate.AppointmentId).ToList())
								{
									context.PrescribedMedications.Remove(appointmentPrescribedMedications);
								}
								context.SaveChanges();

								foreach (var medication in medications)
								{
									context.PrescribedMedications.Add(new PrescribedMedication
									{
										PrescribedAppointmentId = appointmentToUpdate.AppointmentId,
										MedicationName = medication.MedicationName,
										Duration = medication.Duration,
										Comment = medication.Comment
									});
								}
								context.SaveChanges();

								// Оновити послуги
								foreach (var appointmentService in context.AppointmentServices.Where(app => app.AppointmentServiceId == appointmentToUpdate.AppointmentId).ToList())
								{
									context.AppointmentServices.Remove(appointmentService);
								}
								context.SaveChanges();

								foreach (var service in Services)
								{
									context.AppointmentServices.Add(new AppointmentService
									{
										ServiceAppointmentId = service.ServiceId,
										AppointmentServiceId = appointmentToUpdate.AppointmentId
									});
								}

								// Зберігаємо зміни в базі даних
								context.SaveChanges();
							}

						}
					}
					else
					{
						using (var context = new ClinicContext())
						{
							// Отримати послугу за її ідентифікатором
							var appointmentToUpdate = context.Appointments.FirstOrDefault(app => app.AppointmentId == dataObject.AppointmentId);
							appointmentToUpdate.Status = "Відсутній";
							context.SaveChanges();
						}
					}

					// Додавання логу
					ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Редагування звернення №{dataObject.AppointmentId} {patient.LastName} {patient.FirstName}.");
					MessageBox.Show("Призначення успішно відредаговано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshAppointments();
				}
			}
		}

		private void DocViewButton_Click(object sender, RoutedEventArgs e)
		{

			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Document dataObject = button.DataContext as Document;
			if (dataObject != null)
			{
				ViewDocumentWindow viewDocumentWindow = new ViewDocumentWindow(dataObject);
				viewDocumentWindow.ShowDialog();
			}
		}

		private void DocEditButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Document dataObject = button.DataContext as Document;
			if (dataObject != null)
			{
				AddDocumentWindow updateDocumentWindow = new AddDocumentWindow(dataObject);
				if (updateDocumentWindow.ShowDialog() == true)
				{
					string documentName = updateDocumentWindow.DocumentName;
					string documentDescription = updateDocumentWindow.DocumentDescription;
					DateOnly date = updateDocumentWindow.Date;
					string fileName = updateDocumentWindow.FileName;
					byte[] fileData = updateDocumentWindow.FileData;

					using (var context = new ClinicContext())
					{

						var documentToUpdate = context.Documents.FirstOrDefault(doc => doc.DocumentId == dataObject.DocumentId);
						if (documentToUpdate != null)
						{
							documentToUpdate.DocumentName = documentName;
							documentToUpdate.Description = documentDescription;
							documentToUpdate.Date = date;
							documentToUpdate.FileName = fileName;
							documentToUpdate.FileData = fileData;

							context.SaveChanges();

						}
					}
					ActionLog.AddLog(employee.EmployeeId, "Редагування", $"Редагування документа {dataObject.DocumentName} від {dataObject.Date}.");
					MessageBox.Show("Документ успішно відредаговано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					RefreshDocuments();

				}

			}
		}

		private void DocDeleteButton_Click(object sender, RoutedEventArgs e)
		{
			// Отримуємо кнопку, яка була натиснута
			Button button = sender as Button;

			// Отримуємо дані, які пов'язані з кнопкою
			Document dataObject = button.DataContext as Document;
			if (dataObject != null)
			{
				// Попередження перед видаленням
				MessageBoxResult result = MessageBox.Show($"Ви впевнені, що хочете видалити документ '{dataObject.DocumentName}' від {dataObject.Date}?", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
				using (var context = new ClinicContext())
				{
					context.Documents.Remove(dataObject);
					context.SaveChanges();
				}
				RefreshDocuments();
				// Додавання логу
				ActionLog.AddLog(employee.EmployeeId, "Видалення", $"Видалення документа {dataObject.DocumentName} від {dataObject.Date}.");
				MessageBox.Show("Документ успішно видалено.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
			}
		}

		private void DocAddButton_Click(object sender, RoutedEventArgs e)
		{
			AddDocumentWindow updateDocumentWindow = new AddDocumentWindow();
			if (updateDocumentWindow.ShowDialog() == true)
			{
				string documentName = updateDocumentWindow.DocumentName;
				string documentDescription = updateDocumentWindow.DocumentDescription;
				DateOnly date = updateDocumentWindow.Date;
				string fileName = updateDocumentWindow.FileName;
				byte[] fileData = updateDocumentWindow.FileData;

				using (var context = new ClinicContext())
				{

					Document newDocument = new Document
					{
						DocumentMedicalCardId = medcard.MedicalCardId,
						DocumentName = documentName,
						Description = documentDescription,
						Date = date,
						FileName = fileName,
						FileData = fileData,
					};

					context.Documents.Add(newDocument);

					context.SaveChanges();


				}
				ActionLog.AddLog(employee.EmployeeId, "Додавання", $"Додано новий документ {documentName} від {date}.");
				MessageBox.Show("Документ успішно додано.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				RefreshDocuments();
			}
		}

		private void MyToggleButton_Unchecked(object sender, RoutedEventArgs e)
		{
			RefreshAppointments();

		}

		private void MyToggleButton_Checked(object sender, RoutedEventArgs e)
		{
			RefreshAppointments();

		}

		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			PdfGenerator.GeneratePdf(medcard);
		}

	}
}

