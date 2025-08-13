using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleAppLinq01
{

	class Subject
	{
		public int Code { get; set; }
		public string Name { get; set; }
	}

	class Student
	{
		public int ID { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public Subject[] subjects { get; set; }
	}

	internal class Program
    {
        static void Main(string[] args)
        {
			#region 1
			//List<int> numbers = new List<int>() { 2, 4, 6, 7, 1, 4, 2, 9, 1 };

			//	var uniqueSortedNumbers = numbers.Distinct().OrderBy(n => n).ToList();

			//Console.WriteLine("Query1 Result:");
			//foreach (var num in uniqueSortedNumbers)
			//{
			//	Console.WriteLine(num);
			//}

			//Console.WriteLine("\nPress any key to continue...");
			//Console.ReadKey();

			//	Console.WriteLine("\nQuery2 Result:");
			//foreach (var num in uniqueSortedNumbers)
			//{
			//	Console.WriteLine($"Number = {num}, Multiply = {num * num}");
			//}

			//Console.WriteLine("\nPress any key to continue...");
			#endregion

			#region 2
			string[] names = { "Tom", "Dick", "Harry", "MARY", "Jay" };



			var query1 = from name in names
						 where name.Length == 3
						 select name;

			Console.WriteLine("Query1 Result:");
			foreach (var name in query1)
			{
				Console.WriteLine(name);
			}
			Console.WriteLine("\nPress any key to continue...");
			Console.ReadKey();



			var query2 = names
				.Where(n => n.ToLower().Contains("a"))
				.OrderBy(n => n.Length);

			Console.WriteLine("\nQuery2 Result:");
			foreach (var name in query2)
			{
				Console.WriteLine(name);
			}
			Console.WriteLine("\nPress any key to continue...");
			Console.ReadKey();



			var query3 = (from name in names
						  select name).Take(2);

			Console.WriteLine("\nQuery3 Result:");
			foreach (var name in query3)
			{
				Console.WriteLine(name);
			}
			Console.WriteLine("\nPress any key to continue...");
			#endregion

			#region 3
			//List<Student> students = new List<Student>()
			//{
			//	new Student()
			//	{
			//		ID = 1, FirstName = "Ali", LastName = "Mohammed",
			//		subjects = new Subject[]
			//		{
			//			new Subject(){ Code=22, Name="EF"},
			//			new Subject(){ Code=33, Name="UML"},
			//			new Subject(){ Code=34, Name="XML"},
			//			new Subject(){ Code=25, Name="JS"}
			//		}
			//	},
			//	new Student()
			//	{
			//		ID = 2, FirstName = "Mona", LastName = "Gala",
			//		subjects = new Subject[]
			//		{
			//			new Subject(){ Code=34, Name="XML"},
			//			new Subject(){ Code=25, Name="JS"}
			//		}
			//	},
			//	new Student()
			//	{
			//		ID = 3, FirstName = "Yara", LastName = "Yousf",
			//		subjects = new Subject[]
			//		{
			//			new Subject(){ Code=22, Name="EF"},
			//			new Subject(){ Code=25, Name="JS"}
			//		}
			//	},
			//	new Student()
			//	{
			//		ID = 4, FirstName = "Ali", LastName = "Ali",
			//		subjects = new Subject[]
			//		{
			//			new Subject(){ Code=33, Name="UML"}
			//		}
			//	}
			//};

 

			//var query1 = students.Select(s => new
			//{
			//	FullName = s.FirstName + " " + s.LastName,
			//	NoOfSubjects = s.subjects.Length
			//});

			//Console.WriteLine("Query1 Result:");
			//foreach (var item in query1)
			//{
			//	Console.WriteLine($"FullName = {item.FullName}, NoOfSubjects = {item.NoOfSubjects}");
			//}

			//Console.WriteLine("\nPress any key to continue...");
			//Console.ReadKey();

 
			
			//var query2 = students
			//	.OrderByDescending(s => s.FirstName)
			//	.ThenBy(s => s.LastName)
			//	.Select(s => new { s.FirstName, s.LastName });

			//Console.WriteLine("\nQuery2 Result:");
			//foreach (var item in query2)
			//{
			//	Console.WriteLine($"{item.FirstName} {item.LastName}");
			//}

			//Console.WriteLine("\nPress any key to continue...");
			//Console.ReadKey();

 
			
			//var query3 = students
			//	.SelectMany(s => s.subjects, (student, subject) => new
			//	{
			//		student.FirstName,
			//		student.LastName,
			//		SubjectName = subject.Name
			//	});

			//Console.WriteLine("\nQuery3 Result:");
			//foreach (var item in query3)
			//{
			//	Console.WriteLine($"{item.FirstName} {item.LastName} - {item.SubjectName}");
			//}

			//Console.WriteLine("\nPress any key to continue...");
			//Console.ReadKey();
			#endregion
		}
    }
}
