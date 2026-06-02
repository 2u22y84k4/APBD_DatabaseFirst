using APBD_DatabaseFirst.Models;

namespace APBD_DatabaseFirst.DTOs;

public class AssignBedDto
{
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public string BedType { get; set; }
    public string Ward { get; set; }
    
}