namespace Willage.Koncepty.Hra;

/// <summary>Druhy objektů nad terénem v tomto konceptu (ne buňky terénu).</summary>
public enum DruhVegetace
{
    Listnac = 1,
    Jehlicnan = 2,
    Ker = 3,
    Kvetiny = 4,
}

/// <summary>Hrubá fáze růstu — mění měřítko, později i mesh.</summary>
public enum FazeRustu
{
    Sazenice = 0,
    Mlady = 1,
    Dospely = 2,
}
