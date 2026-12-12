using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Messages;
using SaffronLibrary.Prime.Systems.Commands;

/// <summary>
/// Purpose:
/// Builds and sends Saffron Prime's Game commands, telling the Game system to do something.
///
/// Responsibilities:
/// - Take the command's verb and subject when the builder is created, adding the subject as a param.
/// - Create the Game command for that verb when the message is built.
///
/// Usage:
/// - Start with Create, add any params, then call BuildMessage() and Send().
///   <code>
///   GameCommandMessageBuilder.Create(GameCommandVerb.Restart, GameSubjects.Round)
///       .BuildMessage()
///       .Send();
///   </code>
/// </summary>
public sealed class GameCommandMessageBuilder : MessageBuilder<GameCommandMessageBuilder>
{
    /// <summary>
    /// Game commands are always addressed to the Game Domain.
    /// </summary>
    protected override Domain TargetDomain => Domain.Game;

    /// <summary>
    /// Creates a builder for a Game command with the given verb, and adds the subject as a param.
    /// </summary>
    /// <param name="verb">What the Game system should do.</param>
    /// <param name="subject">What the command is about.</param>
    private GameCommandMessageBuilder(GameCommandVerb verb, GameSubjects subject) : base((int)verb) =>
        AddParam(GameKeys.Subject, subject);

    /// <summary>
    /// Starts a new Game command with the given verb and subject.
    /// </summary>
    /// <param name="verb">What the Game system should do.</param>
    /// <param name="subject">What the command is about.</param>
    public static GameCommandMessageBuilder Create(GameCommandVerb verb, GameSubjects subject) =>
        new(verb, subject);

    /// <summary>
    /// Creates the Game command for the given verb, addressed to the Game Domain.
    /// </summary>
    /// <param name="verb">The command's verb, as given when the builder was created.</param>
    protected override Message CreateMessage(int verb) =>
        Command.Create(TargetDomain, verb);
}