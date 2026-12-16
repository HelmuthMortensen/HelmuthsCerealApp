using CsvHelper;
using HelmuthsCerealApp.Data;
using HelmuthsCerealApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelmuthsCerealApp.Controllers;

public sealed class CerealImportController : Controller
{
    private const long MaxUploadBytes = 5 * 1024 * 1024;

    private readonly CerealDbContext _db;
    private readonly CerealCsvImporter _importer;
    private readonly ILogger<CerealImportController> _logger;

    public CerealImportController(
        CerealDbContext db,
        CerealCsvImporter importer,
        ILogger<CerealImportController> logger)
    {
        _db = db;
        _importer = importer;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Index() => View();

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmDelete(CancellationToken cancellationToken)
    {
        var count = await _db.Cereals.CountAsync(cancellationToken);
        return View(count);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAll(CancellationToken cancellationToken)
    {
        var deletedCount = await _db.Cereals.ExecuteDeleteAsync(cancellationToken);
        TempData["DeleteMessage"] = $"Deleted {deletedCount} cereal rows.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> Upload(
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError(nameof(file), "Select a .csv-file.");
            return View("Index");
        }

        if (file.Length > MaxUploadBytes)
        {
            ModelState.AddModelError(nameof(file), "The file must be 5 MB or smaller.");
            return View("Index");
        }

        if (!string.Equals(
                Path.GetExtension(file.FileName),
                ".csv",
                StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(file), "Choose a .csv-file.");
            return View("Index");
        }

        try
        {
            await using var stream = file.OpenReadStream();
            var result = await _importer.ImportAsync(stream, cancellationToken);

            TempData["ImportMessage"] =
                $"Import complete: {result.Inserted} inserted, {result.Updated} updated.";

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidDataException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("Index");
        }
        catch (CsvHelperException ex)
        {
            _logger.LogWarning(ex, "The uploaded cereal CSV could not be parsed.");
            ModelState.AddModelError(
                string.Empty,
                "The CSV format or one of its values is invalid.");
            return View("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cereal CSV import failed.");
            ModelState.AddModelError(
                string.Empty,
                "The import failed. Check the application logs for details.");
            return View("Index");
        }
    }
}