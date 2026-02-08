using ServiceContracts.DTO;
using Microsoft.AspNetCore.Http;
namespace ServiceContracts
{
    /// <summary>
    /// Represents a service contract for managing countries Entity.
    /// </summary>
    public interface ICountriesService
    {
        /// <summary>
        /// Adds a new country object to the list of Countries.
        /// </summary>
        /// <param name="countryRequest">The country object to be added.</param>
        /// <returns>The added country object. including the newly generated Country ID</returns>
        Task<CountryResponse>AddCountry(CountryAddRequest? countryRequest);


        /// <summary>
        /// Returns all countries from the list of Countries.
        /// </summary>
        /// <returns>List of CountryResponse</returns>
        Task<List<CountryResponse>>GetAllCountries();

        /// <summary>
        /// Search For a country by country id
        /// </summary>
        /// <param name="countryID">The country id to search for</param>"
        /// <returns>CountryResponse object if found, null otherwise</returns
        Task<CountryResponse?> GetCountryByID(Guid? countryID);


        Task<int> UploadCountriesFromExcelFIle(IFormFile fromFIle);
    }

}
