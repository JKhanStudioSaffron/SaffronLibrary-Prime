using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Messages;
using SaffronLibrary.Prime.Systems.Commands;

public sealed class GameCommandMessageBuilder : MessageBuilder<GameCommandMessageBuilder>
{
    protected override Domain TargetDomain => Domain.Game;

    private GameCommandMessageBuilder(GameCommandVerb verb, GameSubjects subject) : base((int)verb) =>
        AddParam(GameKeys.Subject, subject);

    public static GameCommandMessageBuilder Create(GameCommandVerb verb, GameSubjects subject) =>
        new(verb, subject);

    protected override Message CreateMessage(int verb) =>
        Command.Create(TargetDomain, verb);
}