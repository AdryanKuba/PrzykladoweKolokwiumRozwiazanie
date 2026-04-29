namespace TEMPLATEKOLOKWIUM.DTOs;
public class CreateRentalDto
{
    public DateTime rentalDate { get; set; }
    public List<CreateMovieDto> movies { get; set; } = [];
}
