using QuestPDF.Infrastructure;
using System.Globalization;



QuestPDF.Settings.License = LicenseType.Community;

Console.WriteLine("===== TANÁRI ELSZÁMOLÓLAP KÉSZÍTŐ =====");

Console.Write("\nAdd meg az Excel fájl nevét: ");
string excelFajl = Console.ReadLine()?.Trim().Trim('"') ?? "";

if (!File.Exists(excelFajl))
{
    Console.WriteLine("Nem található az Excel fájl!");
    return;
}

decimal oradij;

while (true)
{
    Console.Write("Add meg az óradíjat (Ft): ");

    string input = Console.ReadLine() ?? "";

    if (decimal.TryParse(
        input,
        NumberStyles.Number,
        new CultureInfo("hu-HU"),
        out oradij
    ) && oradij >= 0)
    {
        break;
    }

    Console.WriteLine("Hibás óradíj! Próbáld újra.");
}

try
{
    PdfKeszito keszito = new PdfKeszito(excelFajl, oradij);

    keszito.PdfEkeszitese();
}
catch (Exception ex)
{
    Console.WriteLine("Hiba történt:");
    Console.WriteLine(ex.Message);
}

Console.WriteLine("\nNyomj Entert a kilépéshez!");
Console.ReadLine();
    