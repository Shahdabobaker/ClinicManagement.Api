using ClinicManagement.Api.Dtos;
using ClinicManagement.Api.Models;
using ClinicManagement.Api.Repositories;

namespace ClinicManagement.Api.Services;

public interface IDoctorService
{
    Task<IEnumerable<DoctorDto>> GetAllAsync();
    Task<DoctorDto?> GetByIdAsync(int id);
    Task<DoctorDto> CreateAsync(CreateDoctorDto dto);
    Task<bool> UpdateAsync(int id, UpdateDoctorDto dto);
    Task<bool> DeleteAsync(int id);
}

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _repository;

    public DoctorService(IDoctorRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DoctorDto>> GetAllAsync()
    {
        var doctors = await _repository.GetAllWithClinicAsync();
        return doctors.Select(ToDto);
    }

    public async Task<DoctorDto?> GetByIdAsync(int id)
    {
        var doctor = await _repository.GetByIdWithClinicAsync(id);
        return doctor is null ? null : ToDto(doctor);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto)
    {
        var doctor = new Doctor
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Title = dto.Title,
            YearsOfExperience = dto.YearsOfExperience,
            ClinicId = dto.ClinicId
        };

        await _repository.AddAsync(doctor);

        // reload to get the clinic name
        var created = await _repository.GetByIdWithClinicAsync(doctor.Id);
        return ToDto(created!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto)
    {
        var doctor = await _repository.GetByIdAsync(id);
        if (doctor is null) return false;

        doctor.FullName = dto.FullName;
        doctor.Email = dto.Email;
        doctor.Phone = dto.Phone;
        doctor.Title = dto.Title;
        doctor.YearsOfExperience = dto.YearsOfExperience;
        doctor.ClinicId = dto.ClinicId;

        await _repository.UpdateAsync(doctor);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var doctor = await _repository.GetByIdAsync(id);
        if (doctor is null) return false;

        await _repository.DeleteAsync(doctor);
        return true;
    }

    private static DoctorDto ToDto(Doctor doctor) => new()
    {
        Id = doctor.Id,
        FullName = doctor.FullName,
        Email = doctor.Email,
        Phone = doctor.Phone,
        Title = doctor.Title.ToString(),
        YearsOfExperience = doctor.YearsOfExperience,
        ClinicId = doctor.ClinicId,
        ClinicName = doctor.Clinic.Name
    };
}