using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace ServiceContracts.DTO
{
    public class PersonAddRequest
    {
        [Required]
        public string? FirstName { get; set; }

        [Required]
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        [EmailAddress]
        [Required]
        public string? Email { get; set; }
        [Phone]
        [Required]
        public string? Mobile { get; set; }
        [Required]
        public Guid? CountryID { get; set; }

        public Person ToPerson()
        {
            return new Person()
            {
                PersonID = Guid.NewGuid(),
                PersonName = $"{this.FirstName} {this.LastName}",
                DateOfBirth = this.DateOfBirth,
                Email = this.Email,
                Mobile = this.Mobile,
                CountryID = this.CountryID,
                Age = this.DateOfBirth.HasValue ? Math.Round((DateTime.Now - this.DateOfBirth.Value).TotalDays / 365.25, 1) : null
            };
        }

    }
}
