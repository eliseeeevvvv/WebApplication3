using Microsoft.AspNetCore.Mvc;
using WebApplication3;
using WebApplication3.Models;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var simulation = new Simulation();

IResult MissionOver() => Results.Conflict(new { error = "Миссия уже окончена", status = simulation.Station.Status });

IResult? Check(int id, out Modul modul)
{
    modul = simulation.Moduls.FirstOrDefault(m => m.Id == id)!;
    if (id <= 0) return Results.BadRequest(new { error = "Id должен быть положительным" });
    if (modul == null) return Results.NotFound(new { error = $"Модуль {id} не найден" });
    return null;
}

app.MapGet("/station", () => Results.Ok(simulation.Station));

app.MapGet("/modules", () => Results.Ok(simulation.Moduls));

app.MapGet("/modules/{id}", (int id) => Check(id, out var modul) ?? Results.Ok(modul));

app.MapGet("/events", () => Results.Ok(simulation.Events));

app.MapPost("/modules/{id}/activate", (int id) =>
{
    var error = Check(id, out var modul);
    if (error != null) return error;
    if (simulation.Station.Status != "Working") return MissionOver();
    if (modul.State == 0) return Results.Conflict(new { error = "Модуль сломан, сначала почините его" });

    modul.Status = "Active";
    simulation.Log($"{modul.Name} включён");
    return Results.Ok(modul);
});

app.MapPost("/modules/{id}/deactivate", (int id) =>
{
    var error = Check(id, out var modul);
    if (error != null) return error;
    if (simulation.Station.Status != "Working") return MissionOver();
    if (modul.State == 0) return Results.Conflict(new { error = "Модуль сломан" });

    modul.Status = "Off";
    simulation.Log($"{modul.Name} выключен");
    return Results.Ok(modul);
});

app.MapPost("/modules/{id}/repair", (int id, [FromBody] int amount) =>
{
    var error = Check(id, out var modul);
    if (error != null) return error;
    if (simulation.Station.Status != "Working") return MissionOver();
    if (amount <= 0) return Results.BadRequest(new { error = "Количество должно быть больше 0" });
    if (simulation.Moduls[4].Status != "Active") return Results.Conflict(new { error = "Ремонтный модуль не работает" });

    var restored = Math.Min(amount, 100 - modul.State);
    if (restored == 0) return Results.Conflict(new { error = "Модуль уже исправен" });

    var cost = (restored + 1) / 2;
    if (simulation.Station.Energy < cost) return Results.Conflict(new { error = $"Нужно энергии: {cost}" });

    simulation.Station.Energy -= cost;
    modul.State += restored;
    if (modul.Status == "Broken") modul.Status = "Off";
    simulation.Log($"{modul.Name}: восстановлено {restored}, потрачено энергии {cost}");
    return Results.Ok(modul);
});

app.MapPost("/simulation/next", () =>
{
    if (simulation.Station.Status != "Working") return MissionOver();

    var events = simulation.NextCycle();
    return Results.Ok(new { station = simulation.Station, events });
});

app.Run();
