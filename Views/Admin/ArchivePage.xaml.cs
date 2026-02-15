using Clinic.DBModels;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using CheckBox = System.Windows.Controls.CheckBox;
using MessageBox = System.Windows.MessageBox;


namespace Clinic.Views.Admin
{
    /// <summary>
    /// Логика взаимодействия для ArchivePage.xaml
    /// </summary>
    public partial class ArchivePage : Page
	{
		private Employee employee;

		public ArchivePage(Employee employee)
		{
			InitializeComponent();
			ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
			string basePath = AppDomain.CurrentDomain.BaseDirectory;
			SavePath1.Text = basePath + "Backups";
			SavePath2.Text = basePath + "Backups";
			SavePath3.Text = basePath + "Exports";

			// Проверяем, существует ли папка
			if (!Directory.Exists(basePath + "Backups"))
			{
				// Если не существует, создаем папку
				Directory.CreateDirectory(basePath + "Backups");
			}

			// Проверяем, существует ли папка
			if (!Directory.Exists(basePath + "Exports"))
			{
				// Если не существует, создаем папку
				Directory.CreateDirectory(basePath + "Exports");
			}
			updateArchivesListBox(basePath + "Backups");
			this.employee = employee;
		}

		private void updateArchivesListBox(string folderPath)
		{
			// Очистка списку перед додаванням нових елементів
			ArchivesListBox.Items.Clear();

			try
			{
				// Отримання списку файлів з розширенням .bak у вказаній папці
				string[] backupFiles = Directory.GetFiles(folderPath, "*.bak");

				// Додавання імен файлів до списку
				foreach (string file in backupFiles)
				{
					ArchivesListBox.Items.Add(Path.GetFileName(file));
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error updating archives list: {ex.Message}");
				// Обробка помилок, якщо вони виникнуть під час отримання файлів або додавання їх до списку
			}
		}

		private void AllFeatures_CheckedChanged(object sender, RoutedEventArgs e)
		{
			CheckBox senderCheckBox = sender as CheckBox;
			StackPanel parent = senderCheckBox.Parent as StackPanel;
			StackPanel son = parent.Children[1] as StackPanel;

			if (senderCheckBox.IsChecked == null)
			{
				senderCheckBox.IsChecked = false;
			}
			bool newVal = (senderCheckBox.IsChecked == true);

			foreach (var child in son.Children)
			{
				if (child is CheckBox checkBox)
				{
					checkBox.IsChecked = newVal;
				}
			}

		}
		private void cbFeature_CheckedChanged(object sender, RoutedEventArgs e)
		{
			CheckBox senderCheckBox = sender as CheckBox;
			StackPanel parent = senderCheckBox.Parent as StackPanel;
			StackPanel garndparent = parent.Parent as StackPanel;
			CheckBox allCheckBox = garndparent.Children[0] as CheckBox;
			allCheckBox.Indeterminate -= AllFeatures_CheckedChanged;
			allCheckBox.IsChecked = null;
			allCheckBox.Indeterminate += AllFeatures_CheckedChanged;

			bool allChecked = true;

			foreach (var child in parent.Children)
			{
				if (child is CheckBox checkBox)
				{
					if (checkBox.IsChecked == false)
					{
						allChecked = false;
						break; // Виходимо з циклу, якщо хоча б одне значення IsChecked дорівнює false
					}
				}
			}


			bool allUnchecked = true;

			foreach (var child in parent.Children)
			{
				if (child is CheckBox checkBox)
				{
					if (checkBox.IsChecked == true)
					{
						allUnchecked = false;
						break; // Виходимо з циклу, якщо хоча б одне значення IsChecked дорівнює true
					}
				}
			}
			if (allChecked)
			{
				allCheckBox.IsChecked = true;
			}
			else if (allUnchecked)
			{
				allCheckBox.IsChecked = false;
			}
		}

		private void CreateArchive_Click(object sender, RoutedEventArgs e)
		{
			if (SavePath1.Text == string.Empty)
			{

				return;
			}

			string folderPath = SavePath1.Text;
			string fileName = $"ClinicBackup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
			string filePath = Path.Combine(folderPath, fileName);

			// Перевірте, чи існує існуючий файл
			if (!Directory.Exists(folderPath))
			{
				try
				{
					Directory.CreateDirectory(folderPath);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Виникла помилка під час створення папки: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
					return;
				}

			}

			CreateBackup(filePath);
		}


		public void CreateBackup(string backupPath)
		{
			try
			{
				using (var context = new ClinicContext())
				{
					// Резервне копіювання бази даних
					context.Database.ExecuteSqlRaw($"BACKUP DATABASE Clinic TO DISK = '{backupPath}' WITH INIT;");

					// Резервне копіювання журналу транзакцій
					context.Database.ExecuteSqlRaw($"BACKUP LOG Clinic TO DISK = '{Path.ChangeExtension(backupPath, ".trn")}' WITH INIT;");
				}
				MessageBox.Show("Резервна копія створенна успішно!", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				ActionLog.AddLog(employee.EmployeeId, "Резервне копіювання", "Створенна резервна копія");

			}
			catch (Exception ex)
			{
				MessageBox.Show($"Виникла помилка під час створення резервної копії: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void RestoreArchive_Click(object sender, RoutedEventArgs e)
		{
			if (SavePath2.Text == string.Empty)
			{

				return;
			}

			string folderPath = SavePath2.Text;

			string fileName = ArchivesListBox.SelectedItem.ToString();
			string filePath = Path.Combine(folderPath, fileName);

			// Перевірте, чи існує існуючий файл
			// Перевірте, чи існує існуючий файл
			if (!File.Exists(filePath))
			{

				MessageBox.Show("Файл не знайдено перевірте шлях.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				return;

			}
		

			RestoreDatabase(filePath);
		}
		public void RestoreDatabase(string backupFilePath)
		{
			try
			{
				using (var context = new ClinicContext())
				{
					context.Database.ExecuteSqlRaw($"ALTER DATABASE Clinic SET SINGLE_USER WITH ROLLBACK IMMEDIATE;");

					context.Database.ExecuteSqlRaw($"USE master; RESTORE DATABASE Clinic FROM DISK='{backupFilePath}' WITH REPLACE;");

					context.Database.ExecuteSqlRaw($"ALTER DATABASE Clinic SET MULTI_USER;");

				}
				MessageBox.Show("База даних відновленна успішно!", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
				ActionLog.AddLog(employee.EmployeeId, "Відновлення", "База даних була відновленна");

			}
			catch (Exception ex)
			{
				MessageBox.Show($"Виникла помилка під час відновлення бази даних: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void Export_Click(object sender, RoutedEventArgs e)
		{
			List<string> tables = new List<string>();

			foreach (CheckBox checkBox in cbList.Children)
			{
				if (checkBox.IsChecked == true)
				{
					switch (checkBox.Tag)
					{
						case "0":
							{
								tables.Add("Employees");
								tables.Add("Specialties");
								break;
							}
						case "1":
							{
								tables.Add("Schedules");
								tables.Add("Times");
								break;
							}
						case "2":
							{
								tables.Add("Patients");
								tables.Add("MedicalCards");
								tables.Add("Appointments");
								tables.Add("AppointmentServices");
								tables.Add("Services");
								tables.Add("AppointmentExaminations");
								tables.Add("Examinations");
								tables.Add("AppointmentDiagnoses");
								tables.Add("Diagnoses");
								tables.Add("PrescribedMedications");
								break;
							}
						case "3":
							{
								tables.Add("Services");
								tables.Add("SpecialtyServices");
								tables.Add("Specialties");
								break;
							}
						case "4":
							{
								tables.Add("Examinations");
								break;
							}
						case "5":
							{
								tables.Add("FinancialAccountings");
								break;
							}
					}
				}

			}
			tables = tables.Distinct().ToList();



			if (SavePath3.Text == string.Empty)
			{

				return;
			}

			string folderPath = SavePath3.Text;
			string fileName = $"Експорт_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
			string filePath = Path.Combine(folderPath, fileName);

			// Перевірте, чи існує існуючий файл
			if (!Directory.Exists(folderPath))
			{

				try
				{
					Directory.CreateDirectory(folderPath);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Виникла помилка під час створення папки: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
					return;
				}

			}

			ExportToExcel(filePath, tables);
		}

		public void ExportToExcel(string excelFilePath, List<string> tablesToExport)
		{
			try
			{
				using (var context = new ClinicContext())
				{
					using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(excelFilePath)))
					{
						foreach (var tableName in tablesToExport)
						{
							var dbSetProperty = context.GetType().GetProperty(tableName);
							if (dbSetProperty != null &&
								dbSetProperty.PropertyType.IsGenericType &&
								dbSetProperty.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>))
							{
								var entityType = dbSetProperty.PropertyType.GetGenericArguments().First();
								var dbSet = dbSetProperty.GetValue(context) as IEnumerable<object>;
								var worksheet = excelPackage.Workbook.Worksheets.Add(entityType.Name);

								int headerColumn = 1;
								foreach (var property in entityType.GetProperties())
								{
									worksheet.Cells[1, headerColumn].Value = property.Name;
									headerColumn++;
								}

								int row = 2;
								foreach (var item in dbSet)
								{
									int column = 1;
									foreach (var property in entityType.GetProperties())
									{
										var value = property.GetValue(item);
										worksheet.Cells[row, column].Value = value;
										column++;
									}
									row++;
								}
							}
							else
							{
								MessageBox.Show($"Table '{tableName}' not found or not of type DbSet.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
							}
						}

						excelPackage.Save();
					}
				}
				MessageBox.Show("Дані експортовані успішно!", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Помилка під час експортування даних: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void Button_Click_1(object sender, RoutedEventArgs e)
		{
			// Створюємо діалог вибору папки
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			DialogResult result = folderBrowserDialog.ShowDialog();

			if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
			{
				string folderPath = folderBrowserDialog.SelectedPath;


				// Зберігаємо шлях до файлу
				SavePath1.Text = folderPath;
			}
		}


		private void Button_Click_2(object sender, RoutedEventArgs e)
		{
			string basePath = AppDomain.CurrentDomain.BaseDirectory;

			SavePath1.Text = basePath + "Backups";

		}

		private void Button_Click_3(object sender, RoutedEventArgs e)
		{
			// Створюємо діалог вибору папки
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			DialogResult result = folderBrowserDialog.ShowDialog();

			if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
			{
				string folderPath = folderBrowserDialog.SelectedPath;


				// Зберігаємо шлях до файлу
				SavePath2.Text = folderPath;
				updateArchivesListBox(folderPath);
			}
		}

		private void Button_Click_4(object sender, RoutedEventArgs e)
		{
			string basePath = AppDomain.CurrentDomain.BaseDirectory;

			SavePath2.Text = basePath + "Backups";
		}

		private void Button_Click_5(object sender, RoutedEventArgs e)
		{


			// Створюємо діалог вибору папки
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			DialogResult result = folderBrowserDialog.ShowDialog();

			if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
			{
				string folderPath = folderBrowserDialog.SelectedPath;


				// Зберігаємо шлях до файлу
				SavePath3.Text = folderPath;

			}
		}

		private void Button_Click_6(object sender, RoutedEventArgs e)
		{
			string basePath = AppDomain.CurrentDomain.BaseDirectory;

			SavePath3.Text = basePath + "Exports";
		}


	}
}
