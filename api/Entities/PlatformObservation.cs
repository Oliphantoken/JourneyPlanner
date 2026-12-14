namespace api.Entities;

/// <summary>
/// A claim about a platform, such as its source and the date its gap and
/// step values were checked.
/// </summary>
public class PlatformObservation : Observation
{
    public int PlatformId { get; set; }
    public Platform Platform { get; set; } = null!;
}