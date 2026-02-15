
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
using Clinic.DBModels;

using MessageBox = System.Windows.MessageBox;

namespace Clinic.Views.Admin.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для addFinancialAccountingWindow.xaml
    /// </summary>
    public partial class FinancialAccountingWindow : Window
	{

		public FinancialAccounting DataObject { get; }

		public DateOnly TransactionDate { get; set; }

		public string TransactionType { get; set; }

		public string TransactionDescription { get; set; }

		public decimal Amount { get; set; }

		public FinancialAccountingWindow()
		{
			InitializeComponent();
			datePicker.DisplayDateEnd = DateTime.Today;
			datePicker.DisplayDate = DateTime.Today;
			Label.Content = "Додавання нової фінансової операції";

		}
		public FinancialAccountingWindow(FinancialAccounting financialAccounting)
		{
			InitializeComponent();
			DataObject = financialAccounting;
			datePicker.DisplayDateEnd = DateTime.Today;
			datePicker.SelectedDate = new DateTime(financialAccounting.TransactionDate.Value.Year, financialAccounting.TransactionDate.Value.Month, financialAccounting.TransactionDate.Value.Day);
			typeComboBox.SelectedItem = financialAccounting.TransactionType;
			 DescriptionTextBox.Text = financialAccounting.TransactionDescription;
			CostUpDown.Value = financialAccounting.Amount;
			Label.Content = "Редагування фінансової операції";
			MessageBox.Show("Увага! Ви збираєтесь змінити важливу інформацію. Будьте уважні, оскільки зміна фінансової операції до зміни статистики клініки.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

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

			if (DescriptionTextBox.Text == null || DescriptionTextBox.Text.Trim() == ""
				|| CostUpDown.Value == null)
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
			TransactionDate = new DateOnly(datePicker.SelectedDate.Value.Year, datePicker.SelectedDate.Value.Month, datePicker.SelectedDate.Value.Day);
				TransactionType = ((ComboBoxItem)typeComboBox.SelectedItem).Content.ToString();
				TransactionDescription = DescriptionTextBox.Text;
				Amount = (decimal)CostUpDown.Value;

				DialogResult = true;

			
		}

	}
}
