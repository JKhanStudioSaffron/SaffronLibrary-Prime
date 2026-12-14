/// <summary>
/// Saffron Prime project's UI constants.
/// </summary>
public static class SaffronPrimeUIConstants
{
    /// <summary>
    /// The registration key of each UI component.
    /// </summary>
    public static class RegistrationKey
    {
        public const string ScorePanel = "ScorePanel";
        public const string TimerPanel = "TimerPanel";
        public const string ResultsPanel = "ResultsPanel";
    }

    /// <summary>
    /// Tags carried by UI Clicked events, so listeners can tell what was tapped.
    /// </summary>
    public static class Tag
    {
        public const string Target = "Target";
        public const string Background = "Background";
    }
}