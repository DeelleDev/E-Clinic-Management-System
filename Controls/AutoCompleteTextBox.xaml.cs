using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ComboBox = System.Windows.Controls.ComboBox;
using Size = System.Windows.Size;
using TextBox = System.Windows.Controls.TextBox;

namespace Clinic.Controls
{
	/// <summary>
	/// Interaction logic for AutoCompleteTextBox.xaml
	/// </summary>    
	public partial class AutoCompleteTextBox : Canvas
	{
		#region Members
		private VisualCollection controls;
		private TextBox textBox;
		private ComboBox comboBox;
		public ObservableCollection<AutoCompleteEntry> autoCompletionList;
		private System.Timers.Timer keypressTimer;
		private delegate void TextChangedCallback();
		private bool insertText;
		private int delayTime;
		private int searchThreshold;
		#endregion

		#region Constructor
		public AutoCompleteTextBox()
		{
			controls = new VisualCollection(this);
			InitializeComponent();

			autoCompletionList = new ObservableCollection<AutoCompleteEntry>();
			searchThreshold = 2;        // default threshold to 2 char

			// set up the key press timer
			keypressTimer = new System.Timers.Timer();
			keypressTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent);

			// set up the text box and the combo box
			comboBox = new ComboBox();
			comboBox.IsSynchronizedWithCurrentItem = true;
			comboBox.IsTabStop = false;
			comboBox.SelectionChanged += comboBox_SelectionChanged;
			comboBox.SelectionChanged += new SelectionChangedEventHandler(comboBox_SelectionChanged);

			textBox = new TextBox();
			textBox.TextChanged += new TextChangedEventHandler(textBox_TextChanged);
			textBox.VerticalContentAlignment = VerticalAlignment.Center;

			controls.Add(comboBox);
			controls.Add(textBox);
		}

		#endregion

		#region Methods
		public string Text
		{
			get { return textBox.Text; }
			set
			{
				insertText = true;
				textBox.Text = value;
			}
		}

		public int DelayTime
		{
			get { return delayTime; }
			set { delayTime = value; }
		}

		public int Threshold
		{
			get { return searchThreshold; }
			set { searchThreshold = value; }
		}

		public void AddItem(AutoCompleteEntry entry)
		{
			autoCompletionList.Add(entry);
		}

		private void comboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			if (null != comboBox.SelectedItem)
			{
				insertText = true;
				ComboBoxItem cbItem = (ComboBoxItem)comboBox.SelectedItem;
				textBox.Text = cbItem.Content.ToString();
				// Викликаємо іншу подію
				Selection?.Invoke(sender, new mySelectionChangedEventArgs(cbItem.Content.ToString()));
			}
		}

		// Оголошуємо подію, яку потрібно сповістити
		public event myEventHagler Selection;

		public delegate void myEventHagler(object sender, mySelectionChangedEventArgs e);
		public class mySelectionChangedEventArgs : EventArgs
		{
			public string SelectedItem { get; }

			public mySelectionChangedEventArgs(string selectedItem)
			{
				SelectedItem = selectedItem;
			}
		}
		private void TextChanged()
		{
			try
			{
				comboBox.Items.Clear();
				if (textBox.Text.Length >= searchThreshold)
				{
					int count = 0; // Лічильник для відслідковування кількості доданих елементів

					foreach (AutoCompleteEntry entry in autoCompletionList)
					{
						foreach (string word in entry.KeywordStrings)
						{
							if (word.StartsWith(textBox.Text, StringComparison.CurrentCultureIgnoreCase))
							{
								ComboBoxItem cbItem = new ComboBoxItem();
								cbItem.Content = entry.ToString();
								comboBox.Items.Add(cbItem);

								count++; // Збільшуємо лічильник
								break;
							}
						}
						if (count >= 15) // Якщо додали 15 елементів, виходимо з зовнішнього циклу
							break;
					}

					comboBox.IsDropDownOpen = comboBox.HasItems;
				}
				else
				{
					comboBox.IsDropDownOpen = false;
				}
			}
			catch { }
		}

		private void OnTimedEvent(object source, System.Timers.ElapsedEventArgs e)
		{
			keypressTimer.Stop();
			Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Normal,
				new TextChangedCallback(this.TextChanged));
		}

		private void textBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			// text was not typed, do nothing and consume the flag
			if (insertText == true) insertText = false;

			// if the delay time is set, delay handling of text changed
			else
			{
				if (delayTime > 0)
				{
					keypressTimer.Interval = delayTime;
					keypressTimer.Start();
				}
				else
				{
					TextChanged();

				};
			}
			InputTextChanged?.Invoke(sender, e);

		}
		// Оголошуємо подію, яку потрібно сповістити
		public event EventHandler InputTextChanged;
		protected override Size ArrangeOverride(Size arrangeSize)
		{
			textBox.Arrange(new Rect(arrangeSize));
			comboBox.Arrange(new Rect(arrangeSize));
			return base.ArrangeOverride(arrangeSize);
		}

		protected override Visual GetVisualChild(int index)
		{
			return controls[index];
		}

		protected override int VisualChildrenCount
		{
			get { return controls.Count; }
		}
		#endregion
	}
}