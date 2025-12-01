using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.DTOs.AuthModels
{
    public class UserResponse
    {
        public string Displayname { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
    }
}
