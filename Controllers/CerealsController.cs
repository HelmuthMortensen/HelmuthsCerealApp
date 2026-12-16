using HelmuthsCerealApp.Data;
using HelmuthsCerealApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace HelmuthsCerealApp.Controllers;

// Its GET action displays the form; its POST action validates the input, checks the primary-key name, and inserts the cereal
public sealed class CerealsController : Controller
{
    private readonly CerealDbContext _db;

    public CerealsController(CerealDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var nextId = (await _db.Cereals
            .MaxAsync(cereal => (long?)cereal.Id, cancellationToken) ?? 0) + 1;

        ViewBag.NextId = nextId;
        return View(new CerealCreateViewModel());
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index(
        CerealListViewModel model,
        CancellationToken cancellationToken)
    {
        var query = _db.Cereals.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(model.Name))
        {
            var namePattern = $"%{model.Name.Trim()}%";
            query = query.Where(cereal => EF.Functions.ILike(cereal.Name, namePattern));
        }

        if (!string.IsNullOrWhiteSpace(model.Mfr))
        {
            var manufacturer = model.Mfr.Trim();
            query = query.Where(cereal =>
                cereal.Mfr != null && EF.Functions.ILike(cereal.Mfr, manufacturer));
        }

        if (!string.IsNullOrWhiteSpace(model.Type))
        {
            var type = model.Type.Trim();
            query = query.Where(cereal =>
                cereal.Type != null && EF.Functions.ILike(cereal.Type, type));
        }

        model.CaloriesOperator = NormalizeOperator(model.CaloriesOperator);
        model.ProteinOperator = NormalizeOperator(model.ProteinOperator);
        model.FatOperator = NormalizeOperator(model.FatOperator);
        model.SodiumOperator = NormalizeOperator(model.SodiumOperator);
        model.FiberOperator = NormalizeOperator(model.FiberOperator);
        model.CarboOperator = NormalizeOperator(model.CarboOperator);
        model.SugarsOperator = NormalizeOperator(model.SugarsOperator);
        model.PotassOperator = NormalizeOperator(model.PotassOperator);
        model.VitaminsOperator = NormalizeOperator(model.VitaminsOperator);
        model.ShelfOperator = NormalizeOperator(model.ShelfOperator);
        model.WeightOperator = NormalizeOperator(model.WeightOperator);
        model.CupsOperator = NormalizeOperator(model.CupsOperator);
        model.RatingOperator = NormalizeOperator(model.RatingOperator);

        query = ApplyNumericFilter(query, cereal => cereal.Calories, model.Calories, model.CaloriesOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Protein, model.Protein, model.ProteinOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Fat, model.Fat, model.FatOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Sodium, model.Sodium, model.SodiumOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Fiber, model.Fiber, model.FiberOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Carbo, model.Carbo, model.CarboOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Sugars, model.Sugars, model.SugarsOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Potass, model.Potass, model.PotassOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Vitamins, model.Vitamins, model.VitaminsOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Shelf, model.Shelf, model.ShelfOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Weight, model.Weight, model.WeightOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Cups, model.Cups, model.CupsOperator);
        query = ApplyNumericFilter(query, cereal => cereal.Rating, model.Rating, model.RatingOperator);

        model.Cereals = await query
            .OrderBy(cereal => cereal.Name)
            .ToListAsync(cancellationToken);

        return View(model);
    }

    private static string NormalizeOperator(string? comparison) =>
        comparison is ">" or "<" or "=" ? comparison : "=";

    private static IQueryable<Cereal> ApplyNumericFilter<T>(
        IQueryable<Cereal> query,
        Expression<Func<Cereal, T?>> selector,
        T? value,
        string comparison)
        where T : struct
    {
        if (value is not T actualValue)
            return query;

        var parameter = selector.Parameters[0];
        var nullableMember = selector.Body;
        var hasValue = Expression.Property(nullableMember, nameof(Nullable<int>.HasValue));
        var memberValue = Expression.Property(nullableMember, nameof(Nullable<int>.Value));
        var constant = Expression.Constant(actualValue, typeof(T));

        var comparisonExpression = comparison switch
        {
            "<" => Expression.GreaterThan(memberValue, constant),
            ">" => Expression.LessThan(memberValue, constant),
            _ => Expression.Equal(memberValue, constant)
        };

        var body = Expression.AndAlso(hasValue, comparisonExpression);
        var predicate = Expression.Lambda<Func<Cereal, bool>>(body, parameter);

        return query.Where(predicate);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CerealCreateViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ShowNoImage = true;
            return View(model);
        }

        var cereal = model.Id.HasValue
            ? await _db.Cereals.SingleOrDefaultAsync(
                c => c.Id == model.Id.Value, cancellationToken)
            : null;

        if (model.Id.HasValue && cereal is null)
        {
            ViewBag.ShowNoImage = true;
            ModelState.AddModelError(nameof(model.Id), "No cereal exists with that ID.");
            return View(model);
        }

        var name = model.Name.Trim();

        if (await _db.Cereals.AnyAsync(
                c => c.Name == name && (!model.Id.HasValue || c.Id != model.Id.Value),
                cancellationToken))
        {
            ViewBag.ShowNoImage = true;
            ModelState.AddModelError(nameof(model.Name), "A cereal with that name already exists.");
            return View(model);
        }

        if (cereal is null)
        {
            cereal = new Cereal();
            _db.Cereals.Add(cereal);
        }

        cereal.Name = name;
        cereal.Mfr = model.Mfr?.Trim();
        cereal.Type = model.Type?.Trim();
        cereal.Calories = model.Calories;
        cereal.Protein = model.Protein;
        cereal.Fat = model.Fat;
        cereal.Sodium = model.Sodium;
        cereal.Fiber = model.Fiber;
        cereal.Carbo = model.Carbo;
        cereal.Sugars = model.Sugars;
        cereal.Potass = model.Potass;
        cereal.Vitamins = model.Vitamins;
        cereal.Shelf = model.Shelf;
        cereal.Weight = model.Weight;
        cereal.Cups = model.Cups;
        cereal.Rating = model.Rating;

        await _db.SaveChangesAsync(cancellationToken);

        TempData["Message"] = model.Id.HasValue ? "Cereal updated." : "Cereal added.";
        return RedirectToAction(nameof(Create));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var cereal = await _db.Cereals.SingleOrDefaultAsync(
            item => item.Id == id,
            cancellationToken);

        if (cereal is null)
            return NotFound();

        _db.Cereals.Remove(cereal);
        await _db.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}