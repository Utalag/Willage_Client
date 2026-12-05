namespace Willage.Sim.Jadro;

/// <summary>
/// Jeden simulační tik. <c>Poradi</c> je pořadové číslo (první tik má 1), <c>HerniSekundy</c> herní čas PO tiku,
/// <c>HerniKrok</c> o kolik herních sekund tik posunul, <c>RealnyKrok</c> nominální reálná délka tiku (1 / frekvence).
/// </summary>
public readonly record struct Tick(long Poradi, double HerniSekundy, double HerniKrok, double RealnyKrok);
