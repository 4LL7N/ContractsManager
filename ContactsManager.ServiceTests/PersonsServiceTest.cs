using AutoFixture;
using Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using RepositoryContracts;
using Serilog;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services;
using System.Linq.Expressions;
using Xunit.Abstractions;
namespace CRUDTests
{
    public class PersonsServiceTest
    {
        private readonly IPersonsGetterService _personsGetterService;
        //private readonly ICountriesService _countriesService;
        private readonly IPersonsAdderService _personsAdderService;
        private readonly IPersonsDeleterService _personsDeleterService;
        private readonly IPersonsUpdaterService _personsUpdaterService;
        private readonly IPersonsSorterService _personsSorterService;

        private readonly IPersonsRepository _personsRepository;
        private readonly Mock<IPersonsRepository> _personsRepositoryMock;


        private readonly ITestOutputHelper _testoutputHelper;
        private readonly IFixture _fixture;
        public PersonsServiceTest(ITestOutputHelper testOutputHelper)
        {
            //without mock
            //_countriesService = new CountriesService(new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid().ToString())
            //.Options));
            //_personService = new PersonsService(new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid().ToString())
            //.Options),_countriesService);

            //with mock
            //var countriesIntialData = new List<Country>() { };
            //var personsInitialData = new List<Person>() { };
            //DbContextMock<ApplicationDbContext> dbContextMock = new DbContextMock<ApplicationDbContext>(new DbContextOptionsBuilder<ApplicationDbContext>().Options);

            //var dbContext = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().Options);

            //mocking ApplicationDbContext
            //ApplicationDbContext dbContext = dbContextMock.Object;
            //dbContextMock.CreateDbSetMock(temp => temp.Countries, countriesIntialData);
            //dbContextMock.CreateDbSetMock(temp => temp.Persons, personsInitialData);

            //mocking PersonsRepository
            _personsRepositoryMock = new Mock<IPersonsRepository>();
            _personsRepository = _personsRepositoryMock.Object;

            //mocking CountriesService from ApplicationDbContext
            //_countriesService = new CountriesService(dbContext);



            //mocking PersonsService from ApplicationDbContext
            //_personService = new PersonsService(dbContext,_countriesService);

            var dignosticContextMock = new Mock<IDiagnosticContext>();
            var loggerMock = new Mock<ILogger<PersonsGetterService>>();

            //mocking PersonsService with mock PersonsRepository
            _personsGetterService = new PersonsGetterService(_personsRepository, loggerMock.Object, dignosticContextMock.Object);
            _personsAdderService = new PersonsAdderService(_personsRepository, loggerMock.Object, dignosticContextMock.Object);
            _personsUpdaterService = new PersonsUpdaterService(_personsRepository, loggerMock.Object, dignosticContextMock.Object);
            _personsDeleterService = new PersonsDeleterService(_personsRepository, loggerMock.Object, dignosticContextMock.Object);
            _personsSorterService = new PersonsSorterService(_personsRepository, loggerMock.Object, dignosticContextMock.Object);



            _testoutputHelper = testOutputHelper;
            _fixture = new Fixture();
            // Remove ThrowingRecursionBehavior

            //_fixture.Behaviors
            //    .OfType<ThrowingRecursionBehavior>()
            //.ToList()
            //.ForEach(b => _fixture.Behaviors.Remove(b));

            // Add OmitOnRecursionBehavior
            //_fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        #region AddPerons
        [Fact]
        // When we suplly null value as PersonAddRequest, it should throw ArgumentNullException
        public async Task AddPerson_NullPerson_ToBeArgumentNullException()
        {
            //Arrange
            PersonAddRequest? request = null;

            //Act
            //Assert
            //before fluent assertions
            //await Assert.ThrowsAsync<ArgumentNullException>(async() => 
            //{
            //    await _personService.AddPerson(request);

            //});

            //after fluent assertions
            Func<Task> action = (async () =>
            {
                await _personsAdderService.AddPerson(request);

            });
            await action.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        // When we suplly PersonAddRequest with required value as null, it should throw ArgumentException
        public async Task AddPerson_PersonNameNull_ToBeArgumentNullException()
        {
            //Arrange
            PersonAddRequest? request = _fixture.Build<PersonAddRequest>()
                .With(temp => temp.PersonName, null as string)
                .Create();

            Person person = request.ToPerson();

            _personsRepositoryMock.Setup(temp => temp.AddPerson(It.IsAny<Person>()))
                .ReturnsAsync(person);

            //Act
            //Assert
            //before fluent assertions
            //await Assert.ThrowsAsync<ArgumentException>(async () =>
            //{
            //    await _personService.AddPerson(request);

            //});

            //after fluent assertions
            Func<Task> action = (async () =>
            {
                await _personsAdderService.AddPerson(request);
            }); 
            await action.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        // When we suplly proper person details, it shouild insert the person into the persons list
        // and it should return PersonRespons with newly generated person id
        public async Task AddPerson_FullPersonDatils_ToBeSuccessful()
        {
            //Arrange

            //without auto fixture, manually creating object
            //PersonAddRequest? request = new PersonAddRequest() {
            //    PersonName = "Person",
            //    Email ="Email@email.email",
            //    Address = "Addres",
            //    CountryID = Guid.NewGuid(),
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};

            //with auto fixutre
            //PersonAddRequest? request = _fixture.Create<PersonAddRequest>();
            //need customized value for email
            PersonAddRequest? request = _fixture.Build<PersonAddRequest>()
                .With(temp =>  temp.Email,"test@test.test")
                .Create();

            Person person = request.ToPerson();
            PersonResponse person_response_excpected = person.ToPersonResponse();
            //If we supply any argument value to the AddPerson method, it should return the same return value
            _personsRepositoryMock.Setup(temp => temp.AddPerson(It.IsAny<Person>()))
                .ReturnsAsync(person);

            //Act
            // after mocking this will coll mock method instead of real method from PersonsRepository
            PersonResponse response_from_adding_person =await _personsAdderService.AddPerson(request);
            person_response_excpected.PersonID = response_from_adding_person.PersonID;
            //best practice is to not call or test more than one method in a single test method, so after mock we should not call GetAllPersons() method here
            //List<PersonResponse> response_from_Geting_AllPerosn =await _personService.GetAllPersons();

            //Assert

            //before fluent assertions
            //Assert.True(response_from_adding_person.PersonID != Guid.Empty);
            //Assert.Contains(response_from_adding_person, response_from_Geting_AllPerosn);

            //after fluent assertions
            response_from_adding_person.PersonID.Should().NotBe(Guid.Empty);

            //removed this after adding mock and removing call to GetAllPersons() method
            //response_from_Geting_AllPerosn.Should().Contain(response_from_adding_person);
            response_from_adding_person.Should().Be(person_response_excpected);
        }
        #endregion

        #region GetAllPerson
        [Fact]
        //it should return empty list of PersonsResponses by default
        public async Task GetAllPersons_emptyList()
        {
            _personsRepositoryMock
                .Setup(temp => temp.GetAllPersons())
                .ReturnsAsync(new List<Person>());

            //Arrange
            List<PersonResponse> response = await _personsGetterService.GetAllPersons();

            //Act
            //Assart

            //before fluent assertions
            //Assert.Empty(response);

            //after fluent assertions
            response.Should().BeEmpty();

        }

        [Fact]
        //First, we will ad few persons;and them we call
        //GetAllPersons(), it should return the same persons that were added
        public async Task GetAllPersons_ListWithData_ToBeSuccessful()
        {
            //Arrange
            //CountryAddRequest country = new CountryAddRequest()
            //{
            //    CountryName = "USA"
            //};

            //CountryAddRequest country = _fixture.Create<CountryAddRequest>();
            //do not call or test more then one method
            //CountryResponse countryResponse = await _countriesService.AddCountry(country);

            //PersonAddRequest? request = new PersonAddRequest()
            //{
            //    PersonName = "Person",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            //PersonAddRequest? request = _fixture.Build<PersonAddRequest>()
            //    .With(temp => temp.Email, "test@test.test")
            //    .Create();

            Person? person = _fixture.Build<Person>()
                .With(temp => temp.Email, "test@test.test")
                .With(temp => temp.Country, null as Country)
                .Create();

            PersonResponse person_expectec_response = person.ToPersonResponse();
            //do not call or test more then one method
            //PersonResponse person =await _personService.AddPerson(request);

            //print person
            _testoutputHelper.WriteLine("Expected:");
            _testoutputHelper.WriteLine(person.ToString());

            _personsRepositoryMock
                .Setup(temp => temp.GetAllPersons())
                .ReturnsAsync(new List<Person> { person });

            //Act
            List<PersonResponse> response = await _personsGetterService.GetAllPersons();
            //print response list
            _testoutputHelper.WriteLine("Actual:");
            foreach(PersonResponse personResponse in response)
            {
                _testoutputHelper.WriteLine(personResponse.ToString());
            }

            //Assart

            //before fluent assertions
            //Assert.Contains(person, response);

            //after fluent assertions
            response.Should().Contain(person_expectec_response);
        }
        #endregion

        #region GetPersonByPersonID
        [Fact]
        //If we supply null as PersonID,it should return null as PersonResponse
        public async Task GetPersonByPersonID_NullPersonID_ToBeNull()
        {
            //Arrange
            Guid? personID = null;

            //Act
            PersonResponse? response = await  _personsGetterService.GetPersonByPersonID(personID);

            //Assert

            //before fluent assertions
            //Assert.Null(response);

            //after fluent assertions
            response.Should().BeNull();

        }

        [Fact]
        //If we supply proper PersonID,it should return PersonResponse
        public async Task GetPersonByPersonID_ProperPersonID_ToBeSuccessful()
        {
            //Arrange
            //CountryAddRequest country = new CountryAddRequest()
            //{
            //    CountryName = "USA"
            //};

            //we should not call or test more then one method
            //CountryAddRequest country = _fixture.Create<CountryAddRequest>();
            //CountryResponse countryResponse = await _countriesService.AddCountry(country);

            //PersonAddRequest newPerson = new PersonAddRequest()
            //{
            //    PersonName = "Person",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            //PersonAddRequest person_request = _fixture.Build<PersonAddRequest>()
            //    .With(temp => temp.Email, "test@test.test")
            //    .Create();

            Person person = _fixture.Build<Person>()
                .With(temp => temp.Email, "test@test.test")
                .With(temp => temp.Country, null as Country)
                .Create();
            PersonResponse person_response_expected = person.ToPersonResponse();


            _personsRepositoryMock
                .Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(person);

            //Act
            //we should not call or test more then one method
            //PersonResponse response_from_add_perons = await _personService.AddPerson(newPerson);

            //PersonResponse? response = await _personService.GetPersonByPersonID(response_from_add_perons.PersonID);
            PersonResponse? response = await _personsGetterService.GetPersonByPersonID(person.PersonID);

            //Assert

            //before fluent assertions
            //Assert.Equal(response, response_from_add_perons);

            //after fluent assertions
            //response.Should().BeEquivalentTo(response_from_add_perons);
            response.Should().BeEquivalentTo(person_response_expected);

        }
        #endregion

        #region GetFilterdPersons
        [Fact]
        //If the serach text is empty and search by is "PersonName", it
        //should return all persons
        public async Task GetFilteredPersons_EmptySearchText()
        {
            //Arrange
            //CountryAddRequest country1 = new CountryAddRequest()
            //{
            //    CountryName = "USA"
            //};
            //CountryAddRequest country2 = new CountryAddRequest()
            //{
            //    CountryName = "India"
            //};

            //do not call or test more than one method
            //CountryAddRequest country1 = _fixture.Create<CountryAddRequest>();  
            //CountryAddRequest country2 = _fixture.Create<CountryAddRequest>();  

            //CountryResponse countryResponse1 = await _countriesService.AddCountry(country1);
            //CountryResponse countryResponse2 = await _countriesService.AddCountry(country2);

            //PersonAddRequest? request1 = new PersonAddRequest()
            //{
            //    PersonName = "Person",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse1.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            //PersonAddRequest? request2 = new PersonAddRequest()
            //{
            //    PersonName = "Person2",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse2.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            //PersonAddRequest? request3 = new PersonAddRequest()
            //{
            //    PersonName = "Person3",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse2.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};

            Person request1 = _fixture.Build<Person>()
                .With(temp =>  temp.PersonName,"Rahman")
                .With(temp => temp.Email, "test1@test.test")
                .With(temp => temp.Country,null as Country)
                .Create();
            Person request2 = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "mary")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "test2@test.test")
                .Create();
            Person request3 = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "scott")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "test3@test.test")
                .Create();

