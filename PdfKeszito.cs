
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;
class PdfKeszito
{
    private List<OraAdat> orak;
    private decimal oradij;

    public PdfKeszito(string excelFajl, decimal dij)
    {
        oradij = dij;
        orak = new List<OraAdat>();

        using XLWorkbook workbook = new XLWorkbook(excelFajl);

        IXLWorksheet sheet = workbook.Worksheet(1);

        int utolsoSor = sheet.LastRowUsed()?.RowNumber() ?? 1;

        for (int i = 2; i <= utolsoSor; i++)
        {
            string allapot = sheet.Cell(i, 11).GetString();

            if (allapot != "Megtartott óra")
                continue;

            string eredetiTanar = sheet.Cell(i, 5).GetString();
            string helyettesito = sheet.Cell(i, 6).GetString();

            string tanar = string.IsNullOrWhiteSpace(helyettesito)
                ? eredetiTanar
                : helyettesito;

            if (string.IsNullOrWhiteSpace(tanar))
                continue;

            DateTime datum = sheet.Cell(i, 1).GetDateTime();

            string osztaly = sheet.Cell(i, 8).GetString();
            string tantargy = sheet.Cell(i, 9).GetString();

            orak.Add(new OraAdat
            {
                Datum = datum,
                Tanar = tanar.Trim(),
                Osztaly = osztaly,
                Tantargy = tantargy
            });
        }
    }

    public void PdfEkeszitese()
    {
        if (orak.Count == 0)
        {
            Console.WriteLine("Nem található megtartott óra az Excelben!");
            return;
        }

        Directory.CreateDirectory("Elszamololapok");

        var tanarok = orak
            .GroupBy(x => x.Tanar)
            .OrderBy(x => x.Key);

        foreach (var tanarCsoport in tanarok)
        {
            string tanarNev = tanarCsoport.Key;

            List<OraAdat> tanarOrak = tanarCsoport.ToList();

            int osszesOra = tanarOrak.Count;
            decimal fizetendo = osszesOra * oradij;

            DateTime honap = tanarOrak
                .OrderBy(x => x.Datum)
                .First()
                .Datum;

            string fajlNev = FajlNevBiztonsagos(tanarNev);

            string pdfUtvonal = Path.Combine(
                "Elszamololapok",
                fajlNev + ".pdf"
            );

            Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(25);

                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(header =>
                    {
                        header.Item()
                            .AlignCenter()
                            .Text("Szegedi SZC Vasvári Pál Gazdasági és Informatikai Technikum")
                            .Bold()
                            .FontSize(12);

                        header.Item()
                            .AlignCenter()
                            .Text("6722 Szeged, Gutenberg u. 11. | OM azonosító: 203052/010");

                        header.Item()
                            .PaddingTop(15)
                            .AlignCenter()
                            .Text(
                                $"A {honap.ToString("yyyy. MMMM", new CultureInfo("hu-HU"))} hónap során " +
                                "a felnőttek oktatásában megtartott tanítási órák kimutatása"
                            )
                            .Bold()
                            .FontSize(13);

                        header.Item()
                            .PaddingTop(15)
                            .Text($"Név: {tanarNev}")
                            .Bold()
                            .FontSize(11);
                    });

                    page.Content().PaddingTop(15).Column(content =>
                    {
                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(FejlecCella).Text("Oktató neve");
                                header.Cell().Element(FejlecCella).Text("Osztály és csoport");
                                header.Cell().Element(FejlecCella).Text("Tantárgy (téma)");
                                header.Cell().Element(FejlecCella).Text("Órák száma");
                                header.Cell().Element(FejlecCella).Text("Időpontja");
                            });

                            var csoportok = tanarOrak
                                .GroupBy(x => new
                                {
                                    x.Osztaly,
                                    x.Tantargy
                                })
                                .OrderBy(x => x.Key.Osztaly)
                                .ThenBy(x => x.Key.Tantargy);

                            foreach (var csoport in csoportok)
                            {
                                int csoportOra = csoport.Count();

                                string idopontok = string.Join(
                                    "\n",
                                    csoport
                                        .GroupBy(x => x.Datum.Date)
                                        .OrderBy(x => x.Key)
                                        .Select(x =>
                                            $"{x.Key:yyyy.MM.dd} {x.Count()} óra"
                                        )
                                );

                                table.Cell()
                                    .Element(AdatCella)
                                    .Text(tanarNev);

                                table.Cell()
                                    .Element(AdatCella)
                                    .Text(csoport.Key.Osztaly);

                                table.Cell()
                                    .Element(AdatCella)
                                    .Text(csoport.Key.Tantargy);

                                table.Cell()
                                    .Element(AdatCella)
                                    .AlignCenter()
                                    .Text(csoportOra.ToString());

                                table.Cell()
                                    .Element(AdatCella)
                                    .Text(idopontok);
                            }
                        });

                        content.Item()
                            .PaddingTop(15)
                            .AlignRight()
                            .Text($"Összesen: {osszesOra} óra")
                            .Bold()
                            .FontSize(11);

                        content.Item()
                            .PaddingTop(8)
                            .AlignRight()
                            .Text(
                                $"Kifizetendő bruttó összeg: {osszesOra} × " +
                                $"{oradij:N0} Ft = {fizetendo:N0} Ft"
                            )
                            .Bold()
                            .FontSize(12);

                        content.Item()
                            .PaddingTop(35)
                            .AlignRight()
                            .Text("Aláírás: __________________________");
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Oldal ");
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                });
            })
            .GeneratePdf(pdfUtvonal);

            Console.WriteLine($"{tanarNev}: PDF elkészült.");
        }

        Console.WriteLine("\nAz összes PDF elkészült!");
        Console.WriteLine("Mentési mappa: Elszamololapok");
    }

    private static IContainer FejlecCella(IContainer container)
    {
        return container
            .Background(Colors.Grey.Lighten2)
            .Border(0.5f)
            .Padding(5)
            .AlignCenter()
            .AlignMiddle();
    }

    private static IContainer AdatCella(IContainer container)
    {
        return container
            .Border(0.5f)
            .Padding(5)
            .AlignMiddle();
    }

    private string FajlNevBiztonsagos(string nev)
    {
        foreach (char karakter in Path.GetInvalidFileNameChars())
        {
            nev = nev.Replace(karakter, '_');
        }

        return nev;
    }
}
