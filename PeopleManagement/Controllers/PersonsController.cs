using PeopleManagement.Filters.ActionFilters;
using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PeopleManagement.Filters.ActionFilters;
using PeopleManagement.Models.ViewModels;
using Rotativa.AspNetCore;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services;
using PeopleManagement.Filters.ResultFilters;
using PeopleManagement.Filters.ResourceFilters;
using PeopleManagement.Filters.AuthorizationFilters;


namespace PeopleManagement.Controllers
{
    [Route("[controller]")]
    //[TypeFilter(typeof(ResponseHeaderActionFilter), Arguments = new object[] { "My-Key-From-Controller", "My-Value-From-Controller", 3 })]
    [ResponseHeaderFilterFactoryAttributte("My-Key-From-Controller", "My-Value-From-Controller", 3)]
    
    public class PersonsController : Controller
    {
        //private fields
        private readonly IPersonsAdderService _personsAdderService;
        private readonly IPersonsDeleterService _personsDeleterService;
        private readonly IPersonsGetterService _personsGetterService;
        private readonly IPersonsSorterService _personsSorterService;
        private readonly IPersonsUpdaterService _personsUpdaterService;
        private readonly ILogger<PersonsController> _logger;

        //constructor
        public PersonsController(IPersonsAdderService personsAdderService, IPersonsDeleterService personsDeleterService, IPersonsGetterService personsGetterService, IPersonsSorterService personsSorterService, IPersonsUpdaterService personsUpdaterService, ILogger<PersonsController> logger)
        {
            _personsAdderService = personsAdderService;
            _personsDeleterService = personsDeleterService;
            _personsGetterService = personsGetterService;
            _personsSorterService = personsSorterService;
            _personsUpdaterService = personsUpdaterService;
            _logger = logger;
        }

        [Route("[action]")]
        [Route("/")]
        [TypeFilter(typeof(PersonsListActionFilter))]
        //[TypeFilter(typeof(ResponseHeaderActionFilter),Arguments = new object[] { "My-Key-From-Action", "My-Value-From-Action", 1 })]
        [TypeFilter(typeof(PersonsListResultFilter))]
        [ResponseHeaderFilterFactoryAttributte("My-Key-From-Action", "My-Value-From-Action", 1)]

        public async Task<IActionResult> Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.FirstName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
        {
            _logger.LogInformation("Index action method of PersonsConroller");

            _logger.LogDebug($"SearchBy: {searchBy}, SearchString: {searchString}, SortBy: {sortBy}, SortOrder: {sortOrder}");
            //Search
            //ViewBag.SearchFields = new Dictionary<string, string>()
            //{
            //    { nameof(PersonResponse.FirstName), "First Name" },
            //    { nameof(PersonResponse.LastName), "Last Name" },
            //    { nameof(PersonResponse.Email), "Email" },
            //    { nameof(PersonResponse.Age), "Age" },
            //    { nameof(PersonResponse.PhoneNumber), "Phone Number" },
            //    { nameof(PersonResponse.Job), "Job" }
            //};
            List<PersonResponse> persons = await _personsGetterService.GetFilteredPersons(searchBy, searchString);

            List<PersonResponse> sortedPersons = await _personsSorterService.GetSortedPersons(persons, sortBy, sortOrder);
            
            return View(sortedPersons);
        }

        [HttpGet]
        [Route("[action]")]
        [ResponseHeaderFilterFactoryAttributte("My-Key", "My-Value", 4 )]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [Route("[action]")]
        [TypeFilter(typeof(FeatureDisabledResourceFilter), Arguments = new object[] { false })]
        public async Task<IActionResult> Create(CreatePersonViewModel model)
        {
            if (ModelState.IsValid)
            {
                string avatarPath;

                if (model.AvatarFile != null && model.AvatarFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.AvatarFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Avatars", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.AvatarFile.CopyToAsync(stream);
                    }

                    avatarPath = "/Avatars/" + fileName;
                }
                else
                {
                    avatarPath = "/Avatars/Default.png";
                }

                //PersonAddRequest
                var request = new PersonAddRequest
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    DateOfBirth = model.DateOfBirth,
                    PhoneNumber = model.PhoneNumber,
                    Job = model.Job,
                    Avatar = avatarPath
                };

                await _personsAdderService.AddPerson(request);

                return RedirectToAction("Index");
            }

            return View(model);
        }



        [HttpGet]
        [Route("[action]/{personID}")] //Eg: /persons/edit/1
        //[TypeFilter(typeof(TokenResultFilter))]
        public async Task<IActionResult> Edit(Guid personID)
        {
            PersonResponse? personResponse = await _personsGetterService.GetPersonByPersonID(personID);
            if (personResponse == null)
            {
                return RedirectToAction("Index");
            }

            PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();

            return View(personUpdateRequest);
        }

        [HttpPost]
        [Route("[action]/{personID}")]
        [TypeFilter(typeof(PersonAlwaysRunResultFilter))]
        public async Task<IActionResult> Edit(EditPersonViewModel model)
        {
            ModelState.Remove("Avatar");

            if (!ModelState.IsValid)
                return View(model);

            var avatarPath = model.Avatar;

            var file = model.NewAvatarFile ?? Request.Form.Files["NewAvatarFile"];
            if (file != null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var saveDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Avatars");
                Directory.CreateDirectory(saveDir);
                var savePath = Path.Combine(saveDir, fileName);
                using (var stream = new FileStream(savePath, FileMode.Create))
                    await file.CopyToAsync(stream);

                avatarPath = "/Avatars/" + fileName;

                if (!string.IsNullOrWhiteSpace(model.Avatar) && !model.Avatar.EndsWith("/Default.png", StringComparison.OrdinalIgnoreCase))
                {
                    var oldPhysical = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot",
                        model.Avatar.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(oldPhysical))
                        System.IO.File.Delete(oldPhysical);
                }
            }
            else
            {
                avatarPath = "/Avatars/Default.png";
            }


            var request = new PersonUpdateRequest
            {
                PersonID = model.PersonID,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                DateOfBirth = model.DateOfBirth,
                PhoneNumber = model.PhoneNumber,
                Job = model.Job,
                Avatar = avatarPath 
            };

            await _personsUpdaterService.UpdatePerson(request);

            return RedirectToAction("Index");
        }


        [HttpGet]
        [Route("[action]/{personID}")]
        public async Task<IActionResult> Delete(Guid personID)
        {
            PersonResponse? personResponse = await _personsGetterService.GetPersonByPersonID(personID);
            if (personResponse == null)
            {
                return RedirectToAction("Index");
            }

            await _personsDeleterService.DeletePerson(personID);
            return RedirectToAction("Index");
        }

        [Route("PersonsPDF")]
        public async Task<IActionResult> PersonsPDF()
        {
            //Get list of persons
            List<PersonResponse> persons = await _personsGetterService.GetAllPersons();

            //return the view as pdf with Rotativa.AspNetCore
            return new ViewAsPdf("PersonsPDF", persons, ViewData)
            {

                PageMargins = new Rotativa.AspNetCore.Options.Margins()
                {
                    Top = 20,
                    Right = 20,
                    Bottom = 20,
                    Left = 20
                },
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape
            }; 
        }
    }
}
