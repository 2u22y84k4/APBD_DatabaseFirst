using APBD_DatabaseFirst.DTOs;
using APBD_DatabaseFirst.Models;

namespace APBD_DatabaseFirst.Services;

public interface IDbService
{ 
    Task<IEnumerable<GetPatientDto>> GetAllPatients(string? searchParam = null);
    Task AssignBed(string pesel, AssignBedDto dto);
}