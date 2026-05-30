using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica.DTOs;

public record FacturasDto(int Id, string Nombre, string Legajo);
public record FacturasCreateDto(string Nombre, string Legajo);