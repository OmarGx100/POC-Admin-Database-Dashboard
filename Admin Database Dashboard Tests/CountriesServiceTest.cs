using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ServiceContracts;
using ServiceContracts.DTO;
using Services;
using Moq;
using EntityFrameworkCoreMock;
namespace Admin_Database_Dashboard_Tests
{
    public class CountriesServiceTest
    {
        private readonly ICountriesService _countriesService;
        private readonly ApplicationDbContext _dbContext;

        public CountriesServiceTest()
        {
            // Configure DbContext with InMemory provider for testing
            //var options = new DbContextOptionsBuilder<PersonsDbContext>()
            //    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            //    .Options;

            // We can also use a Mocking framework like Moq to mock the DbContext and its DbSet properties.
            var countriesInitialData = new List<Country>() { };
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            DbContextMock<ApplicationDbContext> dbContextMock = new DbContextMock<ApplicationDbContext>(options);

            ApplicationDbContext _dbContext = dbContextMock.Object;
            dbContextMock.CreateDbSetMock(temp => temp.Countries, countriesInitialData);
            _countriesService = new CountriesService(_dbContext);
        }
        public void Dispose()
        {
            _dbContext?.Dispose();
        }
        #region AddCountry
        [Fact]
        // When CountryAddRequest is null, AddCountry should throw ArgumentNullException
        public async Task AddCountry_NullCountryAddRequest_ThrowsArgumentNullException()
        {
            // Arrange
            CountryAddRequest? countryAddRequest = null;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _countriesService.AddCountry(countryAddRequest));
        }

        [Fact]
        // When The CountryName property of CountryAddRequest is null,
        // AddCountry should throw ArgumentException
        public async Task AddCountry_NullCountryName_ThrowsArgumentException()
        {
            // Arrange
            CountryAddRequest countryAddRequest = new CountryAddRequest
            {
                CountryName = null!,
            };
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _countriesService.AddCountry(countryAddRequest));
        }
        // When you provide valid CountryAddRequest object to AddCountry method,
        // it should return CountryResponse object having all properties
        [Fact]
        public async Task AddCountry_ValidCountryAddRequest_ReturnsCountryResponse()
        {
            // Arrange
            CountryAddRequest countryAddRequest = new CountryAddRequest
            {
                CountryName = "America",
            };
            // Act
            CountryResponse countryResponse = await _countriesService.AddCountry(countryAddRequest);
            // Assert
            Assert.NotNull(countryResponse);
            Assert.IsType<CountryResponse>(countryResponse);
            Assert.Equal(countryAddRequest.CountryName, countryResponse.CountryName);
            Assert.IsType<Guid>(countryResponse.CountryID); // Assuming CountryID is a positive integer

        }


        [Fact]
        // When The CountryName property of CountryAddRequest is duplicate,
        // AddCountry should throw ArgumentException
        public async Task AddCountry_DuplicateCountryName_ThrowsArgumentException()
        {
            // Arrange
            CountryAddRequest countryAddRequest1 = new CountryAddRequest
            {
                CountryName = "Moroco",
            };
            CountryAddRequest countryAddRequest2 = new CountryAddRequest
            {
                CountryName = "Moroco",
            };
            // Act
            await _countriesService.AddCountry(countryAddRequest1);
            // Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _countriesService.AddCountry(countryAddRequest2));
        }

        #endregion

        #region GetAllCountries
        [Fact]
        // GetAllCountries should return empty list when there are no countries
        public async Task GetAllCountries_NoCountries_ReturnsEmptyList()
        {
            // Arrange
            // Act
            List<CountryResponse> countries = await _countriesService.GetAllCountries();
            // Assert
            Assert.NotNull(countries);
            Assert.IsType<List<CountryResponse>>(countries);
            Assert.Empty(countries);
        }

        [Fact]

        // GetAllCountries should return list of countries when there are some countries
        public async Task GetAllCountries_SomeCountries_ReturnsListOfCountries()
        {
            // Arrange
            CountryAddRequest countryAddRequest1 = new CountryAddRequest
            {
                CountryName = "Egypt",
            };
            CountryAddRequest countryAddRequest2 = new CountryAddRequest
            {
                CountryName = "India",
            };
            await _countriesService.AddCountry(countryAddRequest1);
            await _countriesService.AddCountry(countryAddRequest2);
            // Act
            List<CountryResponse> countries = await _countriesService.GetAllCountries();
            // Assert
            Assert.NotNull(countries);
            Assert.IsType<List<CountryResponse>>(countries);
            Assert.Equal(2, countries.Count);

        }
        #endregion

        #region GetCountryByID
        [Fact]
        // When a valid countryID is provided, GetCountryByID should return the corresponding CountryResponse
        public async Task GetCountryByID_ValidCountryID_ReturnsCountryResponse()
        {
            // Arrange
            CountryAddRequest countryAddRequest = new CountryAddRequest
            {
                CountryName = "Egypt",
            };
            CountryResponse addedCountry = await _countriesService.AddCountry(countryAddRequest);
            Guid countryID = addedCountry.CountryID;
            CountryAddRequest countryAddRequest2 = new CountryAddRequest
            {
                CountryName = "India",
            };
            CountryResponse addedCountry2 = await _countriesService.AddCountry(countryAddRequest2);
            // Act
            CountryResponse? countryResponse = await _countriesService.GetCountryByID(countryID);
            // Assert
            Assert.NotNull(countryResponse);
            Assert.IsType<CountryResponse>(countryResponse);
            Assert.Equal(addedCountry.CountryID, countryResponse!.CountryID);
            Assert.Equal(addedCountry.CountryName, countryResponse.CountryName);
        }

        [Fact]
        // When an invalid countryID is provided, GetCountryByID should return null
        public async Task GetCountryByID_InvalidCountryID_ReturnsNull()
        {
            // Arrange
            Guid invalidCountryID = Guid.NewGuid();
            // Act
            CountryResponse? countryResponse = await _countriesService.GetCountryByID(invalidCountryID);
            // Assert
            Assert.Null(countryResponse);
        }


        [Fact]
        // When an empty countryID is provided, GetCountryByID should return null
        public async Task GetCountryByID_EmptyCountryID_ReturnsNull()
        {
            // Arrange
            Guid emptyCountryID = Guid.Empty;
     
            // Act&Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _countriesService.GetCountryByID(emptyCountryID));
        }

        [Fact]
        // When CountryID is null, GetCountryByID should throw ArgumentNullException
        public async Task GetCountryByID_NullCountryID_ThrowsArgumentNullException()
        {
            // Arrange
            Guid? nullCountryID = null;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _countriesService.GetCountryByID(nullCountryID));
        }
            #endregion
    }
}
