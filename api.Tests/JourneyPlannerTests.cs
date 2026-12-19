using api.Journeys;
using Xunit;

namespace api.Tests;

public class JourneyPlannerTests
{
    private static readonly string[] Codes = { "MAR", "NAT", "IGA", "ALA", "MIL" };

    private static List<LineStop> Stops() => new()
    {
        new("MAR", "Marina", 1, 4),
        new("NAT", "National Theatre", 2, 3),
        new("IGA", "Iganmu", 3, 5),
        new("ALA", "Alaba", 4, 6),
        new("MIL", "Mile 2", 5, null)
    };

    private static JourneyPlan Plan(string from, string to, List<LineStop>? stops = null) =>
        JourneyPlanner.Plan("Blue Line", "#0057B8", stops ?? Stops(), from, to);

    public static IEnumerable<object[]> AllPairs()
    {
        foreach (var a in Codes)
            foreach (var b in Codes)
                if (a != b)
                    yield return new object[] { a, b };
    }

    [Fact]
    public void Forward_journey_lists_stops_in_order_and_heads_to_the_last_station()
    {
        var plan = Plan("MAR", "ALA");

        Assert.Equal(new[] { "MAR", "NAT", "IGA", "ALA" }, plan.Stops.Select(s => s.Code));
        Assert.Equal(3, plan.StopCount);
        Assert.Equal("towards Mile 2", plan.Direction);
    }

    [Fact]
    public void Reverse_journey_reverses_the_stops_and_heads_to_the_first_station()
    {
        var plan = Plan("ALA", "MAR");

        Assert.Equal(new[] { "ALA", "IGA", "NAT", "MAR" }, plan.Stops.Select(s => s.Code));
        Assert.Equal("towards Marina", plan.Direction);
    }

    [Fact]
    public void Forward_minutes_are_summed()
    {
        Assert.Equal(12, Plan("MAR", "ALA").TotalMinutes);
    }

    [Fact]
    public void Reverse_minutes_use_the_same_segment_figures()
    {
        Assert.Equal(12, Plan("ALA", "MAR").TotalMinutes);
    }

    [Fact]
    public void Missing_segment_time_makes_the_total_unknown_not_estimated()
    {
        var stops = Stops();
        stops[1] = stops[1] with { MinutesToNext = null };

        Assert.Null(Plan("MAR", "ALA", stops).TotalMinutes);
    }

    [Fact]
    public void Unknown_terminal_value_is_not_needed_when_ending_at_the_terminal()
    {
        Assert.Equal(18, Plan("MAR", "MIL").TotalMinutes);
    }

    [Fact]
    public void Legs_are_enter_ride_exit_in_order()
    {
        var plan = Plan("MAR", "ALA");

        Assert.Equal(new[] { LegKind.EnterStation, LegKind.Ride, LegKind.ExitStation }, plan.Legs.Select(l => l.Kind));
        Assert.Equal(new[] { 1, 2, 3 }, plan.Legs.Select(l => l.Order));
        Assert.Equal("MAR", plan.Legs[0].StationCode);
        Assert.Equal("ALA", plan.Legs[1].ToStationCode);
        Assert.Equal(3, plan.Legs[1].StopCount);
        Assert.Equal(12, plan.Legs[1].Minutes);
        Assert.Equal("ALA", plan.Legs[2].StationCode);
    }

    [Fact]
    public void Adjacent_stations_have_one_stop()
    {
        var plan = Plan("NAT", "IGA");

        Assert.Equal(1, plan.StopCount);
        Assert.Equal(2, plan.Stops.Count);
        Assert.Equal(3, plan.TotalMinutes);
    }

    [Fact]
    public void Codes_are_case_insensitive()
    {
        var plan = Plan("mar", " ala ");

        Assert.Equal("MAR", plan.From.Code);
        Assert.Equal("ALA", plan.To.Code);
    }

    [Fact]
    public void Unordered_input_is_sorted_by_sequence()
    {
        var shuffled = Stops();
        shuffled.Reverse();

        Assert.Equal(new[] { "MAR", "NAT", "IGA" }, Plan("MAR", "IGA", shuffled).Stops.Select(s => s.Code));
    }

    [Fact]
    public void Same_station_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => Plan("MAR", "MAR"));
    }

    [Fact]
    public void Unknown_code_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => Plan("MAR", "XXX"));
        Assert.Throws<ArgumentException>(() => Plan("XXX", "MAR"));
    }

    [Theory]
    [MemberData(nameof(AllPairs))]
    public void Every_pair_of_stations_has_a_valid_journey(string from, string to)
    {
        var plan = Plan(from, to);

        Assert.Equal(from, plan.From.Code);
        Assert.Equal(to, plan.To.Code);
        Assert.Equal(from, plan.Stops[0].Code);
        Assert.Equal(to, plan.Stops[^1].Code);
        Assert.Equal(Math.Abs(Array.IndexOf(Codes, from) - Array.IndexOf(Codes, to)), plan.StopCount);
        Assert.Equal(3, plan.Legs.Count);
    }
}
