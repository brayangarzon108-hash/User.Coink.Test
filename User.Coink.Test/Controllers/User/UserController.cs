using Coink.Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TCI.API.DataAccess.DataAccess.CRUD.Procesos.NroSolicitudDato;


namespace TCI.API.Principal.Controllers.CRUD.ActivosO.Avaluos
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    //[Authorize]
    public class UserController : ControllerBase
    {

        private readonly ILogger<UserController> _logger;
        private readonly IUserCore _avCore;

        public UserController(ILogger<UserController> logger, IUserCore avCore)
        {
            _logger = logger;
            _avCore = avCore;
        }

        /// <summary>
        /// Register User and Password
        /// </summary>
        /// <param name="data">UserRequest</param>
        /// <returns>bool</returns>
        [HttpPost]
        public async Task<ActionResult<string>> Post([FromBody]CreateUserRequest data)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest("Registrar todos los campos obligatorios.");

                var result = await _avCore.CreateAsync(data);

                return Ok(new { UserId = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return BadRequest(ex.ToString());
            }
        }

        /// <summary>
        /// Consult User
        /// </summary>
        /// <returns>bool</returns>
        [HttpGet]
        public async Task<ActionResult<List<UserResponse>>> Get()
        {
            try
            {
                var result = await _avCore.GetAsync();

                return Ok(new { UserId = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return BadRequest(ex.ToString());
            }
        }
    }
}
