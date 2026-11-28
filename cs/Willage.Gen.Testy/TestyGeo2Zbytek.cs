using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>
/// Bitová shoda zrychlení mimo <c>GeoVrstvy.Hranice</c> (větev geo2-zbytek): nová implementace × referenční (původní) po bitech.
/// <c>--jen=GEO2ZBYTEK</c>. Jen kontrola, geologii nemění.
/// </summary>
public static class TestyGeo2Zbytek
{
    public static int Spust()
    {
        int chyb = 0;
        chyb += PerShoda();
        Console.WriteLine(chyb == 0 ? "GEO2ZBYTEK: OK" : $"GEO2ZBYTEK: CHYB {chyb}");
        return chyb == 0 ? 0 : 1;
    }

    private static int PerShoda()
    {
        var rnd = new Random(12345); long n = 0, ruzne = 0;
        double[] periody = { 1.0, 3.0, 8192.0, 16384.0, 32768.0, 65536.0, 100000.0, 1e-3 };
        double[] spec = { 0.0, -0.0, double.Epsilon, -double.Epsilon, double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.MaxValue, double.MinValue };
        foreach (double p in periody)
        {
            void T(double d) { n++; if (BitConverter.DoubleToInt64Bits(MaskaPevniny.Per(d, p)) != BitConverter.DoubleToInt64Bits(MaskaPevniny.PerReference(d, p))) ruzne++; }
            foreach (var s in spec) T(s);
            T(p); T(-p); T(Math.BitDecrement(p)); T(-Math.BitDecrement(p)); T(Math.BitIncrement(p)); T(-Math.BitIncrement(p)); T(2 * p); T(-2 * p); T(0.5 * p); T(-0.5 * p);
            for (int i = 0; i < 300000; i++)
            {
                double u = rnd.NextDouble() * 2 - 1, d = i % 3 == 0 ? u * p : i % 3 == 1 ? u * 4 * p : u * 1e6 * p;
                T(d);
            }
        }
        Console.WriteLine($"  Per × PerReference: {n:N0} porovnání, různých {ruzne}");
        return ruzne == 0 ? 0 : 1;
    }
}
