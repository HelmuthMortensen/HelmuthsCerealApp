using CsvHelper;
using CsvHelper.Configuration;
using HelmuthsCerealApp.Data;
using HelmuthsCerealApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net.Security;

namespace HelmuthsCerealApp.Services;

public sealed class CerealCsvImporter
{
    private static readonly string[] ExpectedHeaders =
        ["name", "mfr", "type", "calories", "protein", "fat", "sodium",
        "fiber", "carbo", "sugars", "potass", "vitamins", "shelf",
        "weight", "cups", "rating"];

    private readonly CerealDbContext _db;

    public CerealCsvImporter(CerealDbContext db) 
        { _db = db; }

    public async Task<CerealImportResult> ImportAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Cereal CSV file was not found.", filePath);
        }

        await using var stream = File.OpenRead(filePath);
        return await ImportAsync(stream, cancellationToken);
    }

    public async Task<CerealImportResult> ImportAsync(
        Stream csvStream,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(csvStream);

        var rows = ParseFile(csvStream);

        await using var transaction =
            await _db.Database.BeginTransactionAsync(cancellationToken);

        var existingRows = await _db.Cereals.ToListAsync(cancellationToken);
        var existingByName = existingRows.ToDictionary(
            cereal => cereal.Name,
            StringComparer.Ordinal);

        var inserted = 0;
        var updated = 0;

        foreach (var imported in rows)
        {
            if (existingByName.TryGetValue(imported.Name, out var existing))
            {
                CopyValues(imported, existing);
                updated++;
            }
            else
            {
                _db.Cereals.Add(imported);
                inserted++;
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new CerealImportResult(inserted, updated);
    }

    private static List<Cereal> ParseFile(Stream csvStream)
    {
        var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            TrimOptions = TrimOptions.Trim
        };

        using var reader = new StreamReader(
        csvStream,
        System.Text.Encoding.UTF8,
        detectEncodingFromByteOrderMarks: true,
        bufferSize: 1024,
        leaveOpen: true);
        using var csv = new CsvReader(reader, configuration);

        if (!csv.Read())
        {
            throw new InvalidDataException("The CSV file is empty.");
        }

        csv.ReadHeader();

        if (csv.HeaderRecord is null ||
            !ExpectedHeaders.SequenceEqual(
                csv.HeaderRecord,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("The CSV headers do not match the expected cereal columns.");
        }

        csv.Context.RegisterClassMap<CerealCsvMap>();

        var rows = new List<Cereal>();
        var seenNames = new HashSet<string>(StringComparer.Ordinal);

        while (csv.Read())
        {
            // The CSV's second line describes the column types, not a cereal.
            if (string.Equals(csv.GetField(0), "String", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var cereal = csv.GetRecord<Cereal>();

            if (string.IsNullOrWhiteSpace(cereal.Name))
            {
                throw new InvalidDataException($"A cereal name is missing at CSV row {csv.Parser.Row}.");
            }

            if (!seenNames.Add(cereal.Name))
            {
                throw new InvalidDataException(
                    $"Duplicate cereal name '{cereal.Name}' in CSV row {csv.Parser.Row}.");
            }

            ConvertNegativeOneToZero(cereal);
            rows.Add(cereal);
        }

        if (rows.Count == 0)
        {
            throw new InvalidDataException("The CSV contained no cereal data rows.");
        }

        return rows;
    }

    private static void ConvertNegativeOneToZero(Cereal cereal)
    {
        cereal.Calories = Zero(cereal.Calories);
        cereal.Protein = Zero(cereal.Protein);
        cereal.Fat = Zero(cereal.Fat);
        cereal.Sodium = Zero(cereal.Sodium);
        cereal.Fiber = Zero(cereal.Fiber);
        cereal.Carbo = Zero(cereal.Carbo);
        cereal.Sugars = Zero(cereal.Sugars);
        cereal.Potass = Zero(cereal.Potass);
        cereal.Vitamins = Zero(cereal.Vitamins);
        cereal.Shelf = Zero(cereal.Shelf);
        cereal.Weight = Zero(cereal.Weight);
        cereal.Cups = Zero(cereal.Cups);
        cereal.Rating = Zero(cereal.Rating);
    }

    private static long? Zero(long? value) => value == -1 ? 0 : value;
    private static double? Zero(double? value) => value == -1d ? 0d : value;

    private static void CopyValues(Cereal source, Cereal target)
    {
        target.Mfr = source.Mfr;
        target.Type = source.Type;
        target.Calories = source.Calories;
        target.Protein = source.Protein;
        target.Fat = source.Fat;
        target.Sodium = source.Sodium;
        target.Fiber = source.Fiber;
        target.Carbo = source.Carbo;
        target.Sugars = source.Sugars;
        target.Potass = source.Potass;
        target.Vitamins = source.Vitamins;
        target.Shelf = source.Shelf;
        target.Weight = source.Weight;
        target.Cups = source.Cups;
        target.Rating = source.Rating;
    }
}

public sealed record CerealImportResult(int Inserted, int Updated);

public sealed class CerealCsvMap : ClassMap<Cereal>
{
    public CerealCsvMap()
    {
        Map(cereal => cereal.Name).Name("name");
        Map(cereal => cereal.Mfr).Name("mfr");
        Map(cereal => cereal.Type).Name("type");
        Map(cereal => cereal.Calories).Name("calories");
        Map(cereal => cereal.Protein).Name("protein");
        Map(cereal => cereal.Fat).Name("fat");
        Map(cereal => cereal.Sodium).Name("sodium");
        Map(cereal => cereal.Fiber).Name("fiber");
        Map(cereal => cereal.Carbo).Name("carbo");
        Map(cereal => cereal.Sugars).Name("sugars");
        Map(cereal => cereal.Potass).Name("potass");
        Map(cereal => cereal.Vitamins).Name("vitamins");
        Map(cereal => cereal.Shelf).Name("shelf");
        Map(cereal => cereal.Weight).Name("weight");
        Map(cereal => cereal.Cups).Name("cups");
        Map(cereal => cereal.Rating).Name("rating");
    }
}