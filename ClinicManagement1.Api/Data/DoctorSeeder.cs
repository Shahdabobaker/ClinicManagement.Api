using System.Text.Json;
using System.Text.Json.Serialization;
using ClinicManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Data;

public static class DoctorSeeder
{
    public static async Task SeedAsync(ClinicDbContext context, string rootPath)
    {
        if (await context.Set<Doctor>().AnyAsync()) return;

        var path = Path.Combine(rootPath, "SeedData", "doctors.json");
        var json = await File.ReadAllTextAsync(path);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        var doctors = JsonSerializer.Deserialize<List<Doctor>>(json, options) ?? [];

        // skip doctors whose clinic doesn't exist
        var clinicIds = await context.Set<Clinic>().Select(c => c.Id).ToListAsync();
        context.Set<Doctor>().AddRange(doctors.Where(d => clinicIds.Contains(d.ClinicId)));

        await context.SaveChangesAsync();
    }
}