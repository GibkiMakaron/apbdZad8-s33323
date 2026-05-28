using Hospital.DTOs;
using Hospital.Models;
using Hospital.Exceptions;
using Hospital.Data;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Services;

public class DbService(HospitalContext dbContext) : IDbService
{
    public async Task<List<GetPatientDto>> GetAllPatients(string? search = null)
    {
        return await dbContext
            .Patients
            .Where(p => search == null ||
                    (p.FirstName.Contains(search) ||
                     p.LastName.Contains(search)))
            .Select(p => new GetPatientDto
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female",
                Admissions = p.Admissions.Select(a => new GetPatientDtoAdmission
                {
                    Id = a.Id,
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate = a.DischargeDate,
                    Ward = new GetPatientDtoWard
                    {
                        Id = a.Ward.Id,
                        Name = a.Ward.Name,
                        Description = a.Ward.Description
                    }
                }).ToList(),
                BedAssignments = p.BedAssignments.Select(ba => new GetPatientDtoBedAssignment
                {
                    Id = ba.Id,
                    From = ba.From,
                    To = ba.To,
                    Bed = new GetPatientDtoBed
                    {
                        Id = ba.Bed.Id,
                        BedType = new GetPatientDtoBedType
                        {
                            Id = ba.Bed.BedType.Id,
                            Name = ba.Bed.BedType.Name,
                            Description = ba.Bed.BedType.Description
                        },
                        Room = new GetPatientDtoRoom
                        {
                            Id = ba.Bed.Room.Id,
                            HasTv = ba.Bed.Room.HasTv,
                            Ward = new GetPatientDtoWard
                            {
                                Id = ba.Bed.Room.Ward.Id,
                                Name = ba.Bed.Room.Ward.Name,
                                Description = ba.Bed.Room.Ward.Description
                            }
                        }
                    }
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task AssignBed(string pesel, AssignBedDto dto)
    {

        var patient = await dbContext
            .Patients
            .FirstOrDefaultAsync(x => x.Pesel == pesel) ??
            throw new NotFoundException("Patient not found");

        var bed = await dbContext
            .Beds
            .FirstOrDefaultAsync(b => b.BedType.Name == dto.BedType &&
                    b.Room.Ward.Name == dto.Ward &&
                    b.BedAssignments.All(ba =>
                            ba.From < dto.From ?
                            ba.To != null && dto.From >= ba.To :
                            dto.To != null && dto.To <= ba.From
                    )) ??
            throw new NotFoundException("Available bed not found");



        patient.BedAssignments.Add(
            new BedAssignment
            {
                PatientPesel = pesel,
                BedId = bed.Id,
                From = dto.From,
                To = dto.To,
            });

        await dbContext.SaveChangesAsync();
    }
}