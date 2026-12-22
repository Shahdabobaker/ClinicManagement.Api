using ClinicManagement.Api.Data;
using ClinicManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Repositories;

public interface IDoctorRepository : IGenericRepository<Doctor>
{
    Task<IEnumerable<Doctor>> GetAllWithClinicAsync();
    Task<Doctor?> GetByIdWithClinicAsync(int id);
}

public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
{
    private readonly ClinicDbContext _context;

    public DoctorRepository(ClinicDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync()
    {
        return await _context.Set<Doctor>()
            .AsNoTracking()
            .Include(d => d.Clinic)
            .ToListAsync();
    }

    public async Task<Doctor?> GetByIdWithClinicAsync(int id)
    {
        return await _context.Set<Doctor>()
            .AsNoTracking()
            .Include(d => d.Clinic)
            .FirstOrDefaultAsync(d => d.Id == id);
    }
}