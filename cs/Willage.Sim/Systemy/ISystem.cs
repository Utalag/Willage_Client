using Willage.Sim.Jadro;

namespace Willage.Sim.Systemy;

/// <summary>
/// Systém = chování jednoho modulu (potřeby, pohyb, všímavost, …). Svět ho volá jednou za tik v pořadí registrace.
/// V kroku sim-hodiny žádný produkční systém není; rozhraní slouží světu a testům.
/// </summary>
public interface ISystem
{
    string Id { get; }
    void Priprav(SvetSimulace svet) { }
    void Tik(SvetSimulace svet, Tick tick);
}
