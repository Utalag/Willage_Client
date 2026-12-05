namespace Willage.Sim.Cinnosti;

/// <summary>Přímé volání činností bez rozhraní (ref struct nelze spolehlivě předat virtualně).</summary>
internal static class ProvedCinnosti
{
    public static void Tik(byte index, ref KontextCinnosti k)
    {
        switch (index)
        {
            case 0: PitCinnost.Instance.Proved(ref k); break;
            case 1: JistCinnost.Instance.Proved(ref k); break;
            case 2: SpatCinnost.Instance.Proved(ref k); break;
            case 3: ProchazetCinnost.Instance.Proved(ref k); break;
            case 4: ZastupnaPraceCinnost.Instance.Proved(ref k); break;
            case 5: UtikatCinnost.Instance.Proved(ref k); break;
            case 6: LovitCinnost.Instance.Proved(ref k); break;
        }
    }
}