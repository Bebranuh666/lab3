using System;
using System.Diagnostics;

namespace LabThree
{
	class Program
	{
		static Random rnd = new Random();

		static void Main(string[] args)
		{
			bool running = true;

			while (running)
			{
				Console.Clear();
				Console.WriteLine("=меню=");
				Console.WriteLine();
				Console.WriteLine("1) отгадай ответ");
				Console.WriteLine("2) об авторе");
				Console.WriteLine("3) сортировка массива");
				Console.WriteLine("4) выход");
				Console.Write("\nвыберите пункт меню: ");

				switch (Console.ReadLine())
				{
					case "1":
						PlayGame();
						break;
					case "2":
						ShowAuthor();
						break;
					case "3":
						SortArrays();
						break;
					case "4":
						running = !ExitQuery();
						break;
					default:
						Console.WriteLine("такого пункта нет... попробуйте '1', '2', '3' или '4'");
						Console.ReadKey();
						break;
				}
			}
		}

		static void PlayGame()
		{
			double a = ReadDouble("введите значение a: ");

			while (Math.Abs(Math.Cos(2 * a)) < 0.0001)
			{
				Console.WriteLine("при данном значении 'a' тангенса 2a нет)) повторите ввод");
				a = ReadDouble("введите значение a: ");
			}

			double result = Math.Round(CalculateFunction(a, Math.E), 2);

			if (!GuessGame(result))
			{
				Console.WriteLine("смерть в нищете.");
				Console.WriteLine($"ответ: {result}");
			}

			Console.WriteLine("нажмите любую клавишу");
			Console.ReadKey();
		}

		static void ShowAuthor()
		{
			Console.Clear();
			Console.WriteLine("=об авторе=");
			Console.WriteLine();
			Console.WriteLine("фио: Шештанов Святослав Александрович");
			Console.WriteLine("группа: 6104-090301d");
			Console.WriteLine();
			Console.WriteLine("нажмите любую клавишу");
			Console.ReadKey();
		}

		static void SortArrays()
		{
			Console.Clear();
			Console.WriteLine("=сортировка массива=");

			int n = ReadArrayLength();
			int[] original = CreateRandomArray(n);

			int[] forBubble = CloneArray(original);
			int[] forSelection = CloneArray(original);

			Console.WriteLine("\nмассив до сортировки:");
			PrintArray(original);

			Stopwatch sw = Stopwatch.StartNew();
			forBubble = BubbleSort(forBubble);
			sw.Stop();
			double bubbleTime = sw.Elapsed.TotalMilliseconds;

			sw.Restart();
			forSelection = SelectionSort(forSelection);
			sw.Stop();
			double selectionTime = sw.Elapsed.TotalMilliseconds;

			Console.WriteLine("\nпосле сортировки пузырьком:");
			PrintArray(forBubble);
			Console.WriteLine("\nпосле сортировки выбором:");
			PrintArray(forSelection);

			Console.WriteLine($"\nвремя пузырьком: {bubbleTime:F4} мс");
			Console.WriteLine($"время выбором:   {selectionTime:F4} мс");

			if (bubbleTime < selectionTime)
				Console.WriteLine("быстрее сортировка пузырьком");
			else if (selectionTime < bubbleTime)
				Console.WriteLine("быстрее сортировка выбором");
			else
				Console.WriteLine("время одинаковое");

			Console.WriteLine("\nнажмите любую клавишу");
			Console.ReadKey();
		}

		static bool ExitQuery()
		{
			while (true)
			{
				Console.Write("выходишь? (д/н): ");
				string answer = Console.ReadLine()?.ToLower();

				if (answer == "д") return true;
				if (answer == "н") return false;

				Console.WriteLine("неверный символ, пожалуйста 'д' или 'н'");
			}
		}

		static double ReadDouble(string prompt)
		{
			double value;
			Console.Write(prompt);
			while (!double.TryParse(Console.ReadLine(), out value))
			{
				Console.Write("введите число...\n" + prompt);
			}
			return value;
		}

		static int ReadInt(string prompt)
		{
			int value;
			Console.Write(prompt);
			while (!int.TryParse(Console.ReadLine(), out value))
			{
				Console.Write("введите целое число...\n" + prompt);
			}
			return value;
		}

		static int ReadArrayLength()
		{
			int n = ReadInt("введите размер массива n: ");
			while (n <= 0)
			{
				Console.WriteLine("размер массива должен быть больше 0");
				n = ReadInt("введите размер массива n: ");
			}
			return n;
		}

		static double CalculateFunction(double a, double b)
		{
			return (Math.Sin(a) + Math.Tan(2 * a)) / Math.Sqrt(Math.Log(Math.Pow(b, 2), 3));
		}

		static bool GuessGame(double correctAnswer)
		{
			for (int attempts = 3; attempts > 0; attempts--)
			{
				Console.WriteLine($"попыток осталось: {attempts}");
				double userAnswer = Math.Round(ReadDouble("предполагайте. (округление до 2 знаков): "), 2);

				if (Math.Abs(userAnswer - correctAnswer) < 0.001)
				{
					Console.WriteLine("ура. победа.");
					return true;
				}
				Console.WriteLine("неа.");
			}
			return false;
		}

		static int[] CreateRandomArray(int length)
		{
			int[] array = new int[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = rnd.Next(-100, 101);
			}
			return array;
		}

		static int[] CloneArray(int[] source)
		{
			return (int[])source.Clone();
		}

		static void PrintArray(int[] array)
		{
			if (array.Length > 10)
				Console.WriteLine("массивы не могут быть выведены на экран, так как длина массива больше 10");
			else
				Console.WriteLine(string.Join(" ", array));
		}

		static int[] BubbleSort(int[] array)
		{
			for (int i = 0; i < array.Length - 1; i++)
			{
				bool flag = false;
				
				for (int j = 0; j < array.Length - 1 - i; j++)
				{
					if (array[j] > array[j + 1])
					{
						int temp = array[j];
						array[j] = array[j + 1];
						array[j + 1] = temp;
						flag = true;
					}
				}

				if (!flag)
					break;

			}
			return array;
		}

		static int[] SelectionSort(int[] array)
		{
			for (int i = 0; i < array.Length - 1; i++)
			{
				int minIndex = i;
				for (int j = i + 1; j < array.Length; j++)
				{
					if (array[j] < array[minIndex])
						minIndex = j;
				}

				int temp = array[i];
				array[i] = array[minIndex];
				array[minIndex] = temp;
			}
			return array;
		}
	}
}