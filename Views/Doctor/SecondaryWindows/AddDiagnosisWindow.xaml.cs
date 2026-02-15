using Clinic.Controls;
using Clinic.DBModels;

using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для AddDiagnosisWindow.xaml
    /// </summary>
    public partial class AddDiagnosisWindow : Window
	{

		public Diagnosis? DataObject { get; private set; }
		public AddDiagnosisWindow()
		{
			InitializeComponent();
			Label.Content = "Додавання діагнозу";
			NameAutoTextBox.InputTextChanged += Name_TextChanged;
			NameAutoTextBox.Selection += Name_TextChanged;
			CodeAutoTextBox.InputTextChanged += Code_TextChanged;
			CodeAutoTextBox.Selection += Code_TextChanged;

			RefreshHints();

		}

		public AddDiagnosisWindow(Diagnosis dataObject) : this()
		{
			DataObject = dataObject;

			NameAutoTextBox.Text = dataObject.DiagnosisName;
			CodeAutoTextBox.Text = dataObject.Code;
			
			Label.Content = "Редагування діагнозу";

		}




		public void RefreshHints()
		{
			using (var context = new ClinicContext())
			{
				var names = context.Diagnoses.Select(diag => diag.DiagnosisName).Distinct().ToList();
				foreach (string? criteria in names)
				{

					NameAutoTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria.Split(' ')));
				}
				var codes = context.Diagnoses.Select(diag => diag.Code).Distinct().ToList();
				foreach (string? criteria in codes)
				{

					CodeAutoTextBox.AddItem(new AutoCompleteEntry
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
				MessageBox.Show("Будь ласка, виберіть діагноз", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			DialogResult = true;
		}

		private void Name_TextChanged(object? sender, EventArgs e)
		{
			string diagnosisName = NameAutoTextBox.Text;

			using (var context = new ClinicContext())
			{
				var found= context.Diagnoses.FirstOrDefault(d => d.DiagnosisName == diagnosisName);

				if (found != null)
				{
					// Заповнення полів знайденою інформацією

					DataObject = found;
					CodeAutoTextBox.Text = found.Code;
				}
				else
				{
					// Якщо послуга не знайдена, очистити поля
					DataObject = null;
					CodeAutoTextBox.Text = "";
				}
			}
		}
		private void Code_TextChanged(object? sender, EventArgs e)
		{
			string diagnosisCode = CodeAutoTextBox.Text;

			using (var context = new ClinicContext())
			{
				var found = context.Diagnoses.FirstOrDefault(d => d.Code == diagnosisCode);

				if (found != null)
				{
					// Заповнення полів знайденою інформацією

					DataObject = found;
					NameAutoTextBox.Text = found.DiagnosisName;
				}
				else
				{
					// Якщо послуга не знайдена, очистити поля
					DataObject = null;
					NameAutoTextBox.Text = "";
				}
			}
		}
	}
}
