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
    /// Логика взаимодействия для AddServiceWindow.xaml
    /// </summary>
    public partial class AddServiceWindow : Window
	{
		public Service? DataObject { get; private set; }
		public int specialtyId;
		public AddServiceWindow(int specialtyId)
		{
			InitializeComponent();
			Label.Content = "Додавання послуги";
			this.specialtyId = specialtyId;
			NameAutoTextBox.InputTextChanged += Name_TextChanged;
			NameAutoTextBox.Selection += Name_TextChanged;

			RefreshHints();

		}

		public AddServiceWindow(int specialtyId, Service dataObject) : this(specialtyId)
		{
			DataObject = dataObject;

			NameAutoTextBox.Text = dataObject.Name;
			CategoryAutoTextBox.Text = dataObject.Category;
			DescriptionTextBox.Text = dataObject.Description;
			CostUpDown.Value = dataObject.Cost;
			Label.Content = "Редагування послуги";

		}




		public void RefreshHints()
		{
			using (var context = new ClinicContext())
			{
				var names = context.SpecialtyServices
					.Include(ss => ss.SpecialtyServiceNavigation)
					.Include(ss => ss.ServiceSpecialty)
					.Where(srv => srv.SpecialtyServiceId == specialtyId).Select(srv => srv.ServiceSpecialty.Name).Distinct().ToList();
				foreach (string? criteria in names)
				{

					NameAutoTextBox.AddItem(new AutoCompleteEntry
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
				MessageBox.Show("Будь ласка, виберіть послугу", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			DialogResult = true;
		}

		private void Name_TextChanged(object? sender, EventArgs e)
		{
			string serviceName = NameAutoTextBox.Text;

			using (var context = new ClinicContext())
			{
				var foundService = context.Services.FirstOrDefault(s => s.Name == serviceName);

				if (foundService != null)
				{
					// Заповнення полів знайденою інформацією
					DataObject = foundService;
					CategoryAutoTextBox.Text = foundService.Category;
					DescriptionTextBox.Text = foundService.Description;
					CostUpDown.Value = foundService.Cost;
				}
				else
				{
					// Якщо послуга не знайдена, очистити поля
					DataObject = null;
					CategoryAutoTextBox.Text = "";
					DescriptionTextBox.Text = "";
					CostUpDown.Value = 0; 
				}
			}
		}
	}
}

