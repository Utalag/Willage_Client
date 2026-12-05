using Willage.Sim.Jadro;

namespace Willage.Sim.Testy;

/// <summary>Testy hodin: výchozí hodnoty, zrychlený den, nastavení, determinismus, validace.</summary>
public static class TestyHodiny
{
    public static void Spust()
    {
        T.Sekce("hodiny: výchozí konfigurace");
        var h0 = new Hodiny();
        T.Blizko(h0.FrekvenceHz, 10.0, 0, "výchozí frekvence 10 Hz");
        T.Blizko(h0.PomerDne, 60.0, 1e-12, "výchozí poměr 60 (den 24 min)");
        T.Blizko(h0.HerniKrok, 6.0, 1e-12, "herní krok 6 s");
        T.Blizko(h0.RealnyKrok, 0.1, 1e-12, "reálný krok 0,1 s");
        T.Je(h0.Poradi == 0 && h0.HerniSekundy == 0 && h0.HerniDen == 0, "start: pořadí 0, čas 0, den 0");

        T.Sekce("hodiny: den 24 min a 1 reálná minuta = 1 herní hodina");
        var h1 = new Hodiny();
        for (int i = 0; i < 600; i++) h1.Dalsi();   // 60 reálných sekund při 10 Hz
        T.Blizko(h1.HerniSekundy, 3600.0, 1e-9, "1 reálná minuta = 3600 herních s (1 hodina)");
        T.Blizko(h1.HerniHodina, 1.0, 1e-9, "hodina dne po minutě = 1");
        for (int i = 600; i < 14_400; i++) h1.Dalsi();   // celkem 24 reálných minut
        T.Blizko(h1.HerniSekundy, 86_400.0, 1e-6, "24 reálných minut = 86 400 herních s");
        T.Je(h1.HerniDen == 1, "po 24 min je herní den 1");
        T.Blizko(h1.HerniHodina, 0.0, 1e-6, "po 24 min je hodina dne 0");
        T.Je(h1.Poradi == 14_400, "14 400 tiků");

        T.Sekce("hodiny: tik nese hodnoty");
        var h2 = new Hodiny();
        var t1 = h2.Dalsi(); var t2 = h2.Dalsi();
        T.Je(t1.Poradi == 1 && t2.Poradi == 2, "pořadí tiků 1, 2");
        T.Blizko(t1.HerniSekundy, 6.0, 1e-12, "první tik končí v 6 s");
        T.Blizko(t2.HerniSekundy, 12.0, 1e-12, "druhý tik končí ve 12 s");
        T.Blizko(t2.HerniKrok, 6.0, 1e-12, "herní krok tiku");
        T.Blizko(t2.RealnyKrok, 0.1, 1e-12, "reálný krok tiku");

        T.Sekce("hodiny: jiná frekvence");
        var h20 = new Hodiny(new KonfiguraceHodin { FrekvenceHz = 20 });
        T.Blizko(h20.HerniKrok, 3.0, 1e-12, "20 Hz: herní krok 3 s");
        for (int i = 0; i < 20; i++) h20.Dalsi();   // 1 reálná sekunda
        T.Blizko(h20.HerniSekundy, 60.0, 1e-9, "20 Hz: za reálnou sekundu 60 herních s");
        var h30 = new Hodiny(new KonfiguraceHodin { FrekvenceHz = 30 });
        for (int i = 0; i < 30 * 60; i++) h30.Dalsi();   // 1 reálná minuta
        T.Blizko(h30.HerniSekundy, 3600.0, 1e-6, "30 Hz: za reálnou minutu 3600 herních s");

        T.Sekce("hodiny: nastavení délky dne");
        T.Blizko(KonfiguraceHodin.PomerZDelkyDneVMinutach(24), 60.0, 1e-12, "24 min → poměr 60");
        T.Blizko(KonfiguraceHodin.PomerZDelkyDneVMinutach(48), 30.0, 1e-12, "48 min → poměr 30");
        T.Blizko(KonfiguraceHodin.PomerZDelkyDneVMinutach(1440), 1.0, 1e-12, "1440 min → reálný čas (poměr 1)");
        var hd = new Hodiny(KonfiguraceHodin.ZDelkyDneVMinutach(12));
        T.Blizko(hd.PomerDne, 120.0, 1e-12, "den 12 min → poměr 120");
        var hp = new Hodiny(new KonfiguraceHodin { PocatecniHerniSekundy = 6 * 3600 });
        T.Blizko(hp.HerniHodina, 6.0, 1e-12, "počáteční čas 6:00");
        for (int i = 0; i < 600; i++) hp.Dalsi();
        T.Blizko(hp.HerniHodina, 7.0, 1e-9, "po reálné minutě je 7:00");
        var hn = new Hodiny(new KonfiguraceHodin { PocatecniHerniSekundy = 23 * 3600 });
        for (int i = 0; i < 1200; i++) hn.Dalsi();   // 2 herní hodiny
        T.Je(hn.HerniDen == 1, "přes půlnoc: den 1");
        T.Blizko(hn.HerniHodina, 1.0, 1e-9, "přes půlnoc: 1:00");

        T.Sekce("hodiny: změna poměru za běhu");
        var hz = new Hodiny();
        for (int i = 0; i < 100; i++) hz.Dalsi();
        T.Blizko(hz.HerniSekundy, 600.0, 1e-9, "před změnou 600 s");
        hz.PomerDne = 120;
        T.Blizko(hz.HerniSekundy, 600.0, 1e-9, "změna poměru nemění dosavadní čas");
        var tz = hz.Dalsi();
        T.Blizko(tz.HerniKrok, 12.0, 1e-12, "nový herní krok 12 s");
        T.Blizko(tz.HerniSekundy, 612.0, 1e-9, "čas po prvním tiku s novým poměrem");
        for (int i = 1; i < 100; i++) hz.Dalsi();
        T.Blizko(hz.HerniSekundy, 600.0 + 1200.0, 1e-9, "dalších 100 tiků po 12 s");
        hz.PomerDne = 120;
        var tzs = hz.Dalsi();
        T.Blizko(tzs.HerniSekundy, 1812.0, 1e-9, "stejný poměr znovu nic nemění");
        hz.PomerDne = 0.5;
        T.Blizko(hz.HerniSekundy, 1812.0, 1e-9, "zpomalení nehýbe časem zpět");
        T.Blizko(hz.Dalsi().HerniKrok, 0.05, 1e-12, "krok při poměru 0,5");

        T.Sekce("hodiny: determinismus");
        var a = new Hodiny(); var b = new Hodiny();
        for (int i = 0; i < 50_000; i++) { a.Dalsi(); b.Dalsi(); if (i == 20_000) { a.PomerDne = 90; b.PomerDne = 90; } }
        T.Je(BitConverter.DoubleToInt64Bits(a.HerniSekundy) == BitConverter.DoubleToInt64Bits(b.HerniSekundy), "dva běhy dají stejný čas bit po bitu");
        T.Je(a.Poradi == b.Poradi && a.Poradi == 50_000, "stejný počet tiků");

        T.Sekce("hodiny: validace");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new Hodiny(new KonfiguraceHodin { FrekvenceHz = 0 }), "frekvence 0");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new Hodiny(new KonfiguraceHodin { FrekvenceHz = -5 }), "záporná frekvence");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new Hodiny(new KonfiguraceHodin { FrekvenceHz = double.NaN }), "frekvence NaN");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new Hodiny(new KonfiguraceHodin { FrekvenceHz = double.PositiveInfinity }), "frekvence ∞");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new Hodiny(new KonfiguraceHodin { PomerDne = 0 }), "poměr 0");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new Hodiny(new KonfiguraceHodin { PomerDne = double.NaN }), "poměr NaN");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new Hodiny(new KonfiguraceHodin { PocatecniHerniSekundy = -1 }), "záporný počáteční čas");
        T.Vyhodi<ArgumentOutOfRangeException>(() => new Hodiny().PomerDne = -1, "záporný poměr za běhu");
        T.Vyhodi<ArgumentOutOfRangeException>(() => KonfiguraceHodin.PomerZDelkyDneVMinutach(0), "den 0 minut");
        T.Vyhodi<ArgumentNullException>(() => new Hodiny(null!), "konfigurace null");
    }
}
