namespace Willage.Organism.Psychology;

/// <summary>
/// Dopočítaný štítek nálady (docs M10, „MoodType“): <c>CurrentMood</c> se neukládá jako zdroj pravdy,
/// vychází z prahů nad štěstím a stresem (<see cref="MoodRules.GetMoodType"/>).
/// </summary>
public enum MoodType
{
    /// <summary>Neutrální.</summary>
    Neutral,
    /// <summary>Šťastný.</summary>
    Happy,
    /// <summary>Nadšený.</summary>
    Excited,
    /// <summary>Klidný.</summary>
    Calm,
    /// <summary>Napjatý.</summary>
    Tense,
    /// <summary>Ve stresu.</summary>
    Stressed,
    /// <summary>Smutný.</summary>
    Sad,
    /// <summary>Depresivní.</summary>
    Depressed,
    /// <summary>Apatický.</summary>
    Apathetic,
}
