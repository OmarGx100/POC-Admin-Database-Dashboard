using ServiceContracts;
using Entities;
using ServiceContracts.DTO;
using Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using AutoFixture;
using EntityFrameworkCoreMock;
namespace Admin_Database_Dashboard_Tests
{
    public class PersonsServiceTests
    {
        private readonly IPersonContracts _personService;
        private readonly ApplicationDbContext _dbContext;
        private readonly IFixture _fixture;
        public PersonsServiceTests()
        {
            //var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            //    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            //    .Options;

            _fixture = new Fixture();
            // We can also use a Mocking framework like Moq to mock the DbContext and its DbSet properties.
            var peopleInitialData = new List<Person>() { };
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().Options;

            DbContextMock<ApplicationDbContext> dbContextMock = new DbContextMock<ApplicationDbContext>(options);
            dbContextMock.CreateDbSetMock(temp => temp.Persons, peopleInitialData);
            _dbContext = dbContextMock.Object;
            _personService = new PersonService(_dbContext);
        }


        #region AddPerson
        [Fact]
        // When PersonAddRequest is null, AddPerson should throw ArgumentNullException
        public async Task AddPerson_NullPersonAddRequest_ThrowsArgumentNullException()
        {
            // Arrange
            PersonAddRequest? personAddRequest = null;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _personService.AddPerson(personAddRequest));
        }

        [Fact]
        // When The FirstName property of PersonAddRequest is null,
        // AddPerson should throw ArgumentException
        public async Task AddPerson_NullFirstName_ThrowsArgumentException()
        {
            // Arrange
            PersonAddRequest personAddRequest = new PersonAddRequest
            {
                FirstName = null!,
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "",
                CountryID = Guid.NewGuid(),
                Mobile = "1234567890",

            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _personService.AddPerson(personAddRequest));
        }

