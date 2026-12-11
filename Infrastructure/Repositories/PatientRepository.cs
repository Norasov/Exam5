using Application.Responses;
using Domain.Filters;
using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PatientRepository(AppDbContext context) : IPatientRepository
{
    private readonly AppDbContext _context = context;
    public async Task<bool> AddPatientAsync(Patient patient)
    {
        _context.Patients.Add(patient);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Patient?> GetPatientAsync(int id)
    {
        return await _context.Patients.FindAsync(id);
    }

    public async Task<PagedResult<Patient>> GetPatientsAsync(PatientFilter filter)
    {
        var query = _context.Patients.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
            query = query.Where(p => p.FullName.ToLower().Contains(filter.FullName.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Phone))
            query = query.Where(p => p.Phone.ToLower().Contains(filter.Phone.ToLower()));

        if(filter.BirthDate is not null)
            query = query.Where(p => p.BirthDate == filter.BirthDate);

        if(filter.IsActive is not null)
            query = query.Where(p => p.IsActive == filter.IsActive);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((filter.Page -1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Patient>
        {
            Data = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> PatchPatientAsync(Patient patient)
    {
        _context.Entry(patient).Property(p => p.IsActive).IsModified = true;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> PhoneExistsAsync(string phone, int? excludeId = null)
    {
        return await _context.Patients
        .AnyAsync(p => p.Phone == phone && (excludeId == null || p.Id != excludeId));
    }

    public async Task<bool> UpdatePatientAsync(Patient patient)
    {
        _context.Patients.Update(patient);
        return await _context.SaveChangesAsync() > 0;
    }
}