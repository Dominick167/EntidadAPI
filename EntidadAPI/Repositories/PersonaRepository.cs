using Dapper;
using EntidadAPI.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EntidadAPI.Repositories
{
    public class PersonaRepository
    {
        private readonly string _connectionString;

        public PersonaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<int> InsertPersona(Persona p)
        {
            using var conn = Connection;
            var parameters = new DynamicParameters();
            parameters.Add("@TipoPersona", p.TipoPersona);

            var result = await conn.QuerySingleAsync<int>(
                "sp_InsertPersona", 
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        internal async Task<int> InsertPersona(string v)
        {
            throw new NotImplementedException();
        }
    }
}
