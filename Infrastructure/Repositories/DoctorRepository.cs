using Application.Responses;
using Domain.Filters;
using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DoctorRepository(AppDbContext context) : IDoctorRepository
{
    private readonly AppDbContext _context = context;
    public async Task<bool> AddDoctorAsync(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        var create = await _context.SaveChangesAsync();
        return create > 0;
    }

    public async Task<Doctor?> GetDoctorAsync(int id)
    {
        return await _context.Doctors.FindAsync(id);
    }

    public async Task<PagedResult<Doctor>> GetDoctorsAsync(DoctorFilter filter)
    {
        var query = _context.Doctors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
            query = query.Where(d => d.FullName.ToLower().Contains(filter.FullName.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Specialty))
            query = query.Where(d => d.Specialty.ToLower().Contains(filter.Specialty.ToLower()));

        if(filter.Hiredat is not null)
            query = query.Where(d => d.HireDat == filter.Hiredat);
        
        if(filter.IsActive is not null)
            query = query.Where(d => d.IsActive == filter.IsActive);

        var totalCount = await query.CountAsync();

        var items = await query 
            .OrderBy(d => d.Id)
            .Skip((filter.Page -1 ) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
        
        return new PagedResult<Doctor>
        {
            Data = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> PatchDoctorAsync(Doctor doctor)
    {
        _context.Entry(doctor).Property(d => d.IsActive).IsModified = true;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateDoctorAsync(Doctor doctor)
    {
        _context.Doctors.Update(doctor);
        return await _context.SaveChangesAsync() > 0;
    }
}
