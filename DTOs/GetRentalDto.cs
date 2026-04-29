namespace TEMPLATEKOLOKWIUM.DTOs;
public class GetRentalDto
{
    public int id { get; set; }
    public DateTime rentalDate { get; set; }
    public DateTime? returnDate { get; set; }
    public string status { get; set; } = string.Empty;
    public List<GetMovieDto> movies { get; set; } = [];
}