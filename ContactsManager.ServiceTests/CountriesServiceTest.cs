using System;
using ServiceContracts;
using ServiceContracts.DTO;
using Entities;
using Services;
using Moq;
using AutoFixture;
using FluentAssertions;
using RepositoryContracts;
namespace CRUDTests
{
    public class CountriesServiceTest
    {
        private readonly ICountriesGetterService _countriesGetterService;
        private readonly ICountriesAdderService _countriesAdderService;

        private readonly ICountriesRepository _countriesRepository;
        private readonly Mock<ICountriesRepository> _countriesRepositoryMock;

        private readonly IFixture _fixture;

        //constructor
        public CountriesServiceTest()
        {
            //_countriesService = new CountriesService(new PersonsDbContext(new DbContextOptionsBuilder<PersonsDbContext>().UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid().ToString()).Options));

            //witout mock
            //var dbContext = new PersonsDbContext(new DbContextOptionsBuilder<PersonsDbContext>().Options);
            //_countriesService = new CountriesService(dbContext);    

            //with mock
            //var countriesIntialData = new List<Country>() { };
            //DbContextMock<ApplicationDbContext> dbContextMock = new DbContextMock<ApplicationDbContext>(new DbContextOptionsBuilder<ApplicationDbContext>().Options);

            //var dbContext = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().Options);
            //ApplicationDbContext dbContext = dbContextMock.Object;
            //dbContextMock.CreateDbSetMock(temp => temp.Countries, countriesIntialData);

            //_countriesService = new CountriesService(dbContext);
            _countriesRepositoryMock = new Mock<ICountriesRepository>();
            _countriesRepository = _countriesRepositoryMock.Object;

            _countriesGetterService = new CountriesGetterService(_countriesRepository);
            _countriesAdderService = new CountriesAdderService(_countriesRepository);

            _fixture = new Fixture();
            // Remove ThrowingRecursionBehavior

            _fixture.Behaviors
                .OfType<ThrowingRecursionBehavior>()
            .ToList()
            .ForEach(b => _fixture.Behaviors.Remove(b));

            // Add OmitOnRecursionBehavior
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        #region AddCountry
        // when CountryAddRequest is null, it should ArgumentNullException
        [Fact]
        public async Task AddCountry_NullCountry_ToBeArgumentNullException()
        {
            //Arrage
            CountryAddRequest? request = null;

            //Assert
            //await Assert.ThrowsAsync<ArgumentNullException>(async() =>
            //{
            //    await _countriesService.AddCountry(request);

            //});
            //Act
            var action = (async () =>
            {
                await _countriesAdderService.AddCountry(request);

            });
            await action.Should().ThrowAsync<ArgumentNullException>();
        }

        //when the CountryName is null, it should throw ArgumentException
        [Fact]
        public async Task AddCountry_CountryNameIsNull_ToBeArgumentException()
        {
            //Arrage
            //CountryAddRequest? request = new CountryAddRequest() { CountryName = null };
            CountryAddRequest? request = _fixture.Build<CountryAddRequest>()
                .With(temp => temp.CountryName, null as string)
                .Create();

            //Assert
            //await Assert.ThrowsAsync<ArgumentNullException>(async() =>
            //{
            //   await _countriesService.AddCountry(request);

            //});
            //Act
            var action = (async () =>
            {
                await _countriesAdderService.AddCountry(request);

            });
            await action.Should().ThrowAsync<ArgumentException>();
        }

        //when the CountryName is duplicate, it should throw ArgumentException

        [Fact]
        public async Task AddCountry_CountryNameDuplicate_ToBeArgumentException()
        {
            //Arrage
            //CountryAddRequest? request1 = new CountryAddRequest() { CountryName = "USA" };
            //CountryAddRequest? request2 = new CountryAddRequest() { CountryName = "USA" };

            //CountryAddRequest? request1 = _fixture.Create<CountryAddRequest>();
            CountryAddRequest? request = _fixture.Build<CountryAddRequest>()
                .With(temp=>temp.CountryName,"USA")
                .Create();

            Country country = request.ToCountry();
            _countriesRepositoryMock
                .Setup(temp => temp.GetCountryByCountryName(It.IsAny<string>()))
                .ReturnsAsync(country);

            //Assert
            //await Assert.ThrowsAsync<ArgumentException>(async() =>
            //{
            //    await _countriesService.AddCountry(request1);
            //    await _countriesService.AddCountry(request2);

            //});
            //Act
            var action = (async () =>
            {
                await _countriesAdderService.AddCountry(request);
                await _countriesAdderService.AddCountry(request);

            });
            await action.Should().ThrowAsync<ArgumentException>();
        }

        //when you supply proper CounrtyName , it should insert (add) the country to the exsting list of countries
        [Fact]
        public async Task AddCountry_ProperCountryDetails_ToBeSuccessful()
        {
            //Arrage
            //CountryAddRequest? request = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest? request = _fixture.Create<CountryAddRequest>();
            Country country = request.ToCountry();
            

            _countriesRepositoryMock
                .Setup(temp => temp.GetCountryByCountryName(It.IsAny<string>()))
                .ReturnsAsync(null as Country);

            _countriesRepositoryMock
                .Setup(temp => temp.AddCountry(It.IsAny<Country>()))
                .ReturnsAsync(country);

            //Act
            CountryResponse respons =  await  _countriesAdderService.AddCountry(request);
            //List<CountryResponse> responseList =await _countriesService.GetAllCountries();

            //Assert
            //Assert.True(respons.CountryID != Guid.Empty);
            //Assert.Contains(respons, responseList);
            respons.CountryID.Should().NotBe(Guid.Empty);
            
            //responseList.Should().Contain(respons);
        }
        #endregion

        #region GetAllCountries
        [Fact]
        //the list of coutries should be empty by default (before adding any countries)
        public async Task GetAllCountries_EmptyList()
        {
            _countriesRepositoryMock
                .Setup(temp => temp.GetAllCountries())
                .ReturnsAsync(new List<Country>());
            //Acts
            List<CountryResponse> actual_country_response_list =await _countriesGetterService.GetAllCountries();

            //Assert
            //Assert.Empty(actual_country_response_list);
            actual_country_response_list.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAllCountries_AddFewCountries()
        {
            //Arrange
            List<Country> country_request_list = new List<Country>()
            {
                //new CountryAddRequest(){CountryName = "usa"},
                //new CountryAddRequest(){CountryName = "uk"},
                _fixture.Create<Country>(),
                _fixture.Create<Country>(),
            };

            //Act
            List<CountryResponse> countries_list_from_add_country = new List<CountryResponse>() 
            {
                country_request_list[0].ToCountryResponse(),
                country_request_list[1].ToCountryResponse(),
            };
            //foreach (CountryAddRequest country_request in country_request_list)
            //{
            //    countries_list_from_add_country.Add(await _countriesService.AddCountry(country_request));
            //}

            _countriesRepositoryMock
                .Setup(temp => temp.GetAllCountries())
                .ReturnsAsync(country_request_list);

            List<CountryResponse> actualCountryResponseList =await  _countriesGetterService.GetAllCountries();

            //Assert
            //read each element from countries_list_from_add_country
            //foreach (CountryResponse expected_country in countries_list_from_add_country)
            //{
            //    Assert.Contains(expected_country, actualCountryResponseList);
            //}
            actualCountryResponseList.Should().BeEquivalentTo(countries_list_from_add_country);
        }
        #endregion

        #region GetCountryByCountryID
        [Fact]
        //if we supply null as CountryID, it should return null as CountryResponse
        public async Task GetCountryByCountryID_NullCountryID_ToBeNull()
        {
            //Arrange
            Guid? countryID = null;


            //Act
            CountryResponse? country_response = await _countriesGetterService.GetCountryByCountryID(countryID);

            //Assert
            //Assert.Null(country_response);
            country_response.Should().BeNull();

        }

        [Fact]
        //if we supply a valid country id, it should return the matching country details as CountryResponse object
        public async Task GetCountryByCountryID_ProperCountryID_ToBeSuccessful()
        {
            //Arrange
            //CountryAddRequest countryAddRequest = new CountryAddRequest() { CountryName = "USA"};
            Country? country = _fixture.Create<Country>();
            CountryResponse? countryResponse = country.ToCountryResponse();
            //CountryResponse? country_response_from_add = await _countriesService.AddCountry(countryAddRequest);
           
            _countriesRepositoryMock
                .Setup (temp => temp.GetCountryByCountryID(It.IsAny<Guid>()))
                .ReturnsAsync(country);
            //Act
            CountryResponse? country_response_from_get = await _countriesGetterService.GetCountryByCountryID(country.CountryID);

            //Assert
            //Assert.Equal(country_response_from_add, country_response_from_get);
            country_response_from_get.Should().BeEquivalentTo(countryResponse);

        }
        #endregion
    }
}
