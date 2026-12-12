using Willage.Organism.Decision;
using Willage.Organism.Movement;

namespace Willage.Organism.Activities;

/// <summary>
/// Veřejné rozhraní modulu <c>cinnosti</c> (M06): provádění zvoleného záměru
/// krok za krokem podle workflow X8. Rozhodování vybírá záměr, činnosti ho
/// provádějí včetně pohybu k cíli a účinků na potřeby a po dokončení nebo
/// selhání vracejí řízení M06 přes NotifyEvent (řez 3, rozhodnutí Jana
/// 12. 12. 2026); CompleteIntent a CancelIntent provádění nevolá.
/// </summary>
public interface IActivities : IOrganismModule
{
    /// <summary>Rozhodování téhož jedince (povinná závislost rozhodovani).</summary>
    IDecision Decision { get; }

    /// <summary>
    /// M06.OP.StepActivity: jeden krok provádění běžícího záměru do tiku
    /// <paramref name="tick"/>. Uvnitř nahlásí druh činnosti potřebám, nastaví
    /// cíl a režim pohybu a zavolá krok pohybu právě jednou; volající krok
    /// pohybu pro tutéž entitu a tik zvlášť nevolá. Bez konfigurace provádění
    /// nebo bez záměru vrací None bez pohybu, účinku a zápisu. Opakovaný krok
    /// v témže tiku pro týž záměr vrací stejný výsledek bez dalšího účinku;
    /// záměr nově zvolený v témže tiku po dokončení předchozího se v témže
    /// tiku neprovádí. Při mezeře více tiků účinek i pohyb doženou všechny
    /// chybějící tiky. Neznámá nebo neprováděná činnost znamená Failed přes
    /// NotifyEvent(WorkflowFailed).
    /// </summary>
    /// <param name="tick">Aktuální tik; nesmí běžet zpět.</param>
    /// <param name="terrain">Terén pro krok pohybu.</param>
    ActivityStepResult StepActivity(long tick, ITerrainSurface terrain);

    /// <summary>
    /// M06.OP.GetProgress: postup běžící činnosti, nebo null bez záměru
    /// a při vypnutém provádění. Postup není součástí logu ani hashe.
    /// </summary>
    /// <param name="tick">Aktuální tik.</param>
    ActivityProgress? GetProgress(long tick);

    /// <summary>Uloží stav provádění (klíče z M06.S2 a vnitřní účetnictví kroku).</summary>
    ActivitiesState ExportState();

    /// <summary>
    /// Obnoví stav provádění uložený přes <see cref="ExportState"/>. Neplatný
    /// stav (záporné tiky, pořadové číslo záměru z budoucnosti) odmítne
    /// výjimkou, ne tiše opraví.
    /// </summary>
    /// <param name="state">Uložený stav.</param>
    void ImportState(in ActivitiesState state);
}
