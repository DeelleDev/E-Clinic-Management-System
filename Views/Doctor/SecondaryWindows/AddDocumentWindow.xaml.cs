using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Forms;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using MessageBox = System.Windows.MessageBox;
using System.Security.Cryptography.Xml;
using Clinic.DBModels;


namespace Clinic.Views.Doctor.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для AddDocumentWindow.xaml
    /// </summary>
    public partial class AddDocumentWindow : Window
	{

		public Document? DataObject { get; private set; }
		public byte[] FileData { get; private set; }
		public string FileName { get; private set; }
		public DateOnly Date { get; private set; }
		public string DocumentName { get; private set; }
		public string DocumentDescription { get; private set; }

		public AddDocumentWindow()
		{
			InitializeComponent();
			Label.Content = "Додавання документа";
			DatePicker1.SelectedDate = DateTime.Now;
			FileNameLabel.Content = string.Empty;	
		}

		public AddDocumentWindow(Document dataObject) : this()
		{
			DataObject = dataObject;

			NameTextBox.Text = dataObject.DocumentName;

			DatePicker1.SelectedDate = new DateTime(dataObject.Date.Value.Year, dataObject.Date.Value.Month, dataObject.Date.Value.Day);
			DescriptionTextBox.Text = dataObject.Description;
			FileNameLabel.Content = dataObject.FileName;
			FileData = dataObject.FileData;
			Label.Content = "Редагування документа";
			MessageBox.Show("Увага! Ви збираєтеся редагувати медичні дані пацієнта. Будьте обережні та перевірте всю інформацію, оскільки неправильні дані можуть призвести до неправильної діагностики та лікування.", "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);

		}
		private void ChooseFileButton_Click(object sender, RoutedEventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "PDF Files|*.pdf";
			openFileDialog.Title = "Виберіть файл для завантаження"; 


			if (openFileDialog.ShowDialog() == true)
			{
				string filename = openFileDialog.FileName;
				string shortFileName = filename.Substring(filename.LastIndexOf('\\') + 1);
				string fileExtension = System.IO.Path.GetExtension(filename).ToLower();
				FileNameLabel.Content = shortFileName;

				using (System.IO.FileStream fs = new System.IO.FileStream(filename, FileMode.Open))
				{
					FileData = new byte[fs.Length];
					fs.Read(FileData, 0, FileData.Length);
				}
			}

		}



		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{

			if (NameTextBox.Text == null || NameTextBox.Text.Trim() == "" ||
				DescriptionTextBox.Text == null || DescriptionTextBox.Text.Trim() == "" ||
				FileNameLabel.Content.ToString() == null || FileNameLabel.Content.ToString().Trim() == ""||
				FileData == null)
			{
				MessageBox.Show("Будь ласка, заповніть всі поля", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
			// Підтвердження для редагування даних
			if (DataObject != null)
			{
				MessageBoxResult result = MessageBox.Show("Ви впевнені, що хочете зберегти зміни?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
			}
			Date = new DateOnly(DatePicker1.SelectedDate.Value.Year, DatePicker1.SelectedDate.Value.Month, DatePicker1.SelectedDate.Value.Day);
			FileName = FileNameLabel.Content.ToString();
			DocumentName = NameTextBox.Text;
			DocumentDescription = DescriptionTextBox.Text;
			DialogResult = true;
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
