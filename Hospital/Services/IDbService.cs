using Hospital.DTOs;

namespace Hospital.Services;

public interface IDbService
{
    Task<List<GetPatientDto>> GetAllPatients(string? search = null);
    Task AssignBed(string pesel, AssignBedDto dto);
}