using System.Text.Json.Serialization;
using ClinicManagement.Api.Models;

namespace ClinicManagement.Api.Dtos;

// Response
public class DoctorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
    public string ClinicName { get; set; } = string.Empty;
}

// POST
public class CreateDoctorDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DoctorTitle Title { get; set; }

    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
}

// PUT
public class UpdateDoctorDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DoctorTitle Title { get; set; }

    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
}