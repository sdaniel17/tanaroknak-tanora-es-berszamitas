Console.WriteLine("===== TANÁRI ELSZÁMOLÓLAP KÉSZÍTŐ =====");


Console.Write("\nAdd meg az Excel fájl nevét: ");
string excelFajl = Console.ReadLine();

if (!File.Exists(excelFajl))
{
    Console.WriteLine("Nem található az Excel fájl! Indítsd el újra a programot!");
    return;
}



decimal oradij;

while (true)
{
    Console.Write("Add meg az óradíjat (Ft): ");

    string input = Console.ReadLine() ?? "";

    if (decimal.TryParse(input,out oradij) && oradij >= 0)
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
    