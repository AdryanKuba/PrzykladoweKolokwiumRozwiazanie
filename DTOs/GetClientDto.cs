namespace TEMPLATEKOLOKWIUM.DTOs;
public class GetClientDto
{
    public string firstName { get; set; } = string.Empty;
    public string lastName { get; set; } = string.Empty;
    public List<GetRentalDto> rentals { get; set; } = [];
}
