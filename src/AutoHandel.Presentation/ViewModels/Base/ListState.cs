namespace AutoHandel.Presentation.ViewModels.Base;

/// <summary>The five states of every list screen (documentation chapter 21, "Stany każdego ekranu").</summary>
public enum ListState
{
    /// <summary>A query is running and nothing has been shown yet.</summary>
    Loading,

    /// <summary>At least one row is shown.</summary>
    Data,

    /// <summary>The table has no rows at all (no search, no filter).</summary>
    Empty,

    /// <summary>Rows exist, but none matches the search or the filters; the screen offers "Wyczyść filtry".</summary>
    NoResults,

    /// <summary>The query failed; the screen offers "Spróbuj ponownie".</summary>
    Error,
}
