using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Messages;
using SaffronLibrary.Prime.Systems.Events;

public sealed class GameEventMessageBuilder : MessageBuilder<GameEventMessageBuilder>
{
    protected override Domain TargetDomain => Domain.Game;

    private GameEventMessageBuilder(GameEventVerb verb, GameSubjects subject) : base((int)verb) =>
        AddParam(GameKeys.Subject, subject);

    public static GameEventMessageBuilder Create(GameEventVerb verb, GameSubjects subject) =>
        new(verb, subject);

    protected override Message CreateMessage(int verb) =>
        new Event(TargetDomain, verb);
}