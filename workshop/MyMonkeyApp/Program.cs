
using MyMonkeyApp.Helpers;
using MyMonkeyApp.Models;

namespace MyMonkeyApp;

internal class Program
{
	private static readonly List<string> asciiArt = new()
	{
		@"  (\__/)",
		@"  (o.o)",
		@"  (> <)",
		@"  /\_/\  ((@))",
		@" (='.'=) (='.'=)",
		@" ('_') ('_') ('_')", // replaced problematic double quote art
		@"  //\  //\  //\",
		@"  (o.o) (o.o) (o.o)",
		@"  (\__/)",
		@"  (='.'=)",
		@"  ('_')"
	};

	private static void ShowRandomAsciiArt()
	{
		var rand = new Random();
		Console.WriteLine(asciiArt[rand.Next(asciiArt.Count)]);
	}

	public static async Task Main(string[] args)
	{
		while (true)
		{
			ShowRandomAsciiArt();
			Console.WriteLine("\nMonkey App Menu:");
			Console.WriteLine("1. List all monkeys");
			Console.WriteLine("2. Get details for a specific monkey by name");
			Console.WriteLine("3. Get a random monkey");
			Console.WriteLine("4. Exit app");
			Console.Write("Select an option (1-4): ");
			var input = Console.ReadLine();

			switch (input)
			{
				case "1":
					var monkeys = await MonkeyHelper.GetMonkeysAsync();
					Console.WriteLine("\nAvailable Monkeys:");
					Console.WriteLine("Name                | Location                | Population");
					Console.WriteLine("----------------------------------------------------------");
					foreach (var m in monkeys)
					{
						Console.WriteLine($"{m.Name,-20} | {m.Location,-22} | {m.Population,9}");
					}
					break;
				case "2":
					Console.Write("Enter monkey name: ");
					var name = Console.ReadLine();
					var monkey = await MonkeyHelper.GetMonkeyByNameAsync(name ?? "");
					if (monkey != null)
					{
						Console.WriteLine($"\nName: {monkey.Name}\nLocation: {monkey.Location}\nPopulation: {monkey.Population}\nDetails: {monkey.Details}\nImage: {monkey.Image}\nCoords: ({monkey.Latitude}, {monkey.Longitude})");
					}
					else
					{
						Console.WriteLine("Monkey not found.");
					}
					break;
				case "3":
					var randomMonkey = await MonkeyHelper.GetRandomMonkeyAsync();
					if (randomMonkey != null)
					{
						Console.WriteLine($"\nRandom Monkey: {randomMonkey.Name}\nLocation: {randomMonkey.Location}\nPopulation: {randomMonkey.Population}\nDetails: {randomMonkey.Details}\nImage: {randomMonkey.Image}\nCoords: ({randomMonkey.Latitude}, {randomMonkey.Longitude})");
						Console.WriteLine($"Random monkey accessed {MonkeyHelper.GetRandomMonkeyAccessCount()} times.");
					}
					else
					{
						Console.WriteLine("No monkeys available.");
					}
					break;
				case "4":
					Console.WriteLine("Goodbye!");
					return;
				default:
					Console.WriteLine("Invalid option. Please try again.");
					break;
			}
			Console.WriteLine();
		}
	}
}
