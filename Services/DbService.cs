using APBD_DatabaseFirst.Data;
using APBD_DatabaseFirst.DTOs;
using APBD_DatabaseFirst.Exceptions;
using APBD_DatabaseFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_DatabaseFirst.Services;

public class DbService(ApbdContext db) : IDbService
{
    public async Task<IEnumerable<GetPatientDto>> GetAllPatients(string? searchParam = null)
    {
        var patients = await db.Patients
            .Include(p => p.Admissions)
            .ThenInclude(a => a.Ward)
            .Include(p => p.BedAssignments)
            .ThenInclude(ba => ba.Bed)
            .ThenInclude(b => b.BedType)
            .Include(p => p.BedAssignments)
            .ThenInclude(ba => ba.Bed)
            .ThenInclude(b => b.Room)
            .ThenInclude(r => r.Ward)
            .ToListAsync();

        if (!string.IsNullOrEmpty(searchParam))
        {
            return patients.Where(p => p.FirstName.Contains(searchParam) || p.LastName.Contains(searchParam))
                .Select(GetPatientDto.From);
        }
        
        return patients
            .Select(GetPatientDto.From);
    }

    public async Task AssignBed(string pesel, AssignBedDto dto)
    {
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Pesel == pesel);
        if (patient == null)
        {
            throw new NotFoundException($"Patient not found for pesel: {pesel}");
        }
        
        var bed = await db.Beds
            .Where(b => b.BedType.Name == dto.BedType && 
                        b.Room.Ward.Name == dto.Ward &&
                        !b.BedAssignments.Any(a =>
                            a.From < (dto.To ?? DateTime.MaxValue) &&
                            (a.To == null || a.To > dto.From)
                        ))
            .FirstOrDefaultAsync();
        
        if(bed is null) 
        {
            throw new NotFoundException("Bed not found");
        }
        
        var transaction =  await db.Database.BeginTransactionAsync();
        try
        {
            var assign = new BedAssignment()
            {
                PatientPeselNavigation = patient,
                Bed = bed,
                From = dto.From,
                To = dto.To,
            };
            await db.BedAssignments.AddAsync(assign);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}