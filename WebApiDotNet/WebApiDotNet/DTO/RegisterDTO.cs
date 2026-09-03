using System.ComponentModel.DataAnnotations;

namespace WebApiDotNet.DTO
{
    public class RegisterDTO
    {
        [Required]
        public string  userName{ get; set; }
        [Required]
        public string  Password{ get; set; }
        [Required]
        public string  Email{ get; set; }
    }
}
