
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using MessageBox = System.Windows.MessageBox;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Clinic.Views.Shared
{
	/// <summary>
	/// Логика взаимодействия для Login.xaml
	/// </summary>
	public partial class Login : Window
	{
		string resetCode;
		int state = 0;
		private string Email;

		public Login()
		{
			InitializeComponent();
		}
		private void close(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.DragMove();
		}

		private void Label_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			state = 1;
			Label.Content = "Відновлення пароля";

			label2.Visibility = Visibility.Collapsed;
			passwordBox2.Visibility = Visibility.Collapsed;
			button1.Content = "Відновити";
			button2.Visibility = Visibility.Visible;

			forgetLabel.Visibility = Visibility.Collapsed;

			passwordBox1.Password = string.Empty;
			passwordBox2.Password = string.Empty;
			textBox2.Text = string.Empty;
		}


		private void Button1_Click(object sender, RoutedEventArgs e)
		{
			switch (state)
			{
				case 0:
					//вхід
					Auth(textBox1.Text, passwordBox2.Password);
					break;
				case 1:
					// відправити код

					using (var context = new ClinicContext())
					{
						// Пошук користувача за електронною адресою
						var employee = context.Employees.FirstOrDefault(e => e.Email == textBox1.Text && e.Active == true);
						if (employee == null)
						{
							MessageBox.Show("Користувача з такою електронною адресою не знайдено.", "Помилка входу", MessageBoxButton.OK, MessageBoxImage.Error);
							return;
						}
						Email = textBox1.Text;
					}
					SendMail(textBox1.Text);

					label2.Visibility = Visibility.Visible;
					label2.Content = "Код:";
					textBox2.Visibility = Visibility.Visible;
					button1.Content = "Перевірити";
					state = 2;

					break;
				case 2:
					// Перевірити код

					if (textBox2.Text != resetCode)
					{
						MessageBox.Show("Введений код невірний. Будь ласка, перевірте і спробуйте ще раз.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
						return;
					}
					state = 3;
					Label.Content = "Змінна пароля";

					label1.Visibility = Visibility.Visible;
					label1.Content = "Новий пароль:";

					passwordBox1.Visibility = Visibility.Visible;
					textBox1.Visibility = Visibility.Collapsed;
					passwordBox1.Password = string.Empty;
					textBox1.Text = string.Empty;

					label2.Visibility = Visibility.Visible;
					label2.Content = "Підтвердження пароля:";

					passwordBox2.Visibility = Visibility.Visible;
					textBox2.Visibility = Visibility.Collapsed;
					passwordBox2.Password = string.Empty;
					textBox2.Text = string.Empty;
					label3.Visibility = Visibility.Visible;

					button1.Content = "Змінити пароль";

					break;
				case 3:
					// змінити пароль
					if (!IsValidPassword(passwordBox1.Password, passwordBox2.Password))
					{
						return;
					}
					using (var context = new ClinicContext())
					{
						// Пошук користувача за електронною адресою
						var employee = context.Employees.FirstOrDefault(e => e.Email == Email);
						if (employee != null)
						{
							using (var sha256 = SHA256.Create())
							{
								var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(passwordBox1.Password));
								var hashString = Convert.ToBase64String(hashBytes);

								employee.Password = hashString;
								employee.MustChangePassword = false;
							}



						}
						context.SaveChanges();
					}
					Reset();
					MessageBox.Show("Пароль успішно зміненно.", "Змінення паролю", MessageBoxButton.OK, MessageBoxImage.Information);
					break;
			}
		}
		public void Auth(string email, string password)
		{
			using (var context = new ClinicContext())
			{
				// Пошук користувача за електронною адресою
				var employee = context.Employees.FirstOrDefault(e => e.Email == email && e.Active == true);


				if (employee == null)
				{
					MessageBox.Show("Користувача з такою електронною адресою не знайдено.", "Помилка входу", MessageBoxButton.OK, MessageBoxImage.Error);
					return;
				}

				// Перевірка хешу паролю
				if (!VerifyPasswordHash(password, employee.Password))
				{
					MessageBox.Show("Неправильний пароль.", "Помилка входу", MessageBoxButton.OK, MessageBoxImage.Error);
					return;
				}
				else if (employee.MustChangePassword.HasValue && (bool)employee.MustChangePassword)
				{
					MessageBox.Show($"{employee.FirstName}, під час першого входу вам необхідно змінити пароль для забезпечення безпеки.", "Необхідність зміни паролю", MessageBoxButton.OK, MessageBoxImage.Warning);
					state = 3;
					Email = employee.Email;
					Label.Content = "Змінна пароля";
					label1.Visibility = Visibility.Visible;
					label1.Content = "Новий пароль:";
					passwordBox1.Visibility = Visibility.Visible;
					textBox1.Visibility = Visibility.Collapsed;
					passwordBox1.Password = string.Empty;
					textBox1.Text = string.Empty;
					label2.Visibility = Visibility.Visible;
					label2.Content = "Підтвердження пароля:";
					passwordBox2.Visibility = Visibility.Visible;
					textBox2.Visibility = Visibility.Collapsed;
					passwordBox2.Password = string.Empty;
					textBox2.Text = string.Empty;
					button1.Content = "Змінити пароль";
					label3.Visibility = Visibility.Visible;
					forgetLabel.Visibility = Visibility.Collapsed;
					return;
				}



				this.Hide();
				MainWindow f = new MainWindow(employee);
				f.Show();
				this.Close();

			}

		}
		private bool VerifyPasswordHash(string password, string storedHash)
		{
			using (var sha256 = SHA256.Create())
			{
				var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
				var hashString = Convert.ToBase64String(hashBytes);

				return hashString == storedHash;
			}
		}

		private void Button2_Click(object sender, RoutedEventArgs e)
		{
			Reset();


		}

		private void Reset()
		{
			state = 0;
			Label.Content = "Авторизація";

			label1.Visibility = Visibility.Visible;
			label1.Content = "Електронна пошта:";

			passwordBox1.Visibility = Visibility.Collapsed;
			textBox1.Visibility = Visibility.Visible;
			passwordBox1.Password = string.Empty;
			textBox1.Text = string.Empty;

			label2.Visibility = Visibility.Visible;
			label2.Content = "Пароль:";

			passwordBox2.Visibility = Visibility.Visible;
			textBox2.Visibility = Visibility.Collapsed;
			passwordBox2.Password = string.Empty;
			textBox2.Text = string.Empty;


			button1.Content = "Увійти";
			button2.Visibility = Visibility.Collapsed;

			forgetLabel.Visibility = Visibility.Visible;
			label3.Visibility = Visibility.Collapsed;

		}
		private void SendMail(string email)
		{
			resetCode = GenerateResetCode();

			MailAddress from = new MailAddress("dmitry.cheshenko@gmail.com", "E-Clinic");
			MailAddress to = new MailAddress(email);
			MailMessage m = new MailMessage(from, to);
			m.Subject = "Відновлення пароля E-Clinic";
			m.Body = $"<h2>Відновлення пароля E-Clinic</h2>\r\n\r\n<p>Ваш код для відновлення паролю: <strong>{resetCode}</strong></p>\r\n\r\n<p>Якщо ви не запитували відновлення паролю, проігноруйте це повідомлення.</p>";
			m.IsBodyHtml = true;
			SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
			smtp.Credentials = new NetworkCredential("dmitry.cheshenko@gmail.com", "hioxrngcvqqidblj");
			smtp.EnableSsl = true;
			smtp.Send(m);
			MessageBox.Show("На вашу пошту був відправлений код для відновлення пароля.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
		}
		public static string GenerateResetCode(int length = 6)
		{
			const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
			var random = new Random();
			var code = new char[length];
			for (int i = 0; i < length; i++)
			{
				code[i] = chars[random.Next(chars.Length)];
			}
			return new string(code);
		}
		public bool IsValidPassword(string password, string repeatPassword)
		{

			// Перевірка на довжину пароля
			if (password.Length < 8)
			{
				MessageBox.Show("Пароль повинен містити принаймні 8 символів.");
				return false;
			}

			// Перевірка на наявність великих літер
			if (!password.Any(char.IsUpper))
			{
				MessageBox.Show("Пароль повинен містити принаймні одну велику літеру.");
				return false;
			}

			// Перевірка на наявність маленьких літер
			if (!password.Any(char.IsLower))
			{
				MessageBox.Show("Пароль повинен містити принаймні одну малу літеру.");
				return false;
			}

			// Перевірка на наявність цифр
			if (!password.Any(char.IsDigit))
			{
				MessageBox.Show("Пароль повинен містити принаймні одну цифру.");
				return false;
			}

			// Перевірка на наявність спеціальних символів
			if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
			{
				MessageBox.Show("Пароль повинен містити принаймні один спеціальний символ.");
				return false;
			}

			// Перевірка, що пароль містить лише латинські букви
			if (!password.All(ch => ch < 128))
			{
				MessageBox.Show("Пароль повинен містити лише символи латинського алфавіту.");
				return false;
			}

			// Проходимо через пароль, перевіряючи кожні три символи на однаковість
			for (int i = 0; i < password.Length - 2; i++)
			{
				// Перевіряємо, чи три послідовні символи однакові
				if (password[i] == password[i + 1] && password[i] == password[i + 2])
				{
					MessageBox.Show("Пароль містить більше 3 однакових символів в одній группі.");
					return false;
				}
			}

			// Перевірка, що пароль не містить більше однієї групи з однакових букв, де довжина групи перевищує 2 символи.
			int identicalGroupCount = 0;
			for (int i = 0; i < password.Length - 1; i++)
			{
				if (password[i] == password[i + 1])
				{
					identicalGroupCount++;
					if (identicalGroupCount > 1)
					{
						MessageBox.Show("Пароль містить більше однієї групи однакових букв.");
						return false;
					}

				}
			}


			// Перевірка на співпадіння паролів
			if (password != repeatPassword)
			{
				MessageBox.Show("Паролі не співпадають.");
				return false;
			}

			return true;


		}
	}
}
