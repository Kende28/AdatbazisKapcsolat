using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdatbazisKapcsolat
{
	internal class Adatbazis
	{
		List<Rendeles> lista;
		string connectionString;
		Dictionary<int, Pizza> pizzak = new Dictionary<int, Pizza>();
		Dictionary<int, Cim> cimek = new Dictionary<int, Cim>();

		public Adatbazis()
		{
			lista = new List<Rendeles>();
			connectionString = "server=localhost;database=pizzafutár;user=root;password='';";
			FeltoltPizza();
			FeltoltCim();
			FeltoltRendeles();
			F03();
			F04();
			F05();
		}

		public void FeltoltPizza()
		{

			try
			{
				using (MySqlConnection connection = new MySqlConnection(connectionString))
				{
					connection.Open();
					Console.WriteLine("Sikeres kapcsolat!");
					string query = "SELECT * FROM pizza;";
					using (MySqlCommand cmd = new MySqlCommand(query, connection))
					{
						using (MySqlDataReader reader = cmd.ExecuteReader())
						{
							while (reader.Read())
							{
								Pizza p = new Pizza(
									reader.GetInt32("id"),
									reader.GetString("nev"),
									reader.GetInt32("meret"),
									reader.GetInt32("ar")
									);

								pizzak[reader.GetInt32("id")] = p;
							}
						}
					}
				}
			}

			catch (Exception e)
			{
				Environment.Exit(1);
			}
		}

		public void FeltoltCim()
		{

			try
			{
				using (MySqlConnection connection = new MySqlConnection(connectionString))
				{
					connection.Open();
					Console.WriteLine("Sikeres kapcsolat!");
					string query = "SELECT * FROM cim;";
					using (MySqlCommand cmd = new MySqlCommand(query, connection))
					{
						using (MySqlDataReader reader = cmd.ExecuteReader())
						{
							while (reader.Read())
							{
								Cim c = new Cim(
									reader.GetInt32("id"),
									reader.GetString("nev"),
									reader.GetString("utca"),
									reader.GetString("hsz")
									);

								cimek[reader.GetInt32("id")] = c;
							}
						}
					}
				}
			}

			catch (Exception e)
			{
				Environment.Exit(1);
			}
		}

		public void FeltoltRendeles()
		{

			try
			{
				using (MySqlConnection connection = new MySqlConnection(connectionString))
				{
					connection.Open();
					Console.WriteLine("Sikeres kapcsolat!");
					string query = "SELECT * FROM rendeles;";
					using (MySqlCommand cmd = new MySqlCommand(query, connection))
					{
						using (MySqlDataReader reader = cmd.ExecuteReader())
						{
							while (reader.Read())
							{
								Rendeles r = new Rendeles(
									reader.GetInt32("id"),
									pizzak[reader.GetInt32("pizzaid")],
									reader.GetInt32("darab"),
									cimek[reader.GetInt32("cimid")],
									reader.GetTimeSpan("szallitas")
									);

								lista.Add(r);
							}
						}
					}
				}
			}

			catch (Exception e)
			{
				Environment.Exit(1);
			}
		}

		public void F03()
		{
			foreach (var item in pizzak)
			{
				if (item.Value.Ar < 1500)
				{
					Console.WriteLine(item.Value);
				}
			}

			Console.WriteLine("--------------------------------------------------------------------------------");

			var eredmeny = pizzak
				.Where(p => p.Value.Ar < 1500)
				.OrderByDescending(p => p.Value.Meret)
				.OrderBy(p => p.Value.Nev)
				.Select(p => new
				{
					Nev = p.Value.Nev,
					Meret = p.Value.Meret,
					Ar = p.Value.Ar,
				});
			foreach (var item in eredmeny)
			{
				Console.WriteLine($"{item.Nev} - {item.Meret} - {item.Ar}");
			}
		}

		public void F04()
		{
			Dictionary<Pizza, int> stat = new Dictionary<Pizza, int>();
			foreach (var item in lista)
			{
				Pizza kulcs = item.Pizza;
				if (!stat.ContainsKey(kulcs))
				{
					stat[kulcs] = 0;
				}
				stat[kulcs] += item.Db;
			}

			Pizza p = null;
			int db = 0;

			foreach (var item in stat)
			{
				if (db < item.Value)
				{
					db = item.Value;
					p = item.Key;
				}
			}

			Console.WriteLine($"A legtöbb pizzát az alábbiból sütötték: {p.Nev}, {p.Meret}, {db}");
		}

		public void F05()
		{
			Console.WriteLine("-----------------------------------");
			Dictionary<Pizza, int> stat = new Dictionary<Pizza, int>();
			foreach (var item in lista)
			{
				if (item.Szallitas.Hours >= 18 && item.Szallitas.Hours <= 19)
				{
					Pizza kulcs = item.Pizza;
					if (!stat.ContainsKey(kulcs))
					{
						stat[kulcs] = 0;
					}
					stat[kulcs] += item.Db;
				}
			}

			foreach (var item in stat)
			{
				Console.WriteLine($"{item.Key.Nev} - {item.Key.Meret} - {item.Value}");
			}


		}
	}
}
