using ClinicManagement.Api.Dtos;
using ClinicManagement.Api.Models;
using ClinicManagement.Api.Repositories;

namespace ClinicManagement.Api.Services;

public interface IClinicService
{
    Task<IEnumerable<ClinicDto>> GetAllAsync();
    Task<ClinicDto?> GetByIdAsync(int id);
    Task<ClinicDto> CreateAsync(CreateClinicDto dto);
    Task<bool> UpdateAsync(int id, UpdateClinicDto dto);
    Task<bool> SetStatusAsync(int id, bool isActive);
    Task<bool> DeleteAsync(int id);
}

public class ClinicService : IClinicService
{
    private readonly IGenericRepository<Clinic> _repository;

    public ClinicService(IGenericRepository<Clinic> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ClinicDto>> GetAllAsync()
    {
        var clinics = await _repository.GetAllAsync();
        return clinics.Select(ToDto);
    }

    public async Task<ClinicDto?> GetByIdAsync(int id)
    {
        var clinic = await _repository.GetByIdAsync(id);
        return clinic is null ? null : ToDto(clinic);
    }

    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto)
    {
        var clinic = new Clinic
        {
            Name = dto.Name,
            Specialty = dto.Specialty,
            Location = dto.Location,
            Phone = dto.Phone
        };

        await _repository.AddAsync(clinic);
        return ToDto(clinic);
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto)
    {
        var clinic = await _repository.GetByIdAsync(id);
        if (clinic is null) return false;

        clinic.Name = dto.Name;
        clinic.Specialty = dto.Specialty;
        clinic.Location = dto.Location;
        clinic.Phone = dto.Phone;

        await _repository.UpdateAsync(clinic);
        return true;
    }

    public async Task<bool> SetStatusAsync(int id, bool isActive)
    {
        var clinic = await _repository.GetByIdAsync(id);
        if (clinic is null) return false;

        clinic.IsActive = isActive;
        await _repository.UpdateAsync(clinic);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var clinic = await _repository.GetByIdAsync(id);
        if (clinic is null) return false;

        await _repository.DeleteAsync(clinic);
        return true;
    }

    private static ClinicDto ToDto(Clinic clinic) => new()
    {
        Id = clinic.Id,
        Name = clinic.Name,
        Specialty = clinic.Specialty,
        Location = clinic.Location,
        Phone = clinic.Phone
    };
}