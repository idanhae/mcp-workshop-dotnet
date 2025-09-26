namespace MyMonkeyApp.Models;

/// <summary>
/// Represents a monkey species with details.
/// </summary>
public class Monkey
{
    /// <summary>
    /// The name of the monkey species.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The location where the monkey is found.
    /// </summary>
    public string Location { get; set; }

    /// <summary>
    /// A description or details about the monkey.
    /// </summary>
    public string Details { get; set; }

    /// <summary>
    /// The URL of the monkey's image.
    /// </summary>
    public string Image { get; set; }

    /// <summary>
    /// The estimated population of the monkey species.
    /// </summary>
    public int Population { get; set; }

    /// <summary>
    /// The latitude of the monkey's habitat.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// The longitude of the monkey's habitat.
    /// </summary>
    public double Longitude { get; set; }
}
