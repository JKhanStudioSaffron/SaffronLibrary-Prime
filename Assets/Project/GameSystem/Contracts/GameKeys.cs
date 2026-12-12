using SaffronLibrary.Prime.Systems.Param.Interfaces;

public static class GameKeys
{
    public static readonly ParamKey<GameSubjects> Subject = 
        new(GameKeyNames.GameSubject);

    public static readonly ParamKey<int> Score = 
        new(GameKeyNames.Score);
}