using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdatbazisKapcsolat
{
	internal class Rendeles
	{
		private int id;
		private Pizza pizza;
		private int db;
		private Cim cim;
		private TimeSpan szallitas;

		public Rendeles(int id, Pizza pizza, int db, Cim cim, TimeSpan szallitas)
		{
			this.id = id;
			this.pizza = pizza;
			this.db = db;
			this.cim = cim;
			this.szallitas = szallitas;
		}

		public int Id { get => id; }
		public int Db { get => db; set => db = value; }
		public TimeSpan Szallitas { get => szallitas; set => szallitas = value; }
		internal Pizza Pizza { get => pizza; set => pizza = value; }
		internal Cim Cim { get => cim; set => cim = value; }

		public override string ToString()
		{
			return $"Rendelés:\n\t{this.db}db: {this.pizza}\n\t{this.cim}\n\t{this.szallitas.Hours}:{this.szallitas.Minutes.ToString("00")}";
		}
	}
}
