using Coink.Domain.Model;

namespace TCI.API.DataAccess.DataAccess.CRUD.Procesos.NroSolicitudDato
{
    public interface IUserRepository
    {

        /// <summary>
        /// Método que crea registro
        /// </summary>
        /// <returns></returns>
        Task<int> CreateAsync(CreateUserRequest request);

        /// <summary>
        /// Método que consulta registro
        /// </summary>
        /// <returns></returns>
        Task<List<UserResponse>> GetAllAsync();
    }
}
