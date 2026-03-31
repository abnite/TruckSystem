using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;

namespace TruckSystem.Services
{
    public class UploadService
    {
        private readonly TruckDbContext _context;
        private readonly DataHelper _dataHelper;

        public UploadService(TruckDbContext context, DataHelper dataHelper)
        {
            _context = context;
            _dataHelper = dataHelper;

        }

        public async Task<(int SuccessCount, int ErrorCount, List<string> Errors)> UploadContainersFromExcelAsync(
            Stream fileStream)
        {
            var errors = new List<string>();
            int successCount = 0;
            int errorCount = 0;

            // Set the EPPlus license context (if using a newer version)
            // ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            try
            {
                using (var package = new ExcelPackage(fileStream))
                {
                    var worksheet = package.Workbook.Worksheets[0]; // First sheet

                    // Check if worksheet is null or empty
                    if (worksheet == null || worksheet.Dimension == null)
                    {
                        errors.Add("The Excel file is empty or does not contain any data.");
                        return (0, 1, errors);
                    }

                    // Start from row 2 (skip header)
                    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                    {
                        try
                        {
                            // Extract data from each column
                            var shippingAgent = worksheet.Cells[row, 2].Text;
                            var crn = worksheet.Cells[row, 3].Text;
                            var masterBol = worksheet.Cells[row, 4].Text;
                            var containerNo = worksheet.Cells[row, 5].Text;
                            var containerSize = worksheet.Cells[row, 6].Text;
                            var sealNo = worksheet.Cells[row, 7].Text;
                            var placeOfDeliveryCode = worksheet.Cells[row, 8].Text;
                            var placeOfDeliveryName = worksheet.Cells[row, 9].Text;

                            // Validate required fields
                            if (string.IsNullOrEmpty(containerNo) || string.IsNullOrEmpty(crn))
                            {
                                throw new Exception($"Row {row}: Container Number and CRN are required fields.");
                            }

                            // Check if container already exists
                            var existingContainer = await _context.TmsContainerUploads
                                .FirstOrDefaultAsync(c =>
                                    c.ContainerNumber == containerNo && c.CRN == crn && c.MasterBOL == masterBol);

                            if (existingContainer != null)
                            {
                                throw new Exception(
                                    $"Row {row}: Container {containerNo} with CRN {crn} already exists.");
                            }

                            // Create new container entity
                            var container = new TmsContainerUpload
                            {
                                ShippingAgent = shippingAgent,
                                CRN = crn,
                                MasterBOL = masterBol,
                                ContainerNumber = containerNo,
                                ContainerSize = containerSize,
                                SealNumber = sealNo,
                                PlaceOfDeliveryCode = placeOfDeliveryCode,
                                PlaceOfDeliveryName = placeOfDeliveryName,
                                // Add any additional fields you need
                                UploadDate = DateTime.Now,
                                Status = "Uploaded", // Initial status,
                                AddedBy = _dataHelper.GetLoggedInuser()
                            };

                            // Add validation for other fields as needed
                            if (string.IsNullOrEmpty(container.ShippingAgent))
                            {
                                container.ShippingAgent =
                                    "[HLC] HAPAG-LLOYD (GHANA) LIMITED"; // Default from your sample
                            }

                            // Add the container to the database
                            _context.TmsContainerUploads.Add(container);
                            await _context.SaveChangesAsync();

                            successCount++;
                        }
                        catch (Exception ex)
                        {
                            errorCount++;
                            errors.Add($"Row {row}: {ex.Message}");
                            // Optional: Log the full exception details for debugging
                            // errors.Add($"Row {row}: {ex.ToString()}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorCount++;
                errors.Add($"Error processing Excel file: {ex.Message}");
            }

            return (successCount, errorCount, errors);
        }

        /*  public async Task<(int SuccessCount, int ErrorCount, List<string> Errors)> UploadTrucksFromExcelAsync(
              Stream fileStream)
          {
              var errors = new List<string>();
              int successCount = 0;
              int errorCount = 0;

              try
              {
                  using (var package = new ExcelPackage(fileStream))
                  {
                      var worksheet = package.Workbook.Worksheets[0]; // First sheet

                      if (worksheet == null || worksheet.Dimension == null)
                      {
                          errors.Add("The Excel file is empty or does not contain any data.");
                          return (0, 1, errors);
                      }

                      // Start from row 2 (skip header)
                      for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                      {
                          try
                          {
                              // Extract data from each column
                              var truckNo = worksheet.Cells[row, 2].Text;
                              var countryName = worksheet.Cells[row, 3].Text;
                              var axleTypeText = worksheet.Cells[row, 4].Text;
                              var color = worksheet.Cells[row, 5].Text;

                              // Validate required fields
                              if (string.IsNullOrEmpty(truckNo))
                              {
                                  throw new Exception($"Row {row}: Truck Number is a required field.");
                              }

                              if (string.IsNullOrEmpty(axleTypeText) || !int.TryParse(axleTypeText, out int axleType))
                              {
                                  throw new Exception($"Row {row}: Axle Type is required and must be a number.");
                              }

                              if (string.IsNullOrEmpty(countryName))
                              {
                                  throw new Exception($"Row {row}: Country Name is a required field.");
                              }

                              // Check if truck already exists
                              var existingTruck = await _context.TmsTruckRegisters
                                  .FirstOrDefaultAsync(t => t.TruckNo == truckNo);

                              if (existingTruck != null)
                              {
                                  throw new Exception($"Row {row}: Truck {truckNo} already exists.");
                              }

                              // Retrieve Country ID from Country Name
                              var country = await _context.Country
                                  .FirstOrDefaultAsync(c =>
                                      c.CountryName.ToLower() == countryName.ToLower() && !c.IsDeleted);

                              if (country == null)
                              {
                                  throw new Exception($"Row {row}: Country '{countryName}' not found in the database.");
                              }

                              // Create new truck entity
                              var truck = new TmsTruckRegister
                              {
                                  TruckNo = truckNo,
                                  CountryID = country.CountryID,
                                  AxleType = axleType,
                                  colour = color,
                                  IsAvailable = true, // Default value
                                  DateAdded = DateTime.Now,
                                  AddedBy = _dataHelper.GetLoggedInuser()
                              };

                              // Add the truck to the database
                              _context.TmsTruckRegisters.Add(truck);
                              await _context.SaveChangesAsync();
                              successCount++;
                          }
                          catch (Exception ex)
                          {
                              errorCount++;
                              errors.Add($"Row {row}: {ex.Message}");
                          }
                      }
                  }
              }
              catch (Exception ex)
              {
                  errorCount++;
                  errors.Add($"Error processing Excel file: {ex.Message}");
              }

              return (successCount, errorCount, errors);
          }*/

        public async Task<(int SuccessCount, int ErrorCount, List<string> Errors)> UploadTrucksFromExcelAsync(
            Stream fileStream)
        {
            var errors = new List<string>();
            int successCount = 0;
            int errorCount = 0;
            var batchSize = 300; // Process 100 rows at a time
            var batch = new List<TmsTruckRegister>();

            try
            {
                using (var package = new ExcelPackage(fileStream))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    if (worksheet?.Dimension == null)
                    {
                        errors.Add("Excel file is empty or invalid.");
                        return (0, 1, errors);
                    }
                    
                    //Load all existing truck numbers (uppercase) into memory for fast lookup
                    var existingTruckNos = new HashSet<string>(
                        await _context.TmsTruckRegisters
                            .Select(t => t.TruckNo.ToUpper())
                            .ToListAsync()
                    );

                    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                    {
                        try
                        {
                            var truckNoRaw = worksheet.Cells[row, 2].Text;
                            var truckNo = new string(truckNoRaw.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
                            var countryName = worksheet.Cells[row, 3].Text;
                            var axleTypeText = worksheet.Cells[row, 4].Text;
                            var color = worksheet.Cells[row, 5].Text;

                            // Validate
                            if (string.IsNullOrEmpty(truckNo))
                                throw new Exception($"Row {row}: Truck No is required.");
                            
                            if (existingTruckNos.Contains(truckNo))
                                throw new Exception($"Truck number '{truckNo}' already exists.");


                            if (!int.TryParse(axleTypeText, out int axleType))
                                throw new Exception($"Row {row}: Axle Type must be a number.");

                            var country = await _context.Country
                                .FirstOrDefaultAsync(c =>
                                    c.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase));

                            if (country == null)
                                throw new Exception($"Row {row}: Country '{countryName}' not found.");

                            // Add to batch
                            batch.Add(new TmsTruckRegister
                            {
                                Id = Guid.NewGuid(),
                                TruckNo = truckNo,
                                CountryID = country.CountryID,
                                AxleType = axleType,
                                colour = color,
                                IsAvailable = true,
                                DateAdded = DateTime.Now,
                                AddedBy = _dataHelper.GetLoggedInuser() 
                            });
                            
                            // skip duplicates in the same Excel sheet
                            existingTruckNos.Add(truckNo);

                            // Save batch if full
                            if (batch.Count >= batchSize)
                            {
                                await _context.BulkInsertAsync(batch); // Requires EF BulkExtensions
                                successCount += batch.Count;
                                batch.Clear();
                            }
                        }
                        catch (Exception ex)
                        {
                            errorCount++;
                            errors.Add($"Row {row}: {ex.Message}");
                            // _logger.LogError(ex, $"Error processing row {row}");
                        }
                    }

                    // Insert remaining records
                    if (batch.Any())
                    {
                        await _context.BulkInsertAsync(batch);
                        successCount += batch.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                errorCount++;
                errors.Add($"Failed to process Excel: {ex.Message}");
                //  _logger.LogError(ex, "Excel upload failed");
            }

            return (successCount, errorCount, errors);
        }
        
        
        // upload Drivers

// Keep the same tuple signature and batching approach as trucks
        public async Task<(int SuccessCount, int ErrorCount, List<string> Errors)> UploadDriversFromExcelAsync(
            Stream fileStream)
        {
            var errors = new List<string>();
            int successCount = 0;
            int errorCount = 0;
            var batchSize = 300;
            var batch = new List<TmsDriverRegistration>();

            try
            {
                using (var package = new ExcelPackage(fileStream))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    if (worksheet?.Dimension == null)
                    {
                        errors.Add("Excel file is empty or invalid.");
                        return (0, 1, errors);
                    }

                    // Use Licence No as unique key (case-insensitive, alphanumeric)
                    var existingLicenceNos = new HashSet<string>(
                        await _context.TmsDriverRegistrations
                            .Select(d => d.LicenseNo.ToUpper())
                            .ToListAsync()
                    );

                    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                    {
                        try
                        {
                            // Read cells (adjust indexes if your columns differ)
                            var firstName = worksheet.Cells[row, 1].Text?.Trim();
                            var lastName = worksheet.Cells[row, 2].Text?.Trim();
                            
                            var countryName = worksheet.Cells[row, 3].Text?.Trim();

                            var licRaw = worksheet.Cells[row, 4].Text;
                            var licenseNo = new string((licRaw ?? "").Where(char.IsLetterOrDigit).ToArray()).ToUpper();
                          

                            // Validations (parallel to the truck logic)
                            if (string.IsNullOrWhiteSpace(firstName))
                                throw new Exception($"First Name is required.");

                            if (string.IsNullOrWhiteSpace(lastName))
                                throw new Exception($"Last Name is required.");

                            if (string.IsNullOrWhiteSpace(licenseNo))
                                throw new Exception($"Licence No is required.");

                            if (existingLicenceNos.Contains(licenseNo))
                                throw new Exception($"Licence number '{licenseNo}' already exists.");

                            // Parse expiry date (handle both normal date text and Excel serials)
                            var country = await _context.Country
                                .FirstOrDefaultAsync(c =>
                                    c.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase));

                            if (country == null)
                            {
                                country = new Country
                                {
                                    CountryName = countryName,
                                    CreatedBy = _dataHelper.GetLoggedInuser()
                                    
                                };
                                _context.Country.Add(country);
                                await _context.SaveChangesAsync(); // Save so CountryID is generated
                            }

                            // Build entity (keep same patterns as trucks: DateAdded, AddedBy, etc.)
                            var driver = new TmsDriverRegistration
                            {
                                Id = Guid.NewGuid(),
                                FirstName = firstName,
                                LastName = lastName,
                                LicenseNo = licenseNo,
                                CountryID = country.CountryID,
                                DateAdded = DateTime.Now, // mirrors truck code
                                AddedBy = _dataHelper.GetLoggedInuser(), // mirrors truck code

                                LicenseExpireDate = DateTime.Now.AddYears(2),

                                IsDeleted = false
                            };

                            batch.Add(driver);

                            // Avoid duplicates in the same sheet
                            existingLicenceNos.Add(licenseNo);

                            // Flush batch
                            if (batch.Count >= batchSize)
                            {
                                await _context.BulkInsertAsync(batch); // same EF BulkExtensions strategy
                                successCount += batch.Count;
                                batch.Clear();
                            }
                        }
                        catch (Exception ex)
                        {
                            errorCount++;
                            errors.Add($"Row {row}: {ex.Message}");
                        }
                    }

                    // Insert any remaining
                    if (batch.Any())
                    {
                        await _context.BulkInsertAsync(batch);
                        successCount += batch.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                errorCount++;
                errors.Add($"Failed to process Excel: {ex.Message}");
            }

            return (successCount, errorCount, errors);
        }

    }
}