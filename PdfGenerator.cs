using Clinic.DBModels;

using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.VisualBasic;
using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using static Clinic.Views.Admin.TimetablePage;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;
using LiveCharts.Wpf;
using LiveChartsCore.SkiaSharpView.SKCharts;
using iText.IO.Image;
using Image = iText.Layout.Element.Image;
using System.Collections.ObjectModel;
using LiveChartsCore;

namespace Clinic
{


    public static class PdfGenerator
	{
		public static void GeneratePdf(IEnumerable<Employee> employees)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітРобітники.pdf";
			if (saveFileDialog.ShowDialog() != true) return;
			string filePath = saveFileDialog.FileName;
			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			PageSize pageSize = PageSize.A4.Rotate();
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument, pageSize);
			// Додайте таблицю
			Table table = new Table(UnitValue.CreatePercentArray(7)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetFont(font);
			table.SetBorder(new SolidBorder(1f));
			// Добавляем заголовки столбцов
			table.AddHeaderCell(new Cell().Add(new Paragraph("ПІБ")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Спеціальність")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Відділ")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Роль")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Електронна пошта")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Телефон")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Заробітна плата")));
			// Добавляем данные о каждом сотруднике в таблицу
			foreach (var employee in employees)
			{
				table.AddCell(employee.FullName);
				table.AddCell(employee.EmployeeSpecialty.Name);
				table.AddCell(employee.Department);
				table.AddCell(employee.Role);
				table.AddCell(employee.Email);
				table.AddCell(employee.Phone);
				table.AddCell(employee.Salary.ToString());
			}
			// Добавляем таблицу в документ
			doc.Add(table);
			// Закрываем документ
			doc.Close();
			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
		}
		public static void GeneratePdf(IEnumerable<Patient> patients)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітПацієнти.pdf";

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");
			PageSize pageSize = PageSize.A4.Rotate();

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument, pageSize);

			// Додайте таблицю
			Table table = new Table(UnitValue.CreatePercentArray(5)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetFont(font);
			table.SetBorder(new SolidBorder(1f));

			// Добавляем заголовки столбцов
			table.AddHeaderCell(new Cell().Add(new Paragraph("ПІБ")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Дата народження")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Адреса")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Телефон")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Електронна пошта")));


			// Добавляем данные о каждом сотруднике в таблицу
			foreach (var patient in patients)
			{
				table.AddCell(patient.FullName);
				table.AddCell(patient.DateOfBirth.ToString());
				table.AddCell(patient.Address);
				table.AddCell(patient.Phone);
				table.AddCell(patient.Email);
			}

			// Добавляем таблицу в документ
			doc.Add(table);

			// Закрываем документ
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}
		public static void GeneratePdf(IEnumerable<Examination> examinations)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітОбстеження.pdf";

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");
			PageSize pageSize = PageSize.A4.Rotate();

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument, pageSize);

			// Додайте таблицю
			Table table = new Table(UnitValue.CreatePercentArray(3)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetFont(font);
			table.SetBorder(new SolidBorder(1f));

			// Добавляем заголовки столбцов
			table.AddHeaderCell(new Cell().Add(new Paragraph("ID")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Назва")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Категорія")));

			// Добавляем данные о каждом сотруднике в таблицу
			foreach (var examination in examinations)
			{
				table.AddCell(examination.ExaminationId.ToString());
				table.AddCell(examination.Name);
				table.AddCell(examination.Category);
			}

			// Добавляем таблицу в документ
			doc.Add(table);

			// Закрываем документ
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}
		public static void GeneratePdf(IEnumerable<Service> Services)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітПослуги.pdf";

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");
			PageSize pageSize = PageSize.A4.Rotate();

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument, pageSize);

			// Додайте таблицю
			Table table = new Table(UnitValue.CreatePercentArray(6)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetFont(font);
			table.SetBorder(new SolidBorder(1f));

			// Добавляем заголовки столбцов
			table.AddHeaderCell(new Cell().Add(new Paragraph("ID")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Назва")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Категорія")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Опис")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Спеціальність")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Вартість")));

			// Добавляем данные о каждом сотруднике в таблицу
			foreach (var service in Services)
			{
				table.AddCell(service.ServiceId.ToString());
				table.AddCell(service.Name);
				table.AddCell(service.Category);
				table.AddCell(service.Description);
				table.AddCell(service.Specialties);
				table.AddCell(service.Cost.ToString());
			}

			// Добавляем таблицу в документ
			doc.Add(table);

			// Закрываем документ
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}
		public static void GeneratePdf(IEnumerable<EmployeeSchedule> timetable, string label)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітРозклад.pdf";

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			PageSize pageSize = PageSize.A4.Rotate();

			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument, pageSize);

			// Создаем параграф с вашим текстом
			Paragraph paragraph = new Paragraph(label);

			// Добавляем параграф к документу
			doc.Add(paragraph);
			doc.Add(new Paragraph(" "));

			// Додайте таблицю
			Table table = new Table(UnitValue.CreatePercentArray(8)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetFont(font);
			table.SetBorder(new SolidBorder(1f));

			// Добавляем заголовки столбцов
			table.AddHeaderCell(new Cell().Add(new Paragraph("Лікар")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Понеділок")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Вівторок")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Середа")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Четвер")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("П'ятниця")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Субота")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Неділя")));

			// Добавляем данные о каждом сотруднике в таблицу
			foreach (var row in timetable)
			{
				table.AddCell(row.Employee.FullName + " " + row.Employee.EmployeeSpecialty.Name + " " + row.ScheduleForWeek?.TotalWorkTimeString ?? "");

					table.AddCell(row.ScheduleForWeek != null ? string.Join(" ", row.ScheduleForWeek?.ScheduleByDay[0].Select(time => time.WorkHours).ToArray()) : "");
					table.AddCell(row.ScheduleForWeek != null ? string.Join(" ", row.ScheduleForWeek?.ScheduleByDay[1].Select(time => time.WorkHours).ToArray()) : "");
					table.AddCell(row.ScheduleForWeek != null ? string.Join(" ", row.ScheduleForWeek?.ScheduleByDay[2].Select(time => time.WorkHours).ToArray()) : "");
					table.AddCell(row.ScheduleForWeek != null ? string.Join(" ", row.ScheduleForWeek?.ScheduleByDay[3].Select(time => time.WorkHours).ToArray()) : "");
					table.AddCell(row.ScheduleForWeek != null ? string.Join(" ", row.ScheduleForWeek?.ScheduleByDay[4].Select(time => time.WorkHours).ToArray()) : "");
					table.AddCell(row.ScheduleForWeek != null ? string.Join(" ", row.ScheduleForWeek?.ScheduleByDay[5].Select(time => time.WorkHours).ToArray()) : "");
					table.AddCell(row.ScheduleForWeek != null ? string.Join(" ", row.ScheduleForWeek?.ScheduleByDay[6].Select(time => time.WorkHours).ToArray()) : "");
				
			}

			// Добавляем таблицу в документ
			doc.Add(table);

			// Закрываем документ
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}
		public static void GeneratePdf(IEnumerable<Appointment> appointments)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітЗаписи.pdf";

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");
			PageSize pageSize = PageSize.A4.Rotate();

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument, pageSize);

			// Додайте таблицю
			Table table = new Table(UnitValue.CreatePercentArray(7)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetFont(font);
			table.SetBorder(new SolidBorder(1f));

			// Добавляем заголовки столбцов
			table.AddHeaderCell(new Cell().Add(new Paragraph("ID Запису")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("ПІБ Пацієнта")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("ПІБ Лікаря")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Послуги")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Дата запису")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Час запису")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Статус")));


			// Добавляем данные о каждом сотруднике в таблицу
			foreach (var appointment in appointments)
			{
				table.AddCell(appointment.AppointmentId.ToString());
				table.AddCell(appointment.AppointmentPatient.FullName.ToString());
				table.AddCell(appointment.AppointmentEmployee.FullName.ToString());
				table.AddCell(appointment.Services.ToString());
				table.AddCell(appointment.Date.ToString());
				table.AddCell(appointment.StartTime.ToString());
				table.AddCell(appointment.Status.ToString());
			}

			// Добавляем таблицу в документ
			doc.Add(table);

			// Закрываем документ
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}
		public static void GeneratePdf(iText.Layout.Document doc, Appointment appointment)
		{
			doc.Add(new Paragraph(" "));

			doc.Add(new Paragraph("Дата: " + appointment.Date + " " + appointment.StartTime));
			doc.Add(new Paragraph("№ картки: " + appointment.AppointmentId));
			doc.Add(new Paragraph("П.І.Б. " + appointment.AppointmentPatient.FullName));
			doc.Add(new Paragraph("Дата народження: " + appointment.AppointmentPatient.DateOfBirth));

			doc.Add(new Paragraph(" "));
			Paragraph paragraph = new Paragraph("Консультація спеціаліста");
			paragraph.SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER);
			doc.Add(paragraph);

			doc.Add(new Paragraph("Діагноз МКХ (попередній діагноз):"));
			foreach (var diagnosis in appointment.DiagnosisList)
			{
				doc.Add(new Paragraph(diagnosis.Code + " " + diagnosis.DiagnosisName));

			}
			doc.Add(new Paragraph("Діагноз:"));
			doc.Add(new Paragraph(appointment.ClinicalDiagnosis != null ? appointment.ClinicalDiagnosis : "-"));

			doc.Add(new Paragraph("Надані послуги в рамках прийому:"));

			Table table = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetBorder(new SolidBorder(1f));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Назва послуги")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Ціна послуги")));

			foreach (var service in appointment.ServicesList)
			{
				table.AddCell(service.Name);
				table.AddCell(service.Cost.ToString());

			}
			doc.Add(table);
			doc.Add(new Paragraph(" "));

			doc.Add(new Paragraph("Призначені обстеження:"));

			Table table2 = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();
			table2.SetWidth(UnitValue.CreatePercentValue(100));
			table2.SetBorder(new SolidBorder(1f));
			table2.AddHeaderCell(new Cell().Add(new Paragraph("Назва обстеження")));
			table2.AddHeaderCell(new Cell().Add(new Paragraph("Категорія обстеження")));

			foreach (var examination in appointment.ExaminationsList)
			{
				table2.AddCell(examination.Name);
				table2.AddCell(examination.Category);

			}
			doc.Add(table2);
			doc.Add(new Paragraph(" "));

			doc.Add(new Paragraph("Призначені медикаменти:"));

			Table table3 = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();
			table3.SetWidth(UnitValue.CreatePercentValue(100));
			table3.SetBorder(new SolidBorder(1f));
			table3.AddHeaderCell(new Cell().Add(new Paragraph("Назва медикаменту")));
			table3.AddHeaderCell(new Cell().Add(new Paragraph("Приймати, днів")));
			table3.AddHeaderCell(new Cell().Add(new Paragraph("Коментар")));

			foreach (var medication in appointment.PrescribedMedications)
			{
				table3.AddCell(medication.MedicationName);
				table3.AddCell(medication.Duration);
				table3.AddCell(medication.Comment);

			}
			doc.Add(table3);
			doc.Add(new Paragraph(" "));

			doc.Add(new Paragraph("Коментар лікаря:"));
			doc.Add(new Paragraph(appointment.Comment != null ? appointment.Comment : "-"));
			doc.Add(new Paragraph(" "));

			doc.Add(new Paragraph("Лікар: "+ appointment.AppointmentEmployee.FullName));


		}
		public static void GeneratePdf(Appointment appointment)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітЗвернення.pdf";
			if (saveFileDialog.ShowDialog() != true) return;
			string filePath = saveFileDialog.FileName;
			// Перевірка, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");
			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument);
			doc.SetFont(font);
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph("Дата: " + appointment.Date + " " + appointment.StartTime));
			doc.Add(new Paragraph("№ картки: " + appointment.AppointmentId));
			doc.Add(new Paragraph("П.І.Б. " + appointment.AppointmentPatient.FullName));
			doc.Add(new Paragraph("Дата народження: " + appointment.AppointmentPatient.DateOfBirth));
			doc.Add(new Paragraph(" "));
			Paragraph paragraph = new Paragraph("Консультація спеціаліста");
			paragraph.SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER);
			doc.Add(paragraph);
			doc.Add(new Paragraph("Діагноз МКХ (попередній діагноз):"));
			foreach (var diagnosis in appointment.DiagnosisList)
			{
				doc.Add(new Paragraph(diagnosis.Code + " " + diagnosis.DiagnosisName));

			}
			doc.Add(new Paragraph("Діагноз:"));
			doc.Add(new Paragraph(appointment.ClinicalDiagnosis));
			doc.Add(new Paragraph("Надані послуги в рамках прийому:"));
			Table table = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetBorder(new SolidBorder(1f));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Назва послуги")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Ціна послуги")));
			foreach (var service in appointment.ServicesList)
			{
				table.AddCell(service.Name);
				table.AddCell(service.Cost.ToString());

			}
			doc.Add(table);
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph("Призначені обстеження:"));
			Table table2 = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();
			table2.SetWidth(UnitValue.CreatePercentValue(100));
			table2.SetBorder(new SolidBorder(1f));
			table2.AddHeaderCell(new Cell().Add(new Paragraph("Назва обстеження")));
			table2.AddHeaderCell(new Cell().Add(new Paragraph("Категорія обстеження")));
			foreach (var examination in appointment.ExaminationsList)
			{
				table2.AddCell(examination.Name);
				table2.AddCell(examination.Category);

			}
			doc.Add(table2);
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph("Призначені медикаменти:"));
			Table table3 = new Table(UnitValue.CreatePercentArray(3)).UseAllAvailableWidth();
			table3.SetWidth(UnitValue.CreatePercentValue(100));
			table3.SetBorder(new SolidBorder(1f));
			table3.AddHeaderCell(new Cell().Add(new Paragraph("Назва медикаменту")));
			table3.AddHeaderCell(new Cell().Add(new Paragraph("Приймати, днів")));
			table3.AddHeaderCell(new Cell().Add(new Paragraph("Коментар")));
			foreach (var medication in appointment.PrescribedMedications)
			{
				table3.AddCell(medication.MedicationName);
				table3.AddCell(medication.Duration);
				table3.AddCell(medication.Comment);

			}
			doc.Add(table3);
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph("Коментар лікаря:"));
			doc.Add(new Paragraph(appointment.Comment));
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph("Лікар: " + appointment.AppointmentEmployee.FullName));
			doc.Close();
			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
		}

		public static void GeneratePdf(IEnumerable<FinancialAccounting> financials, SKCartesianChart chart)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітФінанси.pdf";

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");
			PageSize pageSize = PageSize.A4.Rotate();

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument, pageSize);
			doc.SetFont(font);

			doc.Add(new Paragraph("Графік доходів та витат за останні 12 місяців"));
			chart.SaveImage("Chart.png");
			Image img = new Image(ImageDataFactory.Create("Chart.png"));
			doc.Add(img);
			doc.Add(new AreaBreak());


			// Додайте таблицю
			Table table = new Table(UnitValue.CreatePercentArray(4)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetFont(font);
			table.SetBorder(new SolidBorder(1f));

			// Добавляем заголовки столбцов
			table.AddHeaderCell(new Cell().Add(new Paragraph("Дата")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Тип")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Опис")));
			table.AddHeaderCell(new Cell().Add(new Paragraph("Сума")));


			// Добавляем данные о каждом сотруднике в таблицу
			foreach (var financial in financials)
			{
				table.AddCell(financial.TransactionDate.ToString());
				table.AddCell(financial.TransactionType.ToString());
				table.AddCell(financial.TransactionDescription.ToString());
				table.AddCell(financial.Amount.ToString());
			}

			// Добавляем таблицу в документ
			doc.Add(table);

			// Закрываем документ
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}
		public static void GeneratePdf(MedicalCard medicalCard)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітМедичнаКартка.pdf";

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument);
			doc.SetFont(font);

			Paragraph paragraph = new Paragraph(medicalCard.MedicalCardPatient.FullName + " " + medicalCard.MedicalCardPatient.DateOfBirth);
			paragraph.SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER);
			doc.Add(paragraph);
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph(" "));

			doc.Add(new Paragraph("Контакти: " + medicalCard.MedicalCardPatient.Phone + " " + medicalCard.MedicalCardPatient.Email));
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph("Алергії: " + medicalCard.Allergies));
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph("Хронічні захворювання: " + medicalCard.ChronicIllnesses));
			doc.Add(new Paragraph(" "));
			doc.Add(new Paragraph("Примітки: " + medicalCard.Notes));

			// Добавляем данные о каждом сотруднике в таблицу
			foreach (var appointment in medicalCard.Appointments)
			{
				doc.Add(new AreaBreak());
				GeneratePdf(doc, appointment);
			}

			// Закрываем документ
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}
		public static void GeneratePdf(List<ObservableCollection<KeyValuePair<string, int>>> tables, List<SKCartesianChart> charts, List<List<string>> headers, List<string> labels)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = "ЗвітСтатистика.pdf";

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			// Перевірте, чи існує існуючий файл
			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}
			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");
			PageSize pageSize = PageSize.A4.Rotate();

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument, pageSize);


			for (int i = 0; i < 4; i++) {
				doc.Add(new Paragraph(labels[i]));
				doc.Add(new Paragraph(" "));

				Table table = new Table(UnitValue.CreatePercentArray(4)).UseAllAvailableWidth();
				table.SetWidth(UnitValue.CreatePercentValue(100));
				table.SetFont(font);
				table.SetBorder(new SolidBorder(1f));

				foreach(var header in headers[i])
				{
					table.AddHeaderCell(new Cell().Add(new Paragraph(header)));
				}

				foreach (var pair in tables[i])
				{
					table.AddCell(pair.Key.ToString());
					table.AddCell(pair.Value.ToString());
				}
				doc.Add(table);

				charts[i].SaveImage("Chart.png");
				Image img = new Image(ImageDataFactory.Create("Chart.png"));
				doc.Add(img);

				doc.Add(new AreaBreak());
			}

			// Закрываем документ
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);

		}


		//PdfGenerator.GeneratePdf(employees, "ЗвітРобітники.pdf", "Звіт про робітників", new string[] { "ПІБ", "Спеціальність", "Відділ", "Роль", "Електронна пошта", "Телефон", "Заробітна плата" });
		public static void GeneratePdf<T>(IEnumerable<T> data, string fileName, string label, string[] headers)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PDF Files|*.pdf";
			saveFileDialog.FileName = fileName;

			if (saveFileDialog.ShowDialog() != true) return;

			string filePath = saveFileDialog.FileName;

			if (File.Exists(filePath))
			{
				try
				{
					File.Delete(filePath);
				}
				catch (IOException)
				{
					MessageBox.Show("Файл використовується іншим процесом. Закрийте всі посилання на файл та спробуйте ще раз.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
					return;
				}
			}

			string fontPath = Path.Combine(Environment.CurrentDirectory, "Resources", "Arial.ttf");
			PdfFont font = PdfFontFactory.CreateFont(fontPath, "CP1251");

			PdfDocument pdfDocument = new PdfDocument(new PdfWriter(filePath));
			iText.Layout.Document doc = new iText.Layout.Document(pdfDocument);

			Paragraph paragraph = new Paragraph(label);
			doc.Add(paragraph);
			doc.Add(new Paragraph(" "));

			Table table = new Table(UnitValue.CreatePercentArray(headers.Length)).UseAllAvailableWidth();
			table.SetWidth(UnitValue.CreatePercentValue(100));
			table.SetFont(font);
			table.SetBorder(new SolidBorder(1f));

			foreach (var header in headers)
			{
				table.AddHeaderCell(new Cell().Add(new Paragraph(header)));
			}

			PropertyInfo[] properties = typeof(T).GetProperties();

			foreach (var item in data)
			{
				foreach (var prop in properties)
				{
					table.AddCell(new Cell().Add(new Paragraph(prop.GetValue(item)?.ToString() ?? "")));
				}
			}

			doc.Add(table);
			doc.Close();

			MessageBox.Show("PDF-звіт збережено успішно.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
		}

	}
}
