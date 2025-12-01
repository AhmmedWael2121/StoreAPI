using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.DTOs.AuthModels
{
    public class AddressDto
    {
        public string FirstName { get; set; }
        [Required, MaxLength(100)]
        public string? LastName { get; set; }
        public string? Street { get; set; }
        [Required, MaxLength(100)]
        public string? City { get; set; }
        public string? ZipCode { get; set; }
        [Required, MaxLength(100)]
        public string? Country { get; set; }
    }
}
