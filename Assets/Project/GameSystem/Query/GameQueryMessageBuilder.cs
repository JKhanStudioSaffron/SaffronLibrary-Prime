using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Queries;
using SaffronLibrary.Prime.Systems.Messages.Queries;

public sealed class GameQueryMessageBuilder : QueryMessageBuilder<GameQueryMessageBuilder>
{
    protected override Domain TargetDomain => Domain.Game;

    private GameQueryMessageBuilder(QueryVerb verb, GameSubjects subject) : base(verb) =>
        AddParam(GameKeys.Subject, subject);

    public static GameQueryMessageBuilder Create(QueryVerb verb, GameSubjects subject) =>
        new(verb, subject);
}