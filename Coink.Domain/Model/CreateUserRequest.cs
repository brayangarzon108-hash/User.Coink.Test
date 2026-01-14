using System.ComponentModel.DataAnnotations;

namespace Coink.Domain.Model
{
    public class CreateUserRequest
    {
        [Required, MinLength(3)]
        public string FullName { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }

        [Range(1, int.MaxValue)]
        public int CountryId { get; set; }

        [Range(1, int.MaxValue)]
        public int DepartmentId { get; set; }

        [Range(1, int.MaxValue)]
        public int CityId { get; set; }
    }
}
