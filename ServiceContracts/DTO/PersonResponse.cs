using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
namespace ServiceContracts.DTO
{
    public class PersonResponse
    {
        public Guid PersonID { get; set; }
        public string? PersonName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public Guid? CountryID { get; set; }
        public string? CounrtyName { get; set; }
        public bool? ReceiveNewsLetters{ get; set; }
        public double? Age { get; set; }
    }

    public static class PersonExtensions
    {
        public static PersonResponse ToPersonResponse(this Person person)
        {
            return new PersonResponse()
            {
                PersonID = person.PersonID,
                PersonName = person.PersonName,
                DateOfBirth = person.DateOfBirth,
                Email = person.Email,
                Mobile = person.Mobile,
                CountryID = person.CountryID,
                Age = person.Age
            };
        }
    }
}
