using Coink.Domain.Model;

namespace TCI.API.DataAccess.DataAccess.CRUD.Procesos.NroSolicitudDato
{
    // Se crea metodo de la tabla Cliente
    public class UserCore : IUserCore
    {
        // se accede a la base de datos de la tabla Cliente
        private readonly IUserRepository _repo;

        public UserCore(IUserRepository repo)
        {
            _repo = repo;
        }


        /// <summary>
        /// Método que crea registro
        /// </summary>
        /// <returns></returns>
        public Task<int> CreateAsync(CreateUserRequest request)
        {
            try
            {
                return _repo.CreateAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        /// <summary>
        /// Método que Cosnulta registro
        /// </summary>
        /// <returns></returns>
        public Task<List<UserResponse>> GetAsync()
        {
            try
            {
                return _repo.GetAllAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
