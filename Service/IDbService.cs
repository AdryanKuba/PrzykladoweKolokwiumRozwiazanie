namespace TEMPLATEKOLOKWIUM.Service;
using TEMPLATEKOLOKWIUM.DTOs;
public interface IDbService
{
    public Task<GetClientDto> GetClientsAsync(int id);
    public Task CreateRental(int clientId, CreateRentalDto dto);
}