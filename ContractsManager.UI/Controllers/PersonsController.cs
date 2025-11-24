using CRUDExample.Filters;
using CRUDExample.Filters.ActionFilters;
using CRUDExample.Filters.AutorizationFilters;
using CRUDExample.Filters.ExceptionFilters;
using CRUDExample.Filters.ResourceFilters;
using CRUDExample.Filters.ResultFilters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rotativa.AspNetCore;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace CRUDExample.Controllers
{
    [Route("[controller]")]
    //[TypeFilter(typeof(ResponseHeaderActionFilter), Arguments = new object[]{"key-from-Controller","value-from-Controller",3 },Order =3)]
    [ResponsHeaderFilterFactory("key-from-Controller", "value-from-Controller", 3)]
    //[TypeFilter(typeof(HandleExceptionFilter))] // added Exception handling middleware so not needed here
    [TypeFilter(typeof(PersonAlwaysRunResultFilter))]
    public class PersonsController : Controller
    {
    //private fields
    private readonly IPersonsGetterService _personsGetterService;
    private readonly IPersonsAdderService _personsAdderService;
    private readonly IPersonsDeleterService _personsDeleterService;
    private readonly IPersonsUpdaterService _personsUpdaterService;
    private readonly IPersonsSorterService _personsSorterService;
    private readonly ICountriesGetterService _countriesService;
    private readonly ILogger<PersonsController> _logger;

    //constructor
    public PersonsController(IPersonsGetterService personsGetterService, IPersonsAdderService personsAdderService,IPersonsDeleterService personsDeleterService,IPersonsUpdaterService personsUpdaterService,IPersonsSorterService personsSorterService,ICountriesGetterService countriesService, ILogger<PersonsController> logger)
    {
        
        _personsGetterService = personsGetterService;
        _personsAdderService = personsAdderService;
        _personsDeleterService = personsDeleterService;
        _personsUpdaterService = personsUpdaterService;
        _personsSorterService = personsSorterService;

        _countriesService = countriesService;
        _logger = logger;
    }




    //Url: persons/index
    [Route("[action]")]
    [Route("/")]
    [ServiceFilter(typeof(PersonsListActionFilter),Order =4)]
    //[TypeFilter(typeof(ResponseHeaderActionFilter),Arguments = new object[]
    //{
    //    "X-Custom-Key","Custom-Value",1
    //},Order =1)]

    //[ResponseHeaderActionFilter("X-Custom-Key", "Custom-Value", 1)]

    [ResponsHeaderFilterFactory("X-Custom-Key", "Custom-Value", 1)]

    [TypeFilter(typeof(PersonsListResultFilters))]
    [SkipFilter]
    public async Task<IActionResult> Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
    {
            _logger.LogInformation("Index action method of PersonController");
            _logger.LogDebug($"string searchBy: {searchBy}, string? searchString: {searchString}, string sortBy: {sortBy}, SortOrderOptions sortOrder: {sortOrder}");

            //took thoese in onActionExecuted method
            //Search
            //ViewBag.SearchFields = new Dictionary<string, string>()
            //{
            //  { nameof(PersonResponse.PersonName), "Person Name" },
            //  { nameof(PersonResponse.Email), "Email" },
            //  { nameof(PersonResponse.DateOfBirth), "Date of Birth" },
            //  { nameof(PersonResponse.Gender), "Gender" },
            //  { nameof(PersonResponse.CountryID), "Country" },
            //  { nameof(PersonResponse.Address), "Address" }
            //};
            List<PersonResponse> persons = await _personsGetterService.GetFilteredPersons(searchBy, searchString);

      //took thoese in onActionExecuted method
      //ViewBag.CurrentSearchBy = searchBy;
      //ViewBag.CurrentSearchString = searchString;
            
      //Sort
      List<PersonResponse> sortedPersons = await _personsSorterService.GetSortedPersons(persons, sortBy, sortOrder);

      //took thoese in onActionExecuted method
      //ViewBag.CurrentSortBy = sortBy;
      //ViewBag.CurrentSortOrder = sortOrder.ToString();
       
      return View("~/Views/Persons/Index.cshtml", sortedPersons); //Views/Persons/Index.cshtml
    }




    //Executes when the user clicks on "Create Person" hyperlink (while opening the create view)
    //Url: persons/create
    [Route("[action]")]
    [HttpGet]
    //[TypeFilter(typeof(ResponseHeaderActionFilter), Arguments = new object[]
    //{
    //    "my-Key","my-Value",4
    //})]
    //[ResponseHeaderActionFilter("my-Key", "my-Value", 4)]
    [ResponsHeaderFilterFactory("my-Key", "my-Value", 4)]
    [TypeFilter(typeof(FeatureDisabledResourceFilter))]
    public async Task<IActionResult> Create()
    {
      List<CountryResponse> countries = await _countriesService.GetAllCountries();
      ViewBag.Countries = countries.Select(temp => 
        new SelectListItem() {  Text = temp.CountryName, Value = temp.CountryID.ToString() }
      );

      //new SelectListItem() { Text="Harsha", Value="1" }
      //<option value="1">Harsha</option>
      return View();
    }



    [HttpPost]
    //Url: persons/create
    [Route("[action]")]
    [TypeFilter(typeof(PersonCreateAndEditPostActionFilter))]
    public async Task<IActionResult> Create(PersonAddRequest personRequest)
    {
            //took this in actionfilter
      //if (!ModelState.IsValid)
      //{
      //  List<CountryResponse> countries = await _countriesService.GetAllCountries();
      //  ViewBag.Countries = countries.Select(temp =>
      //  new SelectListItem() { Text = temp.CountryName, Value = temp.CountryID.ToString() });

      //  ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
      //  return View(personRequest);
      //}

      //call the service method
      PersonResponse personResponse = await _personsAdderService.AddPerson(personRequest);
      
      //navigate to Index() action method (it makes another get request to "persons/index"
      return RedirectToAction("Index", "Persons");
    }



    [HttpGet]
    [Route("[action]/{personID}")] //Eg: /persons/edit/1
    [TypeFilter(typeof(TokenResultFilter))]
    public async Task<IActionResult> Edit(Guid personID)
    {
      PersonResponse? personResponse =await _personsGetterService.GetPersonByPersonID(personID);
      if (personResponse == null)
      {
        return RedirectToAction("Index");
      }

      PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdatedRequest();

      List<CountryResponse> countries =await _countriesService.GetAllCountries();
      ViewBag.Countries = countries.Select(temp =>
      new SelectListItem() { Text = temp.CountryName, Value = temp.CountryID.ToString() });

      return View(personUpdateRequest);
    }




    [HttpPost]
    [Route("[action]/{personID}")]
    [TypeFilter(typeof(PersonCreateAndEditPostActionFilter))]
    [TypeFilter(typeof(TokenAuthorizationFilter))]
    public async Task<IActionResult> Edit(PersonUpdateRequest personRequest)
    {
      PersonResponse? personResponse =await _personsGetterService.GetPersonByPersonID(personRequest.PersonID);

      if (personResponse == null)
      {
        return RedirectToAction("Index");
      }

      //if (ModelState.IsValid)
      //{
        PersonResponse updatedPerson =await _personsUpdaterService.UpdatePerson(personRequest);
        return RedirectToAction("Index");
      //}
      //took this to filter action
      //else
      //{
      //  List<CountryResponse> countries =await _countriesService.GetAllCountries();
      //  ViewBag.Countries = countries.Select(temp =>
      //  new SelectListItem() { Text = temp.CountryName, Value = temp.CountryID.ToString() });

      //  ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
      //  return View(personResponse.ToPersonUpdatedRequest());
      //}
    }




    [HttpGet]
    [Route("[action]/{personID}")]
    public async Task<IActionResult> Delete(Guid? personID)
    {
      PersonResponse? personResponse =await _personsGetterService.GetPersonByPersonID(personID);
      if (personResponse == null)
        return RedirectToAction("Index");

      return View(personResponse);
    }




    [HttpPost]
    [Route("[action]/{personID}")]
    public async Task<IActionResult> Delete(PersonUpdateRequest personUpdateResult)
    {
      PersonResponse? personResponse =await _personsGetterService.GetPersonByPersonID(personUpdateResult.PersonID);
      if (personResponse == null)
        return RedirectToAction("Index");

      await _personsDeleterService.DeletePerson(personUpdateResult.PersonID);
      return RedirectToAction("Index");
    }




    [Route("PersonsPDF")]
    public async Task<IActionResult> PersonsPDF()
        {
            // Get list of persons
            List<PersonResponse> persons = await _personsGetterService.GetAllPersons();
            //Return view as pdf
            return new ViewAsPdf("PersonsPDF", persons, ViewData)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins { Top = 20, Bottom = 20, Left = 20, Right = 20 },
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape,
            };
        }




    [Route("PersonsCSV")]
    public async Task<IActionResult> PersonsCSV()
        {
           MemoryStream memoryStream =  await _personsGetterService.GetPersonsCSV();
           return File(memoryStream,"application/octet-stream","Persons.csv");
        }





    [Route("PersonsExcel")]
    public async Task<IActionResult> PersonsExcel()
        {
            MemoryStream memoryStream = await _personsGetterService.GetPersonsCSV();
            return File(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Persons.xlsx");
        }


    }
}
