using Dapper;
using EntidadAPI.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EntidadAPI.Repositories
{
    public class PersonaJuridicaRepository
    {
        private readonly string _connectionString;

        public PersonaJuridicaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<int> InsertPersonaJuridica(PersonaJuridica p)
        {
            using var conn = Connection;
            var parameters = new DynamicParameters();
            parameters.Add("@IdPersona", p.IdPersona);
            parameters.Add("@RazonSocial", p.RazonSocial);
            parameters.Add("@Email", p.Email);

            var result = await conn.QuerySingleAsync<int>(
                "sp_InsertPersonaJuridica",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<IEnumerable<PersonaJuridica>> GetAll()
        {
            using var conn = Connection;
            return await conn.QueryAsync<PersonaJuridica>(
                "sp_GetAllPersonasJuridicas",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<PersonaJuridica?> GetById(int id)
        {
            using var conn = Connection;
            return await conn.QuerySingleOrDefaultAsync<PersonaJuridica>(
                "sp_GetPersonaJuridicaById",
                new { IdJuridica = id },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task Update(PersonaJuridica p)
        {
            using var conn = Connection;
            var parameters = new DynamicParameters();
            parameters.Add("@IdJuridica", p.IdJuridica);
            parameters.Add("@RazonSocial", p.RazonSocial);
            parameters.Add("@Email", p.Email);

            await conn.ExecuteAsync(
                "sp_UpdatePersonaJuridica",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task Delete(int id)
        {
            using var conn = Connection;
            await conn.ExecuteAsync(
                "sp_DeletePersonaJuridica",
                new { IdJuridica = id },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
