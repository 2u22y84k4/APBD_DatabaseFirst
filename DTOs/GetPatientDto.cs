using APBD_DatabaseFirst.Models;

namespace APBD_DatabaseFirst.DTOs;

public class GetPatientDto
{
    public string Pesel { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public string Sex { get; set; }
    public IEnumerable<AdmissionDto> Admissions { get; set; }
    public IEnumerable<BedAssignmentDto> BedAssignments { get; set; }

    public static GetPatientDto From(Patient patient) => new GetPatientDto
    {
        Pesel = patient.Pesel,
        FirstName = patient.FirstName,
        LastName = patient.LastName,
        Age = patient.Age,
        Sex = patient.Sex ? "M" : "F",
        Admissions = patient.Admissions.Select(AdmissionDto.From),
        BedAssignments = patient.BedAssignments.Select(BedAssignmentDto.CreateFrom)
    };
}

public class AdmissionDto
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public WardDto Ward { get; set; }

    public static AdmissionDto From(Admission admission) => new AdmissionDto
    {
        Id = admission.Id,
        AdmissionDate = admission.AdmissionDate,
        DischargeDate = admission.DischargeDate,
        Ward = WardDto.From(admission.Ward)
    };
}

public class WardDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public static WardDto From(Ward ward) => new WardDto
    {
        Id = ward.Id,
        Name = ward.Name,
        Description = ward.Description
    };
}

public class BedAssignmentDto
{
    public int Id { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public BedDto Bed { get; set; }

    public static BedAssignmentDto CreateFrom(BedAssignment bedAssignment) => new BedAssignmentDto
    {
        Id = bedAssignment.Id,
        From = bedAssignment.From,
        To = bedAssignment.To,
        Bed = BedDto.From(bedAssignment.Bed)
    };
}

public class BedDto
{
    public int Id { get; set; }
    public BedTypeDto BedType { get; set; }
    public RoomDto Room { get; set; }

    public static BedDto From(Bed bed) => new BedDto
    {
        Id = bed.Id,
        BedType = BedTypeDto.From(bed.BedType),
        Room = RoomDto.From(bed.Room)
    };
}

public class BedTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public static BedTypeDto From(BedType bedType) => new BedTypeDto
    {
        Id = bedType.Id,
        Name = bedType.Name,
        Description = bedType.Description
    };
}

public class RoomDto
{
    public string Id { get; set; }
    public bool HasTv { get; set; }
    public WardDto Ward { get; set; }

    public static RoomDto From(Room room) => new RoomDto
    {
        Id = room.Id,
        HasTv = room.HasTv,
        Ward = WardDto.From(room.Ward)
    };
}