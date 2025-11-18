using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
namespace Samenspelen
{
	internal class Program
	{
		public static int diddymangoblud = 420;
		public static int[] mango = new int[] { 21, 41, 67 };
		public static int i;
		static void Main(string[] args)
		
		{
			didel();
			Console.WriteLine("idk");
		}
		public static void didel()
		{
			int counter = 0;
			int did = 0;
			while (counter != diddymangoblud + 1)
			{
				foreach (int y in mango)
				{
					if (y == counter)
					{ Console.WriteLine($"Bud ts number is so TUFF!!!!! ({counter})"); counter++; }
				}
				Console.WriteLine(counter + "." + diddymangoblud);
				counter++;
			}
		}
	}
}