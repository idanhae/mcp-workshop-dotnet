using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyMonkeyApp.Models;

namespace MyMonkeyApp.Helpers;

/// <summary>
/// Provides static helper methods for managing monkey data.
/// </summary>
public static class MonkeyHelper
{
    private static List<Monkey>? monkeys;
    private static int randomMonkeyAccessCount = 0;
    private static readonly object lockObj = new();

    /// <summary>
    /// Gets all monkeys asynchronously from the MCP server.
    /// </summary>
    public static async Task<List<Monkey>> GetMonkeysAsync()
    {
        if (monkeys == null)
        {
            monkeys = await FetchMonkeysFromServerAsync();
        }
        return monkeys;
    }

    /// <summary>
    /// Gets a random monkey from the collection and tracks access count.
    /// </summary>
    public static async Task<Monkey?> GetRandomMonkeyAsync()
    {
        var allMonkeys = await GetMonkeysAsync();
        if (allMonkeys.Count == 0) return null;
        lock (lockObj)
        {
            randomMonkeyAccessCount++;
        }
        var random = new Random();
        return allMonkeys[random.Next(allMonkeys.Count)];
    }

    /// <summary>
    /// Finds a monkey by name (case-insensitive).
    /// </summary>
    public static async Task<Monkey?> GetMonkeyByNameAsync(string name)
    {
        var allMonkeys = await GetMonkeysAsync();
        return allMonkeys.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets the number of times a random monkey has been accessed.
    /// </summary>
    public static int GetRandomMonkeyAccessCount()
    {
        lock (lockObj)
        {
            return randomMonkeyAccessCount;
        }
    }

    /// <summary>
    /// Fetches monkey data from the MCP server.
    /// </summary>
    private static async Task<List<Monkey>> FetchMonkeysFromServerAsync()
    {
        // TODO: Replace with actual MCP server call
        await Task.Delay(100); // Simulate async call
        return new List<Monkey>
        {
            new Monkey { Name = "Baboon", Location = "Africa & Asia", Details = "Baboons are African and Arabian Old World monkeys belonging to the genus Papio.", Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/baboon.jpg", Population = 10000, Latitude = -8.783195, Longitude = 34.508523 },
            new Monkey { Name = "Capuchin Monkey", Location = "Central & South America", Details = "Capuchin monkeys are New World monkeys of the subfamily Cebinae.", Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/capuchin.jpg", Population = 23000, Latitude = 12.769013, Longitude = -85.602364 },
            // ... Add other monkeys from MCP server ...
        };
    }
}
