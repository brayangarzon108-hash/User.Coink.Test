using Coink.Domain.Model;
using Npgsql;
using System.Data;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace TCI.API.DataAccess.DataAccess.CRUD.Procesos.NroSolicitudDato
{
    // Se crea metodo de la tabla Cliente
    public class UserRepository : IUserRepository
    {
        // se accede a la base de datos de la tabla Cliente
        private readonly IConfiguration _configuration;

        public UserRepository(IConfiguration config)
        {
            _configuration = config;
        }

        /// <summary>
        /// Método que crea registro
        /// </summary>
        /// <returns></returns>
        public async Task<int> CreateAsync(CreateUserRequest r)
        {
            using var conn = new NpgsqlConnection(this._configuration["ConnectionStrings:Database"]);
            using var cmd = new NpgsqlCommand("sp_create_user", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("p_full_name", r.FullName);
            cmd.Parameters.AddWithValue("p_phone", r.Phone);
            cmd.Parameters.AddWithValue("p_address", r.Address);
            cmd.Parameters.AddWithValue("p_country_id", r.CountryId);
            cmd.Parameters.AddWithValue("p_department_id", r.DepartmentId);
            cmd.Parameters.AddWithValue("p_city_id", r.CityId);

            var outParam = new NpgsqlParameter("p_new_id", DbType.Int32)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outParam);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(outParam.Value);
        }

        /// <summary>
        /// Método que consulta registro
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserResponse>> GetAllAsync()
        {
            var result = new List<UserResponse>();

            using var conn = new NpgsqlConnection(this._configuration["ConnectionStrings:Database"]);
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_users()", conn);
            cmd.CommandType = CommandType.Text;

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(new UserResponse
                {
                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                    FullName = reader.GetString(reader.GetOrdinal("full_name")),
                    Phone = reader.GetString(reader.GetOrdinal("phone")),
                    Address = reader.GetString(reader.GetOrdinal("address")),
                    Country = reader.GetString(reader.GetOrdinal("country")),
                    Department = reader.GetString(reader.GetOrdinal("department")),
                    City = reader.GetString(reader.GetOrdinal("city"))
                });
            }

            return result;
        }
    }
}