        [Fact]
        // When a valid PersonAddRequest is provided,
        // AddPerson should return a PersonResponse with the same details
        public async Task AddPerson_ValidPersonAddRequest_ReturnsPersonResponse()
        {
            // Arrange
            PersonAddRequest personAddRequest = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "Omarmahmoudgx100@gmail.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()
            };
            // Act
            PersonResponse personResponse = await _personService.AddPerson(personAddRequest);
            // Assert
            Assert.NotNull(personResponse);
            Assert.Equal($"{personAddRequest.FirstName} {personAddRequest.LastName}" , personResponse.PersonName);
            Assert.Equal(personAddRequest.DateOfBirth, personResponse.DateOfBirth);
            Assert.Equal(personAddRequest.Email, personResponse.Email);
            Assert.Equal(personAddRequest.Mobile, personResponse.Mobile);
        }
        #endregion

        #region DeletePerson
        [Fact]
        // When a valid PersonID is provided,
        // DeletePerson should remove the person and return true
        public async Task DeletePerson_ValidPersonID_ReturnsTrue()
        {
            // Arrange
            PersonAddRequest personAddRequest = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "omarmahmoudgx100@gmail.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()

            };

            PersonResponse personResponse = await _personService.AddPerson(personAddRequest);
            Guid personID = personResponse.PersonID;
            // Act
            bool result = await _personService.DeletePerson(personID);
            // Assert
            Assert.True(result);

        }

        [Fact]
        // When an invalid PersonID is provided,
        // DeletePerson should return false
        public async Task DeletePerson_InvalidPersonID_ReturnsFalse()
        {
            // Arrange
            Guid invalidPersonID = Guid.NewGuid();
            // Act
            bool result = await _personService.DeletePerson(invalidPersonID);
            // Assert
            Assert.False(result);
        }

        [Fact]
        // When an empty PersonID is provided,
        // DeletePerson should return false
        public async Task DeletePerson_EmptyPersonID_ReturnsFalse()
        {
            // Arrange
            Guid emptyPersonID = Guid.Empty;
            // Act
            bool result = await _personService.DeletePerson(emptyPersonID);
            // Assert
            Assert.False(result);
        }

        [Fact]
        // When PersonID is null, DeletePerson should throw ArgumentNullException
        public async Task DeletePerson_NullPersonID_ThrowsArgumentNullException()
        {
            // Arrange
            Guid? personID = null;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _personService.DeletePerson(personID));
        }
        #endregion

        #region GetAllPeople
        [Fact]
        // When there are no people added,
        // GetAllPeople should return an empty list
        public async Task GetAllPeople_NoPeopleAdded_ReturnsEmptyList()
        {
            // Arrange
            // Act
            List<PersonResponse> people = await _personService.GetAllPeople();
            // Assert
            Assert.NotNull(people);
            Assert.Empty(people);
        }

        [Fact]
        // When people are added,
        // GetAllPeople should return a list of PersonResponse
        public async Task GetAllPeople_PeopleAdded_ReturnsListOfPersonResponse()
        {
            // Arrange
            PersonAddRequest personAddRequest1 = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "a@b.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()
            };
            PersonAddRequest personAddRequest2 = new PersonAddRequest
            {
                FirstName = "Jane",
                LastName = "Smith",
                DateOfBirth = new DateTime(1992, 2, 2),
                Email = "b@c.com",
                Mobile = "0987654321",
                CountryID = Guid.NewGuid()
            };
            await _personService.AddPerson(personAddRequest1);
            await _personService.AddPerson(personAddRequest2);
            // Act
            List<PersonResponse> people = await _personService.GetAllPeople();
            // Assert
            Assert.NotNull(people);
            Assert.Equal(2, people.Count);
            Assert.Contains(people, p => p.PersonName == "John Doe");
            Assert.Contains(people, p => p.PersonName == "Jane Smith");
        }
        #endregion

        #region GetPersonByPersonID
        [Fact]
        // When a valid PersonID is provided,
        // GetPersonByPersonID should return the corresponding PersonResponse
        public async Task GetPersonByPersonID_ValidPersonID_ReturnsPersonResponse()
        {
            // Arrange
            PersonAddRequest personAddRequest = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "a@b.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()
            };
            PersonResponse addedPerson = await _personService.AddPerson(personAddRequest);
            Guid personID = addedPerson.PersonID;

            // Act
            Assert.NotNull(personID);
            PersonResponse? personResponse = await _personService.GetPersonByPersonID(personID);
            // Assert
            Assert.NotNull(personResponse);
            Assert.Equal(addedPerson.PersonID, personResponse!.PersonID);
            Assert.Equal($"{personAddRequest.FirstName} {personAddRequest.LastName}", addedPerson.PersonName);
            Assert.Equal(addedPerson.DateOfBirth, personResponse.DateOfBirth);
            Assert.Equal(addedPerson.Email, personResponse.Email);
        }
        [Fact]
        // When an invalid PersonID is provided,
        // GetPersonByPersonID should return null
        public async Task GetPersonByPersonID_InvalidPersonID_ReturnsNull()
        {
            // Arrange
            Guid invalidPersonID = Guid.NewGuid();
            // Act
            PersonResponse? personResponse = await _personService.GetPersonByPersonID(invalidPersonID);
            // Assert
            Assert.Null(personResponse);
        }

        [Fact]
        // When an empty PersonID is provided,
        // GetPersonByPersonID should return null
        public async Task GetPersonByPersonID_EmptyPersonID_ReturnsNull()
        {
            // Arrange
            Guid emptyPersonID = Guid.Empty;
            // Act
            PersonResponse? personResponse = await _personService.GetPersonByPersonID(emptyPersonID);
            // Assert
            Assert.Null(personResponse);
        }

        [Fact]
        // When PersonID is null, GetPersonByPersonID should throw ArgumentNullException
        public async Task GetPersonByPersonID_NullPersonID_ThrowsArgumentNullException()
        {
            // Arrange
            Guid? personID = null;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _personService.GetPersonByPersonID(personID));
        }
        #endregion

        #region UpdatePerson
        [Fact]
        // When PersonUpdateRequest is null, UpdatePerson should throw ArgumentNullException
        public async Task UpdatePerson_NullPersonUpdateRequest_ThrowsArgumentNullException()
        {
            // Arrange
            PersonUpdateRequest? personUpdateRequest = null;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _personService.UpdatePerson(personUpdateRequest));
        }

        [Fact]
        // When a valid PersonUpdateRequest is provided,
        // UpdatePerson should return the updated PersonResponse
        public async Task UpdatePerson_ValidPersonUpdateRequest_ReturnsUpdatedPersonResponse()
        {
            // Arrange
            PersonAddRequest personAddRequest = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "a@b.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()
            };
            PersonResponse addedPerson = await _personService.AddPerson(personAddRequest);
            Assert.NotNull(addedPerson);
            PersonUpdateRequest personUpdateRequest = new PersonUpdateRequest
            {
                PersonID = addedPerson.PersonID,
                PersonName = "Jane Smith",
                DateOfBirth = new DateTime(1992, 2, 2),
                Email = "c@123mohamed.com",
                Mobile = "0987654321",
                CountryID = Guid.NewGuid(),
                CountryName = "Egypt"
            };

            // Act
            PersonResponse? updatedPerson = await _personService.UpdatePerson(personUpdateRequest);
            // Assert
            Assert.NotNull(updatedPerson);
            Assert.Equal(personUpdateRequest.PersonID, updatedPerson!.PersonID);
            Assert.Equal(personUpdateRequest.DateOfBirth, updatedPerson.DateOfBirth);
            Assert.Equal(personUpdateRequest.Email, updatedPerson.Email);
            Assert.Equal(personUpdateRequest.Mobile, updatedPerson.Mobile);
        }

        [Fact]
        // When an invalid PersonID is provided in PersonUpdateRequest,
        // UpdatePerson should return null
        public async Task UpdatePerson_InvalidPersonID_ReturnsNull()
        {
            // Arrange
            PersonUpdateRequest personUpdateRequest = new PersonUpdateRequest
            {
                PersonID = Guid.NewGuid(),
                PersonName = "Jane Smith",
                DateOfBirth = new DateTime(1992, 2, 2),
                Email = "a@b.Com",
                Mobile = "0987654321"
            };
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _personService.UpdatePerson(personUpdateRequest));
            
        }
        #endregion

        #region GetFilteredPeople
        [Fact]
        public async Task GetFilteredPeople_NoFilters_ReturnsAllPeople()
        {
            // Arrange
            PersonAddRequest personAddRequest1 = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "a.b@g.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()
                };
            PersonAddRequest personAddRequest2 = new PersonAddRequest
                {
                FirstName = "Jane",
                LastName = "Smith",
                DateOfBirth = new DateTime(1992, 2, 2),
                Email = "a.b@g.com",
                Mobile = "0987654321",
                CountryID = Guid.NewGuid()
                };
            await _personService.AddPerson(personAddRequest1);
            await _personService.AddPerson(personAddRequest2);

            // Act
            List<PersonResponse> people = await _personService.GetFilteredPersons(null, null);
            // Assert
            Assert.NotNull(people);
            Assert.Equal(2, people.Count);
        }

        [Fact]
        public async Task GetFilteredPeople_NameFilter_ReturnsMatchingPeople()
        {
            // Arrange
            PersonAddRequest personAddRequest1 = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "a.b@g.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()
            };
            PersonAddRequest personAddRequest2 = new PersonAddRequest
            {
                FirstName = "Jane",
                LastName = "Smith",
                DateOfBirth = new DateTime(1992, 2, 2),
                Email = "a.b@g.com",
                Mobile = "0987654321",
                CountryID = Guid.NewGuid()
            };

            await _personService.AddPerson(personAddRequest1);
            await _personService.AddPerson(personAddRequest2);
            // Act
            List<PersonResponse> people = await _personService.GetFilteredPersons(nameof(PersonResponse.PersonName), "Ja");
            // Assert
            Assert.NotNull(people);
            Assert.Single(people);
            Assert.Equal("Jane Smith", people[0].PersonName);
        }
        [Fact]
        public async Task GetFilteredPeople_EmailFilter_ReturnsMatchingPeople()
        {
            // Arrange
            PersonAddRequest personAddRequest1 = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "a.b@g.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()
            };
            PersonAddRequest personAddRequest2 = new PersonAddRequest
            {
                FirstName = "Jane",
                LastName = "Smith",
                DateOfBirth = new DateTime(1992, 2, 2),
                Email = "a.b@g.com",
                Mobile = "0987654321",
                CountryID = Guid.NewGuid()
            };

            await _personService.AddPerson(personAddRequest1);
            await _personService.AddPerson(personAddRequest2);
            // Act
            List<PersonResponse> people = await _personService.GetFilteredPersons(nameof(PersonResponse.Email), "a.b@g.com");
            // Assert
            Assert.NotNull(people);
            Assert.Equal(2, people.Count);
        }
        [Fact]
        public async Task GetFilteredPeople_InvalidFilterColumn_ReturnsEmptyList()
        {
            // Arrange
            PersonAddRequest personAddRequest1 = new PersonAddRequest
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1),
                Email = "hello@gmil.com",
                Mobile = "1234567890",
                CountryID = Guid.NewGuid()
            };

            await _personService.AddPerson(personAddRequest1);
            // Act
            List<PersonResponse> people = await _personService.GetFilteredPersons("InvalidColumn", "Value");
            // Assert
            Assert.NotNull(people);
            Assert.Empty(people);
        }

        #endregion
    }
    }
