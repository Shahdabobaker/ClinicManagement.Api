using System.Text.Json.Serialization;

namespace ClinicManagement.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DoctorTitle
{
    Consultant,
    Specialist,
    Resident
}