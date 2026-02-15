
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clinic.DBModels;


namespace Clinic
{
    public static class IQueryableExtensions
	{
		public static IQueryable<Examination> OrderByProperty(this IQueryable<Examination> source, string propertyName, bool ascending)
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(Examination), "x");
			var property = System.Linq.Expressions.Expression.Property(parameter, propertyName);
			var lambda = System.Linq.Expressions.Expression.Lambda(property, parameter);

			string methodName = ascending ? "OrderBy" : "OrderByDescending";
			var methodCallExpression = System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
													   new Type[] { typeof(Examination), property.Type },
													   source.Expression, System.Linq.Expressions.Expression.Quote(lambda));

			return source.Provider.CreateQuery<Examination>(methodCallExpression);
		}
		public static IQueryable<Employee> OrderByProperty(this IQueryable<Employee> source, string propertyName, bool ascending)
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(Employee), "x");
			var property = System.Linq.Expressions.Expression.Property(parameter, propertyName);
			var lambda = System.Linq.Expressions.Expression.Lambda(property, parameter);

			string methodName = ascending ? "OrderBy" : "OrderByDescending";
			var methodCallExpression = System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
													   new Type[] { typeof(Employee), property.Type },
													   source.Expression, System.Linq.Expressions.Expression.Quote(lambda));

			return source.Provider.CreateQuery<Employee>(methodCallExpression);
		}
		public static IOrderedQueryable<Employee> ThenByProperty(this IOrderedQueryable<Employee> source, string propertyName, bool ascending)
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(Employee), "x");
			var property = System.Linq.Expressions.Expression.Property(parameter, propertyName);
			var lambda = System.Linq.Expressions.Expression.Lambda(property, parameter);

			string methodName = ascending ? "ThenBy" : "ThenByDescending";
			var methodCallExpression = System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
														   new Type[] { typeof(Employee), property.Type },
														   source.Expression, System.Linq.Expressions.Expression.Quote(lambda));

			return (IOrderedQueryable<Employee>)source.Provider.CreateQuery<Employee>(methodCallExpression);
		}
		public static IQueryable<Service> OrderByProperty(this IQueryable<Service> source, string propertyName, bool ascending)
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(Service), "x");
			var property = System.Linq.Expressions.Expression.Property(parameter, propertyName);
			var lambda = System.Linq.Expressions.Expression.Lambda(property, parameter);

			string methodName = ascending ? "OrderBy" : "OrderByDescending";
			var methodCallExpression = System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
													   new Type[] { typeof(Service), property.Type },
													   source.Expression, System.Linq.Expressions.Expression.Quote(lambda));

			return source.Provider.CreateQuery<Service>(methodCallExpression);

		}
		public static IQueryable<Patient> OrderByProperty(this IQueryable<Patient> source, string propertyName, bool ascending)
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(Patient), "x");
			var property = System.Linq.Expressions.Expression.Property(parameter, propertyName);
			var lambda = System.Linq.Expressions.Expression.Lambda(property, parameter);

			string methodName = ascending ? "OrderBy" : "OrderByDescending";
			var methodCallExpression = System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
													   new Type[] { typeof(Patient), property.Type },
													   source.Expression, System.Linq.Expressions.Expression.Quote(lambda));

			return source.Provider.CreateQuery<Patient>(methodCallExpression);
		}
		public static IQueryable<Appointment> OrderByProperty(this IQueryable<Appointment> source, string propertyName, bool ascending)
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(Appointment), "x");
			var property = System.Linq.Expressions.Expression.Property(parameter, propertyName);
			var lambda = System.Linq.Expressions.Expression.Lambda(property, parameter);

			string methodName = ascending ? "OrderBy" : "OrderByDescending";
			var methodCallExpression = System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
													   new Type[] { typeof(Appointment), property.Type },
													   source.Expression, System.Linq.Expressions.Expression.Quote(lambda));

			return source.Provider.CreateQuery<Appointment>(methodCallExpression);
		}
		public static IQueryable<FinancialAccounting> OrderByProperty(this IQueryable<FinancialAccounting> source, string propertyName, bool ascending)
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(FinancialAccounting), "x");
			var property = System.Linq.Expressions.Expression.Property(parameter, propertyName);
			var lambda = System.Linq.Expressions.Expression.Lambda(property, parameter);

			string methodName = ascending ? "OrderBy" : "OrderByDescending";
			var methodCallExpression = System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
													   new Type[] { typeof(FinancialAccounting), property.Type },
													   source.Expression, System.Linq.Expressions.Expression.Quote(lambda));

			return source.Provider.CreateQuery<FinancialAccounting>(methodCallExpression);
		}
		public static IQueryable<UserActionLog> OrderByProperty(this IQueryable<UserActionLog> source, string propertyName, bool ascending)
		{
			var parameter = System.Linq.Expressions.Expression.Parameter(typeof(UserActionLog), "x");
			var property = System.Linq.Expressions.Expression.Property(parameter, propertyName);
			var lambda = System.Linq.Expressions.Expression.Lambda(property, parameter);

			string methodName = ascending ? "OrderBy" : "OrderByDescending";
			var methodCallExpression = System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
													   new Type[] { typeof(UserActionLog), property.Type },
													   source.Expression, System.Linq.Expressions.Expression.Quote(lambda));

			return source.Provider.CreateQuery<UserActionLog>(methodCallExpression);
		}
	}
}
