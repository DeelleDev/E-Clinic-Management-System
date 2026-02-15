using Clinic.Controls;
using Clinic.DBModels;

using Clinic.Views.Admin;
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
    /// Логика взаимодействия для AddExaminationWindow.xaml
    /// </summary>
    public partial class AddExaminationWindow : Window
	{
		public Examination DataObject { get; private set; }

		public AddExaminationWindow()
		{
			InitializeComponent();
			RefreshHints();
			Label.Content = "Додавання обстеження";
			NameAutoTextBox.InputTextChanged += Name_TextChanged;
			NameAutoTextBox.Selection += Name_TextChanged;

		}

		public AddExaminationWindow(Examination dataObject) : this()
		{
			DataObject = dataObject;

			CategoryAutoTextBox.Text = dataObject.Category;
			NameAutoTextBox.Text = dataObject.Name;
			Label.Content = "Редагування обстеження";

		}


		public void RefreshHints()
		{
			using (var context = new ClinicContext())
			{
				var NamesCriteria = context.Examinations.Select(exam => exam.Name).Distinct().ToList();
				foreach (string? criteria in NamesCriteria)
				{

					NameAutoTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria.Split(' ')));
				}
				var CategoriesCriteria = context.Examinations.Select(exam => exam.Name).Distinct().ToList();
				foreach (string? criteria in CategoriesCriteria)
				{

					CategoryAutoTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria.Split(' ')));
				}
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

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{

			if (DataObject == null)
			{
				MessageBox.Show("Будь ласка, виберіть обстеження", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			DialogResult = true;
		}

		private void Name_TextChanged(object? sender, EventArgs e)
		{
			string examinationName = NameAutoTextBox.Text;

			using (var context = new ClinicContext())
			{
				var found = context.Examinations.FirstOrDefault(ex => ex.Name == examinationName);

				if (found != null)
				{
					// Заповнення полів знайденою інформацією

					DataObject = found;
					CategoryAutoTextBox.Text = found.Category;
				}
				else
				{
					// Якщо послуга не знайдена, очистити поля
					DataObject = null;
					CategoryAutoTextBox.Text = "";
				}
			}
		}
	}
}
