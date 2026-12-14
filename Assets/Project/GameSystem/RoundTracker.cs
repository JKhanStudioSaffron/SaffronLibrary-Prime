/// <summary>
/// Purpose:
/// Tracks Saffron Prime's round, the Game's source of truth for whether a round is running and how long is left.
///
/// Responsibilities:
/// - Hold whether a round is running, and the time left in it.
/// - Count the time down each second, and say when the round is over.
///
/// Usage:
/// - Created and owned by SaffronPrimeGameManager, which calls it and acts on what it says.
/// - Plain C# class with no messaging, so it never sends messages or calls other trackers.
/// </summary>
public class RoundTracker
{
}