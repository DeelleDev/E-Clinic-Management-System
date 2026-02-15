
using Clinic.DBModels;

using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Clinic.Views.Admin
{
    /// <summary>
    /// Логика взаимодействия для LogPage.xaml
    /// </summary>
    public partial class LogPage : Page
	{

		public ObservableCollection<UserActionLog> Logs { get; set; } = new ObservableCollection<UserActionLog>();

		public LogPage()
		{
			InitializeComponent();

			DataContext = this;
		}

		private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshLogs();
		}

		public void RefreshLogs()
		{
			if (((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content != null && ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content != null)
			{
				string searchText = searchTextBox.Text.ToLower();
				string sortCriteria = ((ComboBoxItem)sortCriteriaComboBox.SelectedItem).Content.ToString();
				bool ascendingOrder = ((ComboBoxItem)sortOrderComboBox.SelectedItem).Content.ToString() == "За зростанням";

				var selectedTypes = typesListBox.SelectedItems.Cast<string>().ToList();
				var selectedRole = rolesListBox.SelectedItems.Cast<string>().ToList();
				var selectedDepartment = departmentListBox.SelectedItems.Cast<string>().ToList();
				var selectedSpecialities = specialitiesListBox.SelectedItems.Cast<string>().ToList();

				var dateTime1 = datePicker1.Value;
				var dateTime2 = datePicker2.Value;

				Logs.Clear();
				using (var context = new ClinicContext())
				{
					var newLogs = new ObservableCollection<UserActionLog>(context.UserActionLogs
						.Include(log => log.User)
							.ThenInclude(emp => emp.EmployeeSpecialty)
						.Where(log => ((string.IsNullOrEmpty(searchText) ||

						log.User.LastName.ToLower().Contains(searchText) ||
						log.User.FirstName.ToLower().Contains(searchText) ||
						log.User.MiddleName.ToLower().Contains(searchText) ||
						log.User.Role.ToLower().Contains(searchText) ||
						log.User.EmployeeSpecialty.Name.ToLower().Contains(searchText) ||
						log.User.Department.ToLower().Contains(searchText) ||
						log.ActionType.ToLower().Contains(searchText) ||
						log.Description.ToLower().Contains(searchText))
							&& ((!selectedTypes.Any() || selectedTypes.Contains(log.ActionType))
							&& (!selectedRole.Any() || selectedRole.Contains(log.User.Role))
							&& (!selectedDepartment.Any() || selectedDepartment.Contains(log.User.Department))
							&& (!selectedSpecialities.Any() || selectedSpecialities.Contains(log.User.EmployeeSpecialty.Name))
							&& (log.ActionDateTime >= dateTime1 && log.ActionDateTime <= dateTime2))))

						.OrderByProperty(sortCriteria switch
						{
							"Дата та час" => nameof(UserActionLog.ActionDateTime),
							"ID працівника" => nameof(UserActionLog.UserId),
							"Тип" => nameof(UserActionLog.ActionType),
							_ => nameof(UserActionLog.ActionDateTime), // Значення за замовчуванням для сортування
						}, ascendingOrder)

						.ToList());

					foreach(var log in newLogs) Logs.Add(log);	

				}
			}
		}


		public void RefreshCriteria()
		{
			using (var context = new ClinicContext())
			{
				specialitiesListBox.Items.Clear();
				var Criteria = context.UserActionLogs.Include(log => log.User).ThenInclude(emp => emp.EmployeeSpecialty).Select(log => log.User.EmployeeSpecialty.Name).Distinct().ToList();
				foreach (string? criteria in Criteria)
				{
					specialitiesListBox.Items.Add(criteria);
				}
				departmentListBox.Items.Clear();
				Criteria = context.UserActionLogs.Include(log => log.User).ThenInclude(emp => emp.EmployeeSpecialty).Select(log => log.User.Department).Distinct().ToList();
				foreach (string? criteria in Criteria)
				{
					departmentListBox.Items.Add(criteria);
				}
				rolesListBox.Items.Clear();
				Criteria = context.UserActionLogs.Include(log => log.User).ThenInclude(emp => emp.EmployeeSpecialty).Select(log => log.User.Role).Distinct().ToList();
				foreach (string? criteria in Criteria)
				{
					rolesListBox.Items.Add(criteria);
				}
				typesListBox.Items.Clear();
				Criteria = context.UserActionLogs.Select(log => log.ActionType).Distinct().ToList();
				foreach (string? criteria in Criteria)
				{
					typesListBox.Items.Add(criteria);
				}
				if (context.UserActionLogs.Min(log => log.ActionDateTime) != null)
					datePicker1.Value = (DateTime)context.UserActionLogs.Min(log => log.ActionDateTime);
				else datePicker1.Value = DateTime.Now;

				datePicker2.Value = DateTime.Now;

			}
		}

		private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RefreshLogs();
		}

		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			RefreshLogs();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			searchTextBox.Text = string.Empty;
			sortOrderComboBox.SelectedIndex = 0;
			sortCriteriaComboBox.SelectedIndex = 0;
			specialitiesListBox.SelectedItems.Clear();
			departmentListBox.SelectedItems.Clear();
			rolesListBox.SelectedItems.Clear();
			typesListBox.SelectedItems.Clear();
			RefreshCriteria();
			RefreshLogs();

		}

		private void datePicker_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
		{
			RefreshLogs();

		}
	}
}
