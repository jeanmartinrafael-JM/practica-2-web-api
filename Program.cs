using ReservaCitasMedicas.Models;
using ReservaCitasMedicas.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Lista en memoria
var citas = new List<Cita>();
int nextId = 1;

// ── POST /citas ─────────────────────────────────
app.MapPost("/citas", (CrearCitaDto dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.Paciente) ||
        string.IsNullOrWhiteSpace(dto.Doctor) ||
        string.IsNullOrWhiteSpace(dto.Motivo))
        return Results.BadRequest("Los campos Paciente, Doctor y Motivo son obligatorios.");

    var cita = new Cita
    {
        Id = nextId++,
        Paciente = dto.Paciente,
        Doctor = dto.Doctor,
        Fecha = dto.Fecha,
        Motivo = dto.Motivo,
        Estado = "pendiente"
    };

    citas.Add(cita);
    return Results.Created($"/citas/{cita.Id}", cita);
});

// ── GET /citas ──────────────────────────────────
app.MapGet("/citas", () => Results.Ok(citas));

// ── GET /citas/{id} ─────────────────────────────
app.MapGet("/citas/{id}", (int id) =>
{
    var cita = citas.FirstOrDefault(c => c.Id == id);
    if (cita is null) return Results.NotFound("Cita no encontrada.");
    return Results.Ok(cita);
});

// ── GET /citas?paciente=valor ───────────────────
app.MapGet("/citas/buscar", (string? paciente) =>
{
    if (string.IsNullOrWhiteSpace(paciente))
        return Results.BadRequest("Debe indicar el nombre del paciente.");

    var resultado = citas.Where(c =>
        c.Paciente.Contains(paciente, StringComparison.OrdinalIgnoreCase)).ToList();

    if (!resultado.Any()) return Results.NotFound("No se encontraron citas.");
    return Results.Ok(resultado);
});

// ── PUT /citas/{id} ─────────────────────────────
app.MapPut("/citas/{id}", (int id, ActualizarCitaDto dto) =>
{
    var cita = citas.FirstOrDefault(c => c.Id == id);
    if (cita is null) return Results.NotFound("Cita no encontrada.");

    if (string.IsNullOrWhiteSpace(dto.Paciente) ||
        string.IsNullOrWhiteSpace(dto.Doctor) ||
        string.IsNullOrWhiteSpace(dto.Motivo) ||
        string.IsNullOrWhiteSpace(dto.Estado))
        return Results.BadRequest("Todos los campos son obligatorios.");

    cita.Paciente = dto.Paciente;
    cita.Doctor = dto.Doctor;
    cita.Fecha = dto.Fecha;
    cita.Motivo = dto.Motivo;
    cita.Estado = dto.Estado;

    return Results.Ok(cita);
});

// ── PATCH /citas/{id} ───────────────────────────
app.MapPatch("/citas/{id}", (int id, ActualizarParcialCitaDto dto) =>
{
    var cita = citas.FirstOrDefault(c => c.Id == id);
    if (cita is null) return Results.NotFound("Cita no encontrada.");

    if (dto.Paciente is not null) cita.Paciente = dto.Paciente;
    if (dto.Doctor is not null) cita.Doctor = dto.Doctor;
    if (dto.Fecha is not null) cita.Fecha = dto.Fecha.Value;
    if (dto.Motivo is not null) cita.Motivo = dto.Motivo;
    if (dto.Estado is not null) cita.Estado = dto.Estado;

    return Results.Ok(cita);
});

// ── DELETE /citas/{id} ──────────────────────────
app.MapDelete("/citas/{id}", (int id) =>
{
    var cita = citas.FirstOrDefault(c => c.Id == id);
    if (cita is null) return Results.NotFound("Cita no encontrada.");

    citas.Remove(cita);
    return Results.Ok("Cita eliminada correctamente.");
});

app.Run();