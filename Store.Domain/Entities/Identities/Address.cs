using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace Store.Domain.Entities.Identities
{
    public class Address
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string FirstName { get; set; }
        [Required, MaxLength(100)]
        public string? LastName { get; set; }
        public string? Street { get; set; }
        [Required, MaxLength(100)]
        public string? City { get; set; }
        public string? ZipCode { get; set; }
        [Required, MaxLength(100)]
        public string? Country { get; set; }

        [ForeignKey("AppUser")]
        public  string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }


    }
}