namespace Hospital.DTOs;

public class GetPatientDto
{
    public string Pesel { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Sex { get; set; } = string.Empty;
    public List<GetPatientDtoAdmission> Admissions { get; set; } = null!;
    public List<GetPatientDtoBedAssignment> BedAssignments { get; set; } = null!;
}


public class GetPatientDtoAdmission
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public GetPatientDtoWard Ward { get; set; } = null!;
}

public class GetPatientDtoWard
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class GetPatientDtoBedAssignment
{
    public int Id { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public GetPatientDtoBed Bed { get; set; } = null!;
}

public class GetPatientDtoBed
{
    public int Id { get; set; }
    public GetPatientDtoBedType BedType { get; set; } = null!;
    public GetPatientDtoRoom Room { get; set; } = null!;
}

public class GetPatientDtoBedType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class GetPatientDtoRoom
{
    public string Id { get; set; } = string.Empty;
    public bool HasTv { get; set; }
    public GetPatientDtoWard Ward { get; set; } = null!;
}