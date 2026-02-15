using Clinic.Controls;
using Clinic.DBModels;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace Clinic.Views.Admin.SecondaryWindows
{
    /// <summary>
    /// Логика взаимодействия для ServiceWindow.xaml
    /// </summary>
    public partial class ServiceWindow : Window, INotifyPropertyChanged
	{
		private string _searchText;
		public string SearchText
		{
			get => _searchText;
			set
			{
				_searchText = value;
				OnPropertyChanged(nameof(SearchText));
				FilterItems();
			}
		}
		public ObservableCollection<ListBoxItem> Items { get; set; } = new ObservableCollection<ListBoxItem>();

		private ICollectionView _collectionView;
		public ICollectionView FilteredItems
		{
			get => _collectionView;
			set
			{
				_collectionView = value;
				OnPropertyChanged(nameof(FilteredItems));
			}
		}
		private void FilterItems()
		{
			_collectionView = CollectionViewSource.GetDefaultView(Items);
			_collectionView.Filter = item => string.IsNullOrEmpty(SearchText) || ((ListBoxItem)item).Content.ToString().ToLower().Contains(SearchText.ToLower());
			_collectionView.Refresh();
		}

		public event PropertyChangedEventHandler PropertyChanged;
		protected virtual void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		public Service DataObject { get; }
		public string serviceName { get; internal set; }
		public string Description { get; internal set; }
		public string Category { get; internal set; }
		public decimal Cost { get; internal set; }
		public List<string> Specialties { get; internal set; }

		public ServiceWindow()
		{
			InitializeComponent();
			DataContext = this;

			RefreshHints();
			Label.Content = "Додавання нової послуги";
			FilterItems();
		}

		public ServiceWindow(Service dataObject) : this()
		{
			DataObject = dataObject;

			NameAutoTextBox.Text = dataObject.Name;
			CategoryAutoTextBox.Text = dataObject.Category;
			DescriptionTextBox.Text = dataObject.Description;
			List<string> selectedSpecialties = dataObject.SpecialtiesList;


			CostUpDown.Value = dataObject.Cost;
			Label.Content = "Редагування послуги";
			MessageBox.Show("Увага! Ви збираєтесь змінити важливу інформацію. Будьте уважні, оскільки зміна послуги призвиде до її зміни у медичних записах.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
			RefreshHints();
			FilterItems();
		}




		public void refreshListBox()
		{
			string searchText = searchTextBox.Text.ToLower();
			using (var context = new ClinicContext())
			{
				var specialtiesCriteria = Items
					.Where(spec => string.IsNullOrEmpty(searchText) || spec.Name.ToLower().Contains(searchText))
					.Select(spec => spec.Name)
					.Distinct()
					.ToList();
				specialtiesListBox.ItemsSource = specialtiesCriteria;
			}
		}

		public void RefreshHints()
		{
			using (var context = new ClinicContext())
			{
				var names = context.Examinations.Select(exam => exam.Name).Distinct().ToList();
				foreach (string? criteria in names)
				{

					NameAutoTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria.Split(' ')));
				}

				var categories = context.Services.Select(serv => serv.Category).Distinct().ToList();
				var categoriesEx = context.Examinations.Select(exam => exam.Category).Distinct().ToList();
				var combinedCategories = categories.Union(categoriesEx).ToList();

				foreach (string? criteria in combinedCategories)
				{

					CategoryAutoTextBox.AddItem(new AutoCompleteEntry
						(criteria, criteria.Split(' ')));
				}

				Items.Clear();

				var specialtiesCriteria = context.Specialties.Select(spec => spec.Name).Distinct().ToList();
				foreach (string? criteria in specialtiesCriteria)
				{
					ListBoxItem Item = new ListBoxItem();
					Item.Content = criteria;
					if (DataObject != null && DataObject.SpecialtiesList.Contains(criteria)) Item.IsSelected = true;
					else Item.IsSelected= false;

						Items.Add(Item);
				}
				// Оновлення відображення і виділення елементів у списку
				FilterItems();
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

			if (NameAutoTextBox.Text == null || NameAutoTextBox.Text.Trim() == "" ||
				CategoryAutoTextBox.Text == null || CategoryAutoTextBox.Text.Trim() == "" ||
				DescriptionTextBox.Text == null || DescriptionTextBox.Text.Trim() == ""
				|| CostUpDown.Value == null)
			{
				MessageBox.Show("Будь ласка, заповніть всі поля", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
			bool isNameDuplicate;
			using (var context = new ClinicContext())
			{
				isNameDuplicate = context.Services.Any(p => p.Name == NameAutoTextBox.Text);
			}

			if (!isNameDuplicate)
			{
				// Підтвердження для редагування даних
				if (DataObject != null)
				{
					MessageBoxResult result = MessageBox.Show("Ви впевнені, що хочете зберегти зміни?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
					if (result == MessageBoxResult.No || result == MessageBoxResult.None) return;
				}
				serviceName = NameAutoTextBox.Text;
				Category = CategoryAutoTextBox.Text;
				Description = DescriptionTextBox.Text;
				Specialties = specialtiesListBox.SelectedItems.Cast<ListBoxItem>().Select(it => it.Content.ToString()).ToList();
				Cost = (decimal)CostUpDown.Value;

				DialogResult = true;

			}
			else
			{
				MessageBox.Show("Послуга з таким ім'ям вже існує в базі даних", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
		}

		private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			FilterItems();
			//refreshListBox();
		}
	}
	public class Item : INotifyPropertyChanged
	{
		private bool _isSelected;
		public bool IsSelected
		{
			get => _isSelected;
			set
			{
				_isSelected = value;
				OnPropertyChanged(nameof(IsSelected));
			}
		}

		private string _name;
		public string Name
		{
			get => _name;
			set
			{
				_name = value;
				OnPropertyChanged(nameof(Name));
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;
		protected virtual void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
