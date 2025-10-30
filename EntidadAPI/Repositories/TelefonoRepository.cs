using Dapper;
using EntidadAPI.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EntidadAPI.Repositories
{
    public class TelefonoRepository
    {
        private readonly string _connectionString;

        public TelefonoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<int> InsertTelefono(Telefono t)
        {
            using var conn = Connection;
            var parameters = new DynamicParameters();
            parameters.Add("@IdPersona", t.IdPersona);
            parameters.Add("@Numero", t.Numero);
            parameters.Add("@Tipo", t.Tipo);

            var result = await conn.QuerySingleAsync<int>(
                "sp_InsertTelefono",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<IEnumerable<Telefono>> GetAll()
        {
            using var conn = Connection;
            return await conn.QueryAsync<Telefono>(
                "sp_GetAllTelefonos",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Telefono>> GetByPersonaId(int idPersona)
        {
            using var conn = Connection;
            return await conn.QueryAsync<Telefono>(
                "sp_GetTelefonosByPersonaId",
                new { IdPersona = idPersona },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<Telefono> GetById(int id)
        {
            using var conn = Connection;
            return await conn.QuerySingleOrDefaultAsync<Telefono>(
                "sp_GetTelefonoById",
                new { IdTelefono = id },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task Update(Telefono t)
        {
            using var conn = Connection;
            await conn.ExecuteAsync(
                "sp_UpdateTelefono",
                t,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task Delete(int id)
        {
            using var conn = Connection;
            await conn.ExecuteAsync(
                "sp_DeleteTelefono",
                new { IdTelefono = id },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
