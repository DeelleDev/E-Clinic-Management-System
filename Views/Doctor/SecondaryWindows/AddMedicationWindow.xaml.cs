using Clinic.Controls;
using Clinic.DBModels;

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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Doctor.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для AddMedicationWindow.xaml
    /// </summary>
    public partial class AddMedicationWindow : Window
	{

		public PrescribedMedication DataObject { get; }
		public string Duration { get; private set; }
		public string MedicationName { get; private set; }
		public string Comment { get; private set; }

		public AddMedicationWindow()
		{
			InitializeComponent();
			Label.Content = "Додавання медикаменту";

		}

		public AddMedicationWindow(PrescribedMedication dataObject) : this()
		{
			DataObject = dataObject;

			NameTextBox.Text = dataObject.MedicationName;
			DurationTextBox.Text = dataObject.Duration;
			CommentTextBox.Text = dataObject.Comment;

			Label.Content = "Редагування медикаменту";

		}

		private void close(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.DragMove();
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{

			if (NameTextBox.Text == null || NameTextBox.Text.Trim() == "" ||
				DurationTextBox.Text == null || DurationTextBox.Text.Trim() == "" ||
				CommentTextBox.Text == null || CommentTextBox.Text.Trim() == "")
			{
				MessageBox.Show("Будь ласка, заповніть всі поля", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}


			MedicationName = NameTextBox.Text;
			Duration = DurationTextBox.Text;
			Comment = CommentTextBox.Text;
			DialogResult = true;



		}

	}
}
