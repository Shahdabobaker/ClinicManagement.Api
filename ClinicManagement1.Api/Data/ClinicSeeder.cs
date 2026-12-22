using System.Text.Json;
using ClinicManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Data;

public static class ClinicSeeder
{
    public static async Task SeedAsync(ClinicDbContext context, string rootPath)
    {
        if (await context.Clinics.AnyAsync()) return;

        var json = await File.ReadAllTextAsync(Path.Combine(rootPath, "SeedData", "clinics.json"));
        var clinics = JsonSerializer.Deserialize<List<Clinic>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        context.Clinics.AddRange(clinics!);
        await context.SaveChangesAsync();
    }
}