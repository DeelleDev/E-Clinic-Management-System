
using Clinic.DBModels;
using O2S.Components.PDFView4NET;
using O2S.Components.PDFView4NET.WPF;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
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
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;

namespace Clinic.Views.Doctor.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для ViewDocumentWindow.xaml
    /// </summary>
    public partial class ViewDocumentWindow : Window
	{
		public ObservableCollection<Document> Documents { get; set; } = new ObservableCollection<Document>();
		public Document DataObject { get; }

		public ViewDocumentWindow()
		{
			InitializeComponent();
		}

		public ViewDocumentWindow(Document dataObject):this()
		{
			DataObject = dataObject;
			updateDocs();
			DocsListBox.SelectedItem = dataObject.DocumentName;

			string tempFilePath = Path.GetTempPath(); // Отримання шляху до тимчасової папки
			string tempFileName = "PatientDocument.pdf"; // Назва тимчасового файлу

			// Повний шлях до тимчасового файлу
			string tempFilePathWithName = Path.Combine(tempFilePath, tempFileName);

			try
			{
				// Перевірка чи існує файл з такою ж назвою в тимчасовій папці
				if (File.Exists(tempFilePathWithName))
				{
					// Видалення існуючого файлу
					File.Delete(tempFilePathWithName);
				}

				// Запис масиву байтів у тимчасовий файл
				File.WriteAllBytes(tempFilePathWithName, dataObject.FileData);

			}
			catch (Exception ex)
			{
				// Обробка помилок, якщо такі є
				Console.WriteLine($"Сталася помилка: {ex.Message}");
			}

			PdfControl.Document = new PDFDocument() { FilePath = tempFilePathWithName };


			
		}


		public void updateDocs()
		{
			Documents.Clear();
			List<Document> docs;
			using (var context = new ClinicContext())
			{
				docs = context.Documents
					.Where(doc => doc.DocumentMedicalCardId == DataObject.DocumentMedicalCardId)
					.ToList();


			}

			DocsListBox.Items.Clear();
			foreach (var doc in docs)
			{
				Documents.Add(doc);
				DocsListBox.Items.Add(doc.DocumentName);
			}
		}

		private void DocsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DocsListBox.SelectedItem != null)
			{
				// Отримати вибраний документ зі списку документів
				Document selectedDocument = Documents.FirstOrDefault(doc => doc.DocumentName == DocsListBox.SelectedItem.ToString());

				if (selectedDocument != null)
				{
					PdfControl.Document.Close();
					// Завантажити вибраний документ у PdfViewer
					string tempFilePath = Path.GetTempPath(); // Отримання шляху до тимчасової папки
					string tempFileName = "PatientDocument.pdf"; // Назва тимчасового файлу

					// Повний шлях до тимчасового файлу
					string tempFilePathWithName = Path.Combine(tempFilePath, tempFileName);

					// Запис масиву байтів у тимчасовий файл
					File.WriteAllBytes(tempFilePathWithName, selectedDocument.FileData);

					PdfControl.Document = new PDFDocument() { FilePath = tempFilePathWithName };
				}
			}
		}

		private void close(object sender, RoutedEventArgs e)
		{
			this.Close();

			string tempFilePath = Path.GetTempPath(); 
			string tempFileName = "PatientDocument.pdf";
			string tempFilePathWithName = Path.Combine(tempFilePath, tempFileName);

			if (File.Exists(tempFilePathWithName))
			{
				PdfControl.Document.Close();

				File.Delete(tempFilePathWithName);
			}
		}

		private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.DragMove();
		}

	}
}
