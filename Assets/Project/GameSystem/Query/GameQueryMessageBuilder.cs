using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Queries;
using SaffronLibrary.Prime.Systems.Messages.Queries;

/// <summary>
/// Purpose:
/// Builds and asks Game queries, returning the Game system's answer directly.
///
/// Responsibilities:
/// - Take the query's verb and subject when the builder is created, adding the subject as a param.
/// - Create the Game query when the message is built, through the base QueryMessageBuilder.
///
/// Usage:
/// - Start with Create, add any params, then call BuildMessage() and AskFor with the key the answer comes under.
///   <code>
///   var score = GameQueryMessageBuilder.Create(QueryVerb.Get, GameSubjects.Score)
///       .BuildMessage()
///       .AskFor(GameKeys.Score);
///   </code>
/// - Queries are only asked, never sent, so Send() is not used.
/// </summary>
public sealed class GameQueryMessageBuilder : QueryMessageBuilder<GameQueryMessageBuilder>
{
    /// <summary>
    /// Game queries are always addressed to the Game Domain.
    /// </summary>
    protected override Domain TargetDomain => Domain.Game;

    /// <summary>
    /// Creates a builder for a Game query with the given verb, and adds the subject as a param.
    /// </summary>
    /// <param name="verb">What the query asks for.</param>
    /// <param name="subject">What the query is about.</param>
    private GameQueryMessageBuilder(QueryVerb verb, GameSubjects subject) : base(verb) =>
        AddParam(GameKeys.Subject, subject);

    /// <summary>
    /// Starts a new Game query with the given verb and subject.
    /// </summary>
    /// <param name="verb">What the query asks for.</param>
    /// <param name="subject">What the query is about.</param>
    public static GameQueryMessageBuilder Create(QueryVerb verb, GameSubjects subject) =>
        new(verb, subject);
}