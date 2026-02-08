using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using ServiceContracts;
using ServiceContracts.DTO;

namespace Services
{
    public class CountriesService : ICountriesService
    {
        private readonly ApplicationDbContext _db;
        public CountriesService(ApplicationDbContext personsDbConext)
        {
            _db = personsDbConext;
        }
        public async Task<CountryResponse> AddCountry(CountryAddRequest? countryRequest)
        {
            if (countryRequest == null)
            {
                throw new ArgumentNullException(nameof(countryRequest), "CountryAddRequest cannot be null.");
            }
            else if (string.IsNullOrWhiteSpace(countryRequest.CountryName))
            {
                throw new ArgumentException("CountryName cannot be null or empty.", nameof(countryRequest.CountryName));
            }

            Country country = countryRequest.ToCountry();
            
            if (await _db.Countries.AnyAsync(c => c.CountryName != null && c.CountryName.Equals(country.CountryName)))
            {
                throw new ArgumentException($"Country with name '{country.CountryName}' already exists.", nameof(countryRequest.CountryName));
            }
            else
            {
                await _db.Countries.AddAsync(country);
                await _db.SaveChangesAsync();
                return country.ToCountryResponse();
            }


        }

        public async Task<List<CountryResponse>> GetAllCountries()
        {

            //throw new NotImplementedException();
             return await _db.Countries.Select(c => c.ToCountryResponse()).ToListAsync();
        }

        public async Task<CountryResponse?> GetCountryByID(Guid? countryID)
        {
            if(countryID == Guid.Empty)
            {
                throw new ArgumentException("CountryID cannot be empty.", nameof(countryID));
            }

            if (countryID == null)
            {

                throw new ArgumentNullException(nameof(countryID), "CountryID cannot be null.");
            }

            return await _db.Countries.Where(c => c.CountryId == countryID)
                .Select(c => c.ToCountryResponse())
                .FirstOrDefaultAsync();
        }

        public async Task<int> UploadCountriesFromExcelFIle(IFormFile fromFIle)
        {
            MemoryStream memoryStream = new MemoryStream();
            await fromFIle.CopyToAsync(memoryStream);
            int countriesInserted = 0;
            using (ExcelPackage excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet workSheet = excelPackage.Workbook.Worksheets["Countries"];
                int rowCount = workSheet.Dimension.Rows;
                for (int row = 2; row <= rowCount; row++)
                {
                    string? cellValue = Convert.ToString(workSheet.Cells[row, 1].Value);
                    if(!string.IsNullOrEmpty(cellValue))
                    {
                        string countryName = cellValue.Trim();
                        int count = _db.Countries.Where(c => c.CountryName == countryName).Count();
                        if (count == 0)
                        {
                            Country country = new Country()
                            {
                                CountryId = Guid.NewGuid(),
                                CountryName = countryName
                            };
                            _db.Countries.Add(country);
                            await _db.SaveChangesAsync();
                            countriesInserted++;
                        }
                    }
                }
            }
            return countriesInserted;
        }
    }
}
