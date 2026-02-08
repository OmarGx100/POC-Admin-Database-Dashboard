using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceContracts.DTO;
namespace ServiceContracts
{
    public interface IPersonContracts
    {
        /// <summary>
        /// Adds a new person to and existing list of people
        /// </summary>
        /// <param name="personRequest"></param>
        /// <returns>PersonResponse Filled in with a newly generated personID</returns>
        Task<PersonResponse> AddPerson(PersonAddRequest? personRequest);


        /// <summary>
        /// Delete Person based on the provided PersonID from the existing list of people
        /// </summary>
        /// <param name="personID">Guid PersonID that is going to be deleted</param>
        /// <returns>True if the Person is successfully deleted, flase other wise</returns>
        Task<bool> DeletePerson(Guid? personID);

        /// <summary>
        /// Gets all the people from the existing list of people
        /// </summary>
        /// <returns>List of PersonResponse</returns>
        Task<List<PersonResponse>> GetAllPeople();


        /// <summary>
        /// Gets a person based on the provided PersonID from the existing list of people
        /// </summary>
        /// <param name="PeronID">PersonID to be retrived from the list</param>
        /// <returns>PersonResponse if PersonID exists in the _people list</returns>
        Task<PersonResponse?> GetPersonByPersonID(Guid? PeronID);


        /// <summary>
        /// Updates an existing person based on the provided PersonID
        /// </summary>
        /// <param name="personUpdateRequest">PersonUpdateRequest object containing the updated details</param>
        /// <returns>Updated PersonResponse if PersonID exists in the _people list</returns>
        Task<PersonResponse?> UpdatePerson(PersonUpdateRequest? personUpdateRequest);


        ///<summary>
        /// Gets Matching people based on the provided search criteria, and column name
        /// </summary> 
        /// <param name="searchBy">Column name to be searched</param>
        /// <param name="searchString">Search criteria</param>
        /// <returns>List of PersonResponse if any matches found based on the search criteria</returns>
        Task<List<PersonResponse>> GetFilteredPersons(string? searchBy, string? searchString);
    }
}
