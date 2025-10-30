using Dapper;
using EntidadAPI.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EntidadAPI.Repositories
{
    public class PersonaNaturalRepository
    {
        private readonly string _connectionString;

        public PersonaNaturalRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<int> InsertPersonaNatural(PersonaNatural p)
        {
            using var conn = Connection;
            var parameters = new DynamicParameters();
            parameters.Add("@IdPersona", p.IdPersona);
            parameters.Add("@Nombres", p.Nombres);
            parameters.Add("@ApellidoPaterno", p.ApellidoPaterno);
            parameters.Add("@ApellidoMaterno", p.ApellidoMaterno);
            parameters.Add("@Edad", p.Edad);
            parameters.Add("@Sexo", p.Sexo);
            parameters.Add("@TipoDocumento", p.TipoDocumento);
            parameters.Add("@NumeroDocumento", p.NumeroDocumento);
            parameters.Add("@Email", p.Email);

            var result = await conn.QuerySingleAsync<int>(
                "sp_InsertPersonaNatural",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<IEnumerable<PersonaNatural>> GetAll()
        {
            using var conn = Connection;
            return await conn.QueryAsync<PersonaNatural>(
                "sp_GetAllPersonasNaturales",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<PersonaNatural> GetById(int id)
        {
            using var conn = Connection;
            return await conn.QuerySingleOrDefaultAsync<PersonaNatural>(
                "sp_GetPersonaNaturalById",
                new { IdNatural = id },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task Update(PersonaNatural p)
        {
            using var conn = Connection;
            var parameters = new DynamicParameters();
            parameters.Add("@IdNatural", p.IdNatural);
            parameters.Add("@Nombres", p.Nombres);
            parameters.Add("@ApellidoPaterno", p.ApellidoPaterno);
            parameters.Add("@ApellidoMaterno", p.ApellidoMaterno);
            parameters.Add("@Edad", p.Edad);
            parameters.Add("@Sexo", p.Sexo);
            parameters.Add("@TipoDocumento", p.TipoDocumento);
            parameters.Add("@NumeroDocumento", p.NumeroDocumento);
            parameters.Add("@Email", p.Email);

            await conn.ExecuteAsync(
                "sp_UpdatePersonaNatural",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }


        public async Task Delete(int id)
        {
            using var conn = Connection;
            await conn.ExecuteAsync(
                "sp_DeletePersonaNatural",
                new { IdNatural = id },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
