using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Messages;
using SaffronLibrary.Prime.Systems.Events;

/// <summary>
/// Purpose:
/// Builds and sends Saffron Prime's Game events, announcing what happened in the Game system.
///
/// Responsibilities:
/// - Take the event's verb and subject when the builder is created, adding the subject as a param.
/// - Create the Game event for that verb when the message is built.
///
/// Usage:
/// - Start with Create, add any params, then call BuildMessage() and Send().
///   <code>
///   GameEventMessageBuilder.Create(GameEventVerb.Changed, GameSubjects.Score)
///       .AddParam(GameKeys.Score, score)
///       .BuildMessage()
///       .Send();
///   </code>
/// </summary>
public sealed class GameEventMessageBuilder : MessageBuilder<GameEventMessageBuilder>
{
    /// <summary>
    /// Game events are always raised on the Game Domain.
    /// </summary>
    protected override Domain TargetDomain => Domain.Game;

    /// <summary>
    /// Creates a builder for a Game event with the given verb, and adds the subject as a param.
    /// </summary>
    /// <param name="verb">What happened in the Game system.</param>
    /// <param name="subject">What the event is about.</param>
    private GameEventMessageBuilder(GameEventVerb verb, GameSubjects subject) : base((int)verb) =>
        AddParam(GameKeys.Subject, subject);

    /// <summary>
    /// Starts a new Game event with the given verb and subject.
    /// </summary>
    /// <param name="verb">What happened in the Game system.</param>
    /// <param name="subject">What the event is about.</param>
    public static GameEventMessageBuilder Create(GameEventVerb verb, GameSubjects subject) =>
        new(verb, subject);

    /// <summary>
    /// Creates the Game event for the given verb, raised on the Game Domain.
    /// </summary>
    /// <param name="verb">The event's verb, as given when the builder was created.</param>
    protected override Message CreateMessage(int verb) =>
        new Event(TargetDomain, verb);
}