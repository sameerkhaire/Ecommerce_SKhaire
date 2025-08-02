using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreLayer.DTO
{
    public class AuthenticationResponse
    {
        public Guid UserId { get; set; }
        public string? Email { get; set; }
        public string? PersonName { get; set; }
        public string? Gender { get; set; }
        public string? Token { get; set; }
        public bool IsSuccss { get; set; }
    }
    //public record AuthenticationResponse(Guid UserId,string?Email,string?PersonName,string?Gender,string?token,bool? IsSuccss);

}
