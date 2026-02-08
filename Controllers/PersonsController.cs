using Microsoft.AspNetCore.Mvc;
using ServiceContracts.DTO;
using ServiceContracts;
using Services;

namespace POC_Admin_Database_Dashboard.Controllers
{
    //[Route("[controller]")]
    public class PersonsController : Controller
    {
        private readonly IPersonContracts _personsService;
        public PersonsController(IPersonContracts personsService)
        {
            _personsService = personsService;
        }


        [Route("persons/index")]
        [Route("/")]
        public async Task<IActionResult> Index()
        {
            ViewBag.SearchFliters = new Dictionary<string, string>()
            {
                { nameof(PersonResponse.PersonName), "Person Name" },
                { nameof(PersonResponse.Email), "Email" },

            };
            List<PersonResponse> people = await _personsService.GetAllPeople();
            return View(people);
        } 
    }
}
