using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace AuthAPI.Dtos
{
    public class CreateRoleDto
    {
        [Required(ErrorMessage = "Role Name is Requiered")]
        public string RoleName { get; set; } = null;
    }
}
