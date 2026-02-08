using Microsoft.AspNetCore.Mvc;
using ServiceContracts;

namespace POC_Admin_Database_Dashboard.Controllers
{
    [Route("[controller]")]
    public class CountriesController : Controller
    {
        private readonly ICountriesService _countriesService;

        public CountriesController(ICountriesService countriesService)
        {
            _countriesService = countriesService;
        }

        [Route("UploadFromExcel")]
        public IActionResult index(IFormFile excelFile)
        {
            return View("UploadFromExcel");
        }

        [HttpPost]
        [Route("UploadFromExcel")]
        public async Task<IActionResult> UploadFromExcel(IFormFile excelFile)
        {
            if(excelFile == null || excelFile.Length == 0)
            {
                ViewBag.ErrorMessage = "No file uploaded.";
                return View();
            }
            
            if(!Path.GetExtension(excelFile.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.ErrorMessage = "Please selecet an xlsx file.";
                return View();
            }

            int countriesInserted = await _countriesService.UploadCountriesFromExcelFIle(excelFile);
            ViewBag.Message = $"{countriesInserted} countries inserted successfully.";
            return View();
        }
    }
}
