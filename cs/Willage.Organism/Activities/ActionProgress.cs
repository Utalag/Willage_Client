namespace Willage.Organism.Activities;

/// <summary>Postup prováděné akce (pole <c>Progress</c> z docs M06).</summary>
/// <param name="ActivityId">Id prováděné činnosti.</param>
/// <param name="ElapsedTicks">Kolik tiků akce běží.</param>
/// <param name="Arrived">Je jedinec na místě cíle (nebo u cíle bez polohy)?</param>
/// <param name="Progress01">Postup 0–1; u akce bez plánovaného konce 1 až po příchodu na místo.</param>
public readonly record struct ActionProgress(string ActivityId, long ElapsedTicks, bool Arrived, double Progress01);
