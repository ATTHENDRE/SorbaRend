using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace FeladatSorbarend
{
	internal class Program
	{
		static Random rnd = new Random();

		static void Main()
		{
			int[] meretek = { 1000, 5000, 10000, 20000, 50000 };
			string file = "meresi_eredmenyek.csv";

			using (StreamWriter sw = new StreamWriter(file))
			{
				sw.WriteLine("Elemszám;Algoritmus;Struktúra;Átlag idő (ms)");

				foreach (int n in meretek)
				{
					Console.WriteLine($"\nMérés indítása {n} elemre...\n");

					int[] tomb = GeneralTomb(n);
					List<int> lista = tomb.ToList();

					Meres(sw, n, "Egyszerű cserés rendezés", tomb, lista, EgyszeruCseres);
					Meres(sw, n, "Buborékos rendezés", tomb, lista, Buborekos);
					Meres(sw, n, "Beszúrásos rendezés", tomb, lista, Beszurasos);
					Meres(sw, n, "Kiválasztásos rendezés", tomb, lista, Kivalasztasos);
					Meres(sw, n, "Gyorsrendezés", tomb, lista, QuickSortWrapper);
				}
			}

			Console.WriteLine("\nMérések elkészültek. Eredmények: meresi_eredmenyek.csv");
			Console.ReadKey();
		}

		static void Meres(StreamWriter sw, int n, string nev, int[] tomb, List<int> lista, Action<int[]> metodus)
		{

			double atlagTomb = AtlagIdo(() => metodus((int[])tomb.Clone()));
			sw.WriteLine($"{n};{nev};Tömb;{atlagTomb}");

			double atlagLista = AtlagIdo(() => metodus(lista.ToArray()));
			sw.WriteLine($"{n};{nev};Lista;{atlagLista}");

			Console.WriteLine($"{nev,-25} | Tömb: {atlagTomb,6} ms | Lista: {atlagLista,6} ms");
		}

		static double AtlagIdo(Action muvelet)
		{
			double ossz = 0;

			for (int i = 0; i < 5; i++)
			{
				Stopwatch sw = new Stopwatch();
				sw.Start();
				muvelet();
				sw.Stop();
				ossz += sw.ElapsedMilliseconds;
			}

			return Math.Round(ossz / 5.0, 2);
		}

		static int[] GeneralTomb(int n)
		{
			int[] tomb = new int[n];
			for (int i = 0; i < n; i++)
				tomb[i] = rnd.Next(1, 1_000_000);

			return tomb;
		}

		//Rendezések

		static void EgyszeruCseres(int[] t)
		{
			for (int i = 0; i < t.Length - 1; i++)
				for (int j = i + 1; j < t.Length; j++)
					if (t[i] > t[j])
						(t[i], t[j]) = (t[j], t[i]);
		}

		static void Buborekos(int[] t)
		{
			for (int i = t.Length - 1; i > 0; i--)
				for (int j = 0; j < i; j++)
					if (t[j] > t[j + 1])
						(t[j], t[j + 1]) = (t[j + 1], t[j]);
		}

		static void Beszurasos(int[] t)
		{
			for (int i = 1; i < t.Length; i++)
			{
				int kulcs = t[i];
				int j = i - 1;

				while (j >= 0 && t[j] > kulcs)
				{
					t[j + 1] = t[j];
					j--;
				}

				t[j + 1] = kulcs;
			}
		}

		static void Kivalasztasos(int[] t)
		{
			for (int i = 0; i < t.Length - 1; i++)
			{
				int min = i;
				for (int j = i + 1; j < t.Length; j++)
					if (t[j] < t[min])
						min = j;

				(t[i], t[min]) = (t[min], t[i]);
			}
		}

		static void QuickSortWrapper(int[] t)
		{
			QuickSort(t, 0, t.Length - 1);
		}

		static void QuickSort(int[] t, int bal, int jobb)
		{
			int i = bal, j = jobb;
			int pivot = t[(bal + jobb) / 2];

			while (i <= j)
			{
				while (t[i] < pivot) i++;
				while (t[j] > pivot) j--;

				if (i <= j)
				{
					(t[i], t[j]) = (t[j], t[i]);
					i++; j--;
				}
			}

			if (bal < j) QuickSort(t, bal, j);
			if (i < jobb) QuickSort(t, i, jobb);
		}
	}
}
