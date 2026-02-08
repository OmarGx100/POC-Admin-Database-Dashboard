using ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using ServiceContracts.DTO;
using System.ComponentModel.DataAnnotations;
using Services.utils;
using Microsoft.EntityFrameworkCore;

namespace Services  
{
    public class PersonService : IPersonContracts
    {
        private readonly ApplicationDbContext _db;
        public PersonService(ApplicationDbContext personsDbContext)
        {
            _db = personsDbContext;
        }


        public async Task<PersonResponse> AddPerson(PersonAddRequest? personRequest)
        {
            if (personRequest == null)
            {
                throw new ArgumentNullException(nameof(personRequest), "PersonAddRequest cannot be null");
            }
            // Validate individual fields
            ValidationUtils.ModelValidation(personRequest);

            Person person = personRequest.ToPerson();
            await _db.Persons.AddAsync(person);
            await _db.SaveChangesAsync();

            return person.ToPersonResponse();
        }

        public async Task<bool> DeletePerson(Guid? personID)
        {
            if (personID == null)
                throw new ArgumentNullException("PersonID cannot be null or empty", nameof(personID));

            if (personID == Guid.Empty)
                return false;

            Person? person = await _db.Persons.FirstOrDefaultAsync(p => p.PersonID == personID);
            if (person == null)
                return false;

           _db.Persons.Remove(person);
           await  _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<PersonResponse>> GetAllPeople()
        {
            return await _db.Persons.Select(person => person.ToPersonResponse()).ToListAsync();
        }

        public async Task<PersonResponse?> GetPersonByPersonID(Guid? PeronID)
        {
            if(PeronID == null)
                throw new ArgumentNullException("PersonID cannot be null", nameof(PeronID));

            if ( PeronID == Guid.Empty)
                return null;

            Person? person = await _db.Persons.FirstOrDefaultAsync(p => p.PersonID == PeronID);
            if(person != null)
                return person.ToPersonResponse();
            return null;
        }

        public async Task<PersonResponse?> UpdatePerson(PersonUpdateRequest? personUpdateRequest)
        {
            if (personUpdateRequest == null)
                throw new ArgumentNullException(nameof(personUpdateRequest), "PersonUpdateRequest cannot be null");
            Person? matchingPerson = await _db.Persons.FirstOrDefaultAsync(temp => temp.PersonID == personUpdateRequest.PersonID);
            if (matchingPerson == null)
                throw new ArgumentException("Given person id does not exist");

            Person person = matchingPerson;
            // Update only the fields that are not null or default
            if (!string.IsNullOrWhiteSpace(personUpdateRequest.PersonName))
                person.PersonName = personUpdateRequest.PersonName;
            if (personUpdateRequest.DateOfBirth != default)
                person.DateOfBirth = personUpdateRequest.DateOfBirth;
            if (!string.IsNullOrWhiteSpace(personUpdateRequest.Email))
                person.Email = personUpdateRequest.Email;
            if (!string.IsNullOrWhiteSpace(personUpdateRequest.Mobile))
                person.Mobile = personUpdateRequest.Mobile;
            if (personUpdateRequest.CountryID != null && personUpdateRequest.CountryID != Guid.Empty)
                person.CountryID = personUpdateRequest.CountryID;
            _db.Persons.Update(person);
            await _db.SaveChangesAsync();
            return person.ToPersonResponse();

        }

        public async Task<List<PersonResponse>> GetFilteredPersons(string? filterBy, string? searchString)
        {
            List<PersonResponse> allPeople = await GetAllPeople();
            List<PersonResponse> matchingPeople = allPeople;
            if (string.IsNullOrWhiteSpace(filterBy) || string.IsNullOrWhiteSpace(searchString))
                return matchingPeople;

            // Perform case-insensitive search for both filterBy and searchString
            // we are going to allow onyl filterby name and email only
            switch (filterBy)
            {
                case nameof(PersonResponse.PersonName):
                    matchingPeople = allPeople.Where(p => p.PersonName != null && p.PersonName.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case nameof(PersonResponse.Email):
                    matchingPeople = allPeople.Where(p => p.Email != null && p.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;

                case nameof(PersonResponse.DateOfBirth):
                    matchingPeople = allPeople.Where(p => (p.DateOfBirth != null)?
                    p.DateOfBirth.Value.ToString("dd MMMM yyyy")
                    .Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)
                        .ToList();
                    break;
                default:
                    matchingPeople = new List<PersonResponse> { };
                    break;
            }
            return matchingPeople;
        }
    }
}
