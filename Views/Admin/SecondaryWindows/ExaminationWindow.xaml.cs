using Clinic.Controls;
using Clinic.DBModels;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Admin.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для ExaminationWindow.xaml
    /// </summary>
    public partial class ExaminationWindow : Window
	{

		public Examination DataObject1 { get; }
		public string Category { get; internal set; }
		public string ExaminationName { get; internal set; }
		public ExaminationWindow()
		{
			InitializeComponent();
			RefreshHints();
			Label.Content = "Додавання нового обстеження";

		}

		public ExaminationWindow(Examination dataObject) : this()
		{
			DataObject1 = dataObject;

			CategoryAutoTextBox.Text = dataObject.Category;
			NameAutoTextBox.Text = dataObject.Name;
			Label.Content = "Редагування обстеження";
			MessageBox.Show("Увага! Ви збираєтесь змінити важливу інформацію. Будьте уважні, оскільки зміна обстеження призвиде до її зміни у медичних записах.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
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

			if (CategoryAutoTextBox.Text == null || CategoryAutoTextBox.Text.Trim() == "" ||
				NameAutoTextBox.Text == null || NameAutoTextBox.Text.Trim() == "")
			{
				MessageBox.Show("Будь ласка, заповніть всі поля", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
			bool isNameDuplicate;
			using (var context = new ClinicContext())
			{
				isNameDuplicate  = context.Examinations.Any(p => p.Name == NameAutoTextBox.Text);
			}

			if (!isNameDuplicate) {
				// Підтвердження для редагування даних
				if (DataObject1 != null)
				{
					MessageBoxResult result = MessageBox.Show("Ви впевнені, що хочете зберегти зміни?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
					if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
				}
				
					Category = CategoryAutoTextBox.Text;
				ExaminationName = NameAutoTextBox.Text;
				DialogResult = true;

			}
			else
			{
				MessageBox.Show("Обстеження з таким ім'ям вже існує в базі даних", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
		}
	}
}