            List<Person> persons = new List<Person>() 
            {
                request1,request2,request3
            };
            List<PersonResponse> person_response = new List<PersonResponse>();

            foreach (Person request in persons)
            {
                //PersonResponse person = await _personService.AddPerson(request);
                person_response.Add(request.ToPersonResponse());
            }

            //print person
            _testoutputHelper.WriteLine("Expected:");
            foreach (PersonResponse personResponse in person_response)
            {
                _testoutputHelper.WriteLine(personResponse.ToString());
            }

            _personsRepositoryMock
                .Setup(temp => temp.GetFilteredPersons(It.IsAny<Expression<Func<Person, bool>>>()))
                .ReturnsAsync(persons);

            //Act
            List<PersonResponse> response_from_search = await _personsGetterService.GetFilteredPersons(nameof(Person.PersonName),"");
            //print response list
            _testoutputHelper.WriteLine("Actual:");
            foreach (PersonResponse personResponse in response_from_search)
            {
                _testoutputHelper.WriteLine(personResponse.ToString());
            }

            //Assart
                //before fluent assertions
            //foreach (PersonResponse personResponse in person_response_from_add)
            //{
            //    Assert.Contains(personResponse, response_from_search);

            //}
                //after fluent assertions
                response_from_search.Should().BeEquivalentTo(person_response);
        }

        [Fact]
        //First we will ad few persons; and then we will search by based on person name with some serach string.
        //it should return the matching persons
        public async Task GetFilteredPersons_SearchByPersonName()
        {
            //Arrange
            //CountryAddRequest country1 = new CountryAddRequest()
            //{
            //    CountryName = "USA"
            //};
            //CountryAddRequest country2 = new CountryAddRequest()
            //{
            //    CountryName = "India"
            //};

            //do not call or test more than one method
            //CountryAddRequest country1 = _fixture.Create<CountryAddRequest>();
            //CountryAddRequest country2 = _fixture.Create<CountryAddRequest>();
            //CountryResponse countryResponse1 = await _countriesService.AddCountry(country1);
            //CountryResponse countryResponse2 = await _countriesService.AddCountry(country2);

            //PersonAddRequest? request1 = new PersonAddRequest()
            //{
            //    PersonName = "Smith",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse1.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            //PersonAddRequest? request2 = new PersonAddRequest()
            //{
            //    PersonName = "Mary",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse2.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            //PersonAddRequest? request3 = new PersonAddRequest()
            //{
            //    PersonName = "Rahman",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse2.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            Person request1 = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "Rahman")
                .With(temp => temp.Email, "test1@test.test")
                .With(temp => temp.Country, null as Country)
                .Create();
            Person request2 = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "mary")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "test2@test.test")
                .Create();
            Person request3 = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "scott")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "test3@test.test")
                .Create();


            List<Person> persons = new List<Person>();
            
            List<PersonResponse> person_response = new List<PersonResponse>();

            foreach (Person request in persons)
            {
                //PersonResponse person = await _personService.AddPerson(request);
                if(request.PersonName != null && request.PersonName.Contains("ma"))
                {

                person_response.Add(request.ToPersonResponse());
                persons.Add(request);
                }
            }

            _personsRepositoryMock
                .Setup(temp => temp.GetFilteredPersons(It.IsAny<Expression<Func<Person, bool>>>()))
                .ReturnsAsync(persons);

            //Act
            List<PersonResponse> response_from_search = await _personsGetterService.GetFilteredPersons(nameof(Person.PersonName), "ma");
            //print response list
            _testoutputHelper.WriteLine("Actual:");
            foreach (PersonResponse personResponse in response_from_search)
            {
                
                _testoutputHelper.WriteLine(personResponse.ToString());
            }

            //Assart
            //before fluent assertions
            //foreach (PersonResponse personResponse in person_response_from_add)
            //{

            //    if (personResponse.PersonName != null && personResponse.PersonName.Contains("ma", StringComparison.OrdinalIgnoreCase))
            //    {
            //Assert.Contains(personResponse, response_from_search);
            //}
            //}

            //after fluent assertions
            //response_from_search.Should().OnlyContain(temp => temp.PersonName != null && temp.PersonName.Contains("ma", StringComparison.OrdinalIgnoreCase));
            response_from_search.Should().BeEquivalentTo(person_response);
            
        }
        #endregion

        #region GetSortedPersons
        [Fact]
        //when we sort based on PersonName is DESC,it should return persons list in descending on PersonName
        public async Task GetSortedPerson_ToBeSuccessful()
        {
            //Arrange
            //CountryAddRequest country1 = new CountryAddRequest()
            //{
            //    CountryName = "USA"
            //};
            //CountryAddRequest country2 = new CountryAddRequest()
            //{
            //    CountryName = "India"
            //};

            //do not call or test more than one method
            //CountryAddRequest country1 = _fixture.Create<CountryAddRequest>();
            //CountryAddRequest country2 = _fixture.Create<CountryAddRequest>();
            //CountryResponse countryResponse1 = await _countriesService.AddCountry(country1);
            //CountryResponse countryResponse2 = await _countriesService.AddCountry(country2);

            //PersonAddRequest? request1 = new PersonAddRequest()
            //{
            //    PersonName = "Smith",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse1.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            //PersonAddRequest? request2 = new PersonAddRequest()
            //{
            //    PersonName = "Mary",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse2.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            //PersonAddRequest? request3 = new PersonAddRequest()
            //{
            //    PersonName = "Rahman",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse2.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};

            Person request1 = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "Rahman")
                .With(temp => temp.Email, "test1@test.test")
                .With(temp => temp.Country, null as Country)
                .Create();
            Person request2 = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "mary")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "test2@test.test")
                .Create();
            Person request3 = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "scott")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "test3@test.test")
                .Create();

            List<Person> persons = new List<Person>()
            {
                request1,request2,request3
            };
            List<PersonResponse> person_response = new List<PersonResponse>();

            foreach (Person request in persons)
            {
                //PersonResponse person = await _personService.AddPerson(request);
                person_response.Add(request.ToPersonResponse());
            }

            //print person
            //do not call or test more than one method
            //List<PersonResponse> allPersons = await _personService.GetAllPersons();

            

            //Act

            List<PersonResponse> response_from_sort = await _personsSorterService.GetSortedPersons(person_response, nameof(Person.PersonName), SortOrderOptions.DESC);
            //print response list
            _testoutputHelper.WriteLine("Actual:");
            foreach (PersonResponse personResponse in response_from_sort)
            {

                _testoutputHelper.WriteLine(personResponse.ToString());
            }

            person_response = person_response.OrderByDescending(x => x.PersonName).ToList();

            _testoutputHelper.WriteLine("Expected:");
            foreach (PersonResponse personResponse in person_response)
            {
                _testoutputHelper.WriteLine(personResponse.ToString());
            }
            //Assart
            //for(int i=0;i< person_response_from_add.Count;i++)
            //{


            //    Assert.Equal(person_response_from_add[i],response_from_sort[i]);

            //}

            //response_from_sort.Should().BeEquivalentTo(person_response_from_add);
            response_from_sort.Should().BeInDescendingOrder(temp => temp.PersonName, StringComparer.OrdinalIgnoreCase);
        }
        #endregion

        #region UpdatePerson
        [Fact]
        //when we supply null PersonUpdateRequest, it shoud throw ArgumentNullExeption
        public async Task UpdatePerson_NullPerson_ToBeArgumentNullException()
        {
            //Arrange
            PersonUpdateRequest? personUpdateRequest = null;

            //Assert
            //await Assert.ThrowsAsync<ArgumentNullException>(async() =>
            //{
            //    //Act
            //    await _personService.UpdatePerson(personUpdateRequest);
            //});
            Func<Task> action = (async () =>
            {
                //Act
                await _personsUpdaterService.UpdatePerson(personUpdateRequest);
            });

            await action.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        //when we supply invalid PersonID, it shoud throw ArgumentExeption
        public async Task UpdatePerson_NullPersonID_ToBeArgumentException()
        {
            //Arrange
            //PersonUpdateRequest personUpdateRequest = new PersonUpdateRequest() {PersonID =Guid.Empty };
            PersonUpdateRequest personUpdateRequest = _fixture.Build<PersonUpdateRequest>()
                .With(temp => temp.PersonID, Guid.Empty)
                .Create();

            //Assert
            //await Assert.ThrowsAsync<ArgumentException>(async() =>
            //{
            //    //Act
            //    await _personService.UpdatePerson(personUpdateRequest);
            //});
            Func<Task> action = (async () =>
            {
                //Act
                await _personsUpdaterService.UpdatePerson(personUpdateRequest);
            });
            await action.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        //when PersonName is null, it shoud throw ArgumentExeption
        public async Task UpdatePerson_NullPersonName_ToBeArgumentException()
        {
            //Arrange
            //CountryAddRequest newCountryAdd = new CountryAddRequest() { CountryName="uk"};

            //do not call or test more than one method
            //CountryAddRequest newCountryAdd = _fixture.Create<CountryAddRequest>();
            //CountryResponse countryResponse = await _countriesService.AddCountry(newCountryAdd);

            //PersonAddRequest personAddRequest = new PersonAddRequest()
            //{
            //    PersonName = "Person",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            Person person = _fixture.Build<Person>()
                .With(temp=>temp.PersonName, null as string)
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "Email@email.email")
                .With(temp => temp.Gender, "Male")
                .Create();

            //PersonResponse personResponse = await _personService.AddPerson(personAddRequest);

            PersonResponse person_response = person.ToPersonResponse();
            PersonUpdateRequest personUpdateRequest = person_response.ToPersonUpdatedRequest();
            

            //Assert
            //await Assert.ThrowsAsync<ArgumentException>(async() =>
            //{
            //    //Act
            //    await _personService.UpdatePerson(personUpdateRequest);
            //});

            var action = (async () =>
            {
                //Act
                await _personsUpdaterService.UpdatePerson(personUpdateRequest);
            });
            await action.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        //Firts add a new person and try to updated the person name and email
        public async Task UpdatePerson_ProperData_ToBeSuccessful()
        {
            //Arrange
            //CountryAddRequest newCountryAdd = new CountryAddRequest() { CountryName = "uk" };

            //do not call or test more than one method
            //CountryAddRequest newCountryAdd = _fixture.Create<CountryAddRequest>();
            //CountryResponse countryResponse = await _countriesService.AddCountry(newCountryAdd);

            //PersonAddRequest personAddRequest = new PersonAddRequest()
            //{
            //    PersonName = "Person",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            Person person = _fixture.Build<Person>()
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "Email@email.email")
                .With(temp => temp.Gender, "Male")
                .Create();

            //PersonResponse personResponse = await _personService.AddPerson(personAddRequest);
            PersonResponse personResponse = person.ToPersonResponse();
            PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdatedRequest();

            

            _personsRepositoryMock
                .Setup(temp => temp.UpdatePerson(It.IsAny<Person>()))
                .ReturnsAsync(person);

            _personsRepositoryMock
                .Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(person);


            PersonResponse? person_response_from_update = await _personsUpdaterService.UpdatePerson(personUpdateRequest);

            //PersonResponse? person_respons_from_getbyPersonID = await _personService.GetPersonByPersonID(person_response_from_update.PersonID);

            //Assert
            //Assert.Equal(person_respons_from_getbyPersonID, person_response_from_update);

            person_response_from_update.Should().Be(personResponse);
        }
        #endregion

        #region DeletePerson
        //If you supply an null PersonID, it should theow Argument null exeption
        [Fact]
        public async Task DeletePerson_NullPersonID()
        {
            //Arrange
            Guid? personID = null;

            //Assert
            //await Assert.ThrowsAsync<ArgumentNullException>(async() =>
            //{
            //    //Act
            //    await _personService.DeletePerson(personID);

            //});
            var action = (async () =>
            {
                //Act
                await _personsDeleterService.DeletePerson(personID);

            });
            await action.Should().ThrowAsync<ArgumentNullException>();  
        }


        //If you supply an valid PersonID, it should return true
        [Fact]
        public async Task DeletePerson_ValidPersonID_ToBeSuccessful()
        {
            //Arrange
            //CountryAddRequest newCountryAdd = new CountryAddRequest() { CountryName = "uk" };
            //CountryAddRequest newCountryAdd = _fixture.Create<CountryAddRequest>();

            //CountryResponse countryResponse = await _countriesService.AddCountry(newCountryAdd);

            //PersonAddRequest personAddRequest = new PersonAddRequest()
            //{
            //    PersonName = "Person",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //};
            Person person = _fixture.Build<Person>()
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Email, "Email@email.email")
                .Create();

            PersonResponse personResponse = person.ToPersonResponse();

            _personsRepositoryMock
                .Setup(temp => temp.DeletePersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(true);

            _personsRepositoryMock
                .Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(person);
            //_testoutputHelper.WriteLine("Add person id " + personResponse.PersonID)
            //Act
            bool delete_person_reponse = await _personsDeleterService.DeletePerson(personResponse.PersonID);

            //Assert
            //Assert.True(delete_person_reponse);
            delete_person_reponse.Should().BeTrue();
        }

        //If you supply an valid PersonID, it should return true
        [Fact]
        public async Task DeletePerson_InvalidPersonID_ToBeFalse()
        {
            //Arrange
            //CountryAddRequest newCountryAdd = new CountryAddRequest() { CountryName = "uk" };
            
            //do not call or test more than one method
            //CountryAddRequest newCountryAdd = _fixture.Create<CountryAddRequest>();
            //CountryResponse countryResponse = await _countriesService.AddCountry(newCountryAdd);

            //PersonAddRequest personAddRequest = new PersonAddRequest()
            //{
            //    PersonName = "Person",
            //    Email = "Email@email.email",
            //    Address = "Addres",
            //    CountryID = countryResponse.CountryID,
            //    Gender = GenderOptions.Male,
            //    DateOfBirth = DateTime.Parse("2000-01-01"),
            //    ReciveNewsLetters = true,
            //    };
            //Person personAddRequest = _fixture.Build<Person>()
            //    .With(temp => temp.Country, null as Country)
            //    .With(temp => temp.Email, "Email@email.email")
            //    .Create();
            //PersonResponse personResponse = personAddRequest.ToPersonResponse();

            _personsRepositoryMock
                .Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(null as Person);

            _personsRepositoryMock
                .Setup(temp => temp.DeletePersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(false);

            //Act
            bool delete_person_reponse = await _personsDeleterService.DeletePerson(Guid.NewGuid());

            //Assert
            //Assert.False(delete_person_reponse);
            delete_person_reponse.Should().BeFalse();   
        }
            #endregion
        }
    }
