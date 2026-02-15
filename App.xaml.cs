
using Clinic.DBModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Application = System.Windows.Application;

namespace Clinic
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {	}

	public class ActionLog
	{
		// Оголошення методу для додавання логів
		public static void AddLog(int? employeeId, string actionType, string description)
		{
			// Створення нового екземпляра логу
			var log = new UserActionLog
			{
				UserId = employeeId,
				ActionType = actionType,
				Description = description,
				ActionDateTime = DateTime.Now
			};

			// Додавання логу до бази даних
			using (var context = new ClinicContext())
			{
				context.UserActionLogs.Add(log);
				context.SaveChanges();
			}
		}
	}
}
