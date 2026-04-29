namespace TEMPLATEKOLOKWIUM.Service;
using TEMPLATEKOLOKWIUM.Exceptions;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using TEMPLATEKOLOKWIUM.DTOs;
using Microsoft.VisualBasic;
using Microsoft.AspNetCore.Http.HttpResults;

public class DBService : IDbService
{
    private readonly IConfiguration _configuration;
    public DBService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task CreateRental(int clientId, CreateRentalDto dto)
    {
        var createRentalQuery = """
        insert into Rental
        values(@rentalDate, @returnDate, @customerId, @statusId)
        select @@IDENTITY
        """;
        var createRentalItemQuery = """
        insert into Rental_Item
        values(@rentalId, @movieId, @Price)
        """;
        var getMovieIdQuery = """
        select movie_id
        from movie
        where title = @movieTitle;
        """;
        var checkCustomerQuery = """
        select 1 from customer where customer.customer_id = @customerId;
        """;

        await using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
	    await connection.OpenAsync();
	    
	    await using var transaction = await connection.BeginTransactionAsync();
        
	    await using var command = new SqlCommand();
	    command.Connection = connection;
	    command.Transaction = transaction as SqlTransaction;

        try
        {
            command.Parameters.Clear();
            command.CommandText = checkCustomerQuery;
            command.Parameters.AddWithValue("@customerId", clientId);
            var customerId = await command.ExecuteScalarAsync();
            if(customerId is null)
            {
                throw new NotFoundException("Nie znaleziono uzytkownika");
            }
            command.Parameters.Clear();
            command.CommandText = createRentalQuery;
            command.Parameters.AddWithValue("@rentalDate", dto.rentalDate);
            command.Parameters.AddWithValue("@returnDate", DBNull.Value);
            command.Parameters.AddWithValue("@customerId", customerId);
            command.Parameters.AddWithValue("@statusId" ,1);

            var rental = await command.ExecuteScalarAsync();
             if(rental == null)
            {
                throw new NotFoundException("Nie udalo sie stworzyc wypozyczenia");
            }

            var rentalId = Convert.ToInt32(rental);
           foreach (var movie in dto.movies)
            {
              command.Parameters.Clear();
              command.CommandText = getMovieIdQuery;
              command.Parameters.AddWithValue("@movieTitle", movie.title);
              var movieObject =await command.ExecuteScalarAsync();
            if(movieObject is null)
                {
                    throw new NotFoundException("Taki film nie istnieje");
                }
                var movieId = Convert.ToInt32(movieObject);
                command.Parameters.Clear();
                command.CommandText = createRentalItemQuery;
                command.Parameters.AddWithValue("@price", movie.rentalPrice);
                command.Parameters.AddWithValue("@rentalID", rentalId);
                command.Parameters.AddWithValue("@movieId", movieId);
                await command.ExecuteNonQueryAsync();
            }
            await transaction.CommitAsync(); 
        } catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }

    }

    public async Task<GetClientDto> GetClientsAsync(int id)
    {
        var query = """
        select first_name, last_name, rental.rental_id, rental_date, return_date, status.name, movie.title, rental_item.price_at_rental
        from customer
        join rental on customer.customer_id  = rental.customer_id
        join status on status.status_id = rental.status_id
        join rental_item on rental_item.rental_id = rental.rental_id
        join movie on rental_item.movie_id = movie.movie_id
        where customer.customer_id = @id;
        """;

        await using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        await connection.OpenAsync();

        await using var command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = query;
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync();
        GetClientDto? res = null;
        while (await reader.ReadAsync())
        {
            if (res is null)
            {
                res = new GetClientDto(){
                    firstName = reader.GetString(0),
                    lastName = reader.GetString(1),
                   rentals = new List<GetRentalDto>()
                };
            }
            var rentalId = reader.GetInt32(2);
            var rental = res.rentals.FirstOrDefault(e => e.id == rentalId);
            if (rental is null)
            {
                rental = new GetRentalDto()
                {
                    id = rentalId,
                    rentalDate = reader.GetDateTime(3),
                    returnDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                    status = reader.GetString(5),
                    movies = new List<GetMovieDto>()
                };
                res.rentals.Add(rental);
            }
            rental.movies.Add(new GetMovieDto()
            {
                title = reader.GetString(6),
                priceAtRental = reader.GetDecimal(7)
            });
        }
        if(res is null)
        {
            throw new NotFoundException("Nie znaleziono rekordu");
        }
        return res;
    }
    
}