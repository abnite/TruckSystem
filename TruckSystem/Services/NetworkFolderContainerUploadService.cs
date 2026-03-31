using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using TruckSystem.Data;
using TruckSystem.Models;

namespace TruckSystem.Services
{
   public interface INetworkFolderContainerUploadService
    {
        Task<(int TotalFiles, int SuccessCount, int ErrorCount, List<string> Errors)> ProcessFilesFromNetworkFolderAsync(string folderPath);
    }

    public class NetworkFolderContainerUploadService : INetworkFolderContainerUploadService
    {
        private readonly TruckDbContext _context;
        private readonly ILogger<NetworkFolderContainerUploadService> _logger;

        public NetworkFolderContainerUploadService(TruckDbContext context, ILogger<NetworkFolderContainerUploadService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<(int TotalFiles, int SuccessCount, int ErrorCount, List<string> Errors)> ProcessFilesFromNetworkFolderAsync(string folderPath)
        {
            var errors = new List<string>();
            int totalFiles = 0;
            int totalSuccessCount = 0;
            int totalErrorCount = 0;

            try
            {
                // Verify network folder exists and is accessible
                if (!Directory.Exists(folderPath))
                {
                    errors.Add($"Network folder not found or inaccessible: {folderPath}");
                    return (0, 0, 1, errors);
                }

                // Get all Excel files in the folder
                var excelFiles = Directory.GetFiles(folderPath, "*.xlsx");
                totalFiles = excelFiles.Length;

                if (totalFiles == 0)
                {
                    errors.Add("No Excel files found in the specified folder");
                    return (0, 0, 0, errors);
                }

                // Process each file
                foreach (var filePath in excelFiles)
                {
                    try
                    {
                        _logger.LogInformation($"Processing file: {filePath}");

                        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                        {
                            var (successCount, errorCount, fileErrors) = await ProcessExcelFileAsync(stream);
                            
                            totalSuccessCount += successCount;
                            totalErrorCount += errorCount;
                            errors.AddRange(fileErrors);

                            if (errorCount == 0)
                            {
                                // Archive successfully processed file
                                ArchiveFile(filePath, true);
                                _logger.LogInformation($"Successfully processed file: {filePath}");
                            }
                            else
                            {
                                // Move failed file to error folder
                                ArchiveFile(filePath, false);
                                _logger.LogWarning($"File processed with errors: {filePath}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        totalErrorCount++;
                        errors.Add($"Error processing file {Path.GetFileName(filePath)}: {ex.Message}");
                        _logger.LogError(ex, $"Error processing file {filePath}");
                        
                        // Move problematic file to error folder
                        ArchiveFile(filePath, false);
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add($"General error accessing network folder: {ex.Message}");
                _logger.LogError(ex, "Error accessing network folder");
                totalErrorCount++;
            }

            return (totalFiles, totalSuccessCount, totalErrorCount, errors);
        }

        private async Task<(int SuccessCount, int ErrorCount, List<string> Errors)> ProcessExcelFileAsync(Stream fileStream)
        {
            var errors = new List<string>();
            int successCount = 0;
            int errorCount = 0;

            try
            {
                using (var package = new ExcelPackage(fileStream))
                {
                    var worksheet = package.Workbook.Worksheets[0];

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

                            // Check for duplicates
                            var existingContainer = await _context.TmsContainerUploads
                                .FirstOrDefaultAsync(c => c.ContainerNumber == containerNo && c.CRN == crn && c.MasterBOL == masterBol);

                            if (existingContainer != null)
                            {
                                throw new Exception($"Row {row}: Container {containerNo} with CRN {crn} already exists.");
                            }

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
                                UploadDate = DateTime.Now,
                                Status = "Uploaded"
                            };

                            if (string.IsNullOrEmpty(container.ShippingAgent))
                            {
                                container.ShippingAgent = "[HLC] HAPAG-LLOYD (GHANA) LIMITED";
                            }

                            _context.TmsContainerUploads.Add(container);
                            await _context.SaveChangesAsync();

                            successCount++;
                        }
                        catch (Exception ex)
                        {
                            errorCount++;
                            errors.Add($"Row {row}: {ex.Message}");
                            _logger.LogError(ex, $"Error processing row {row} in file");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorCount++;
                errors.Add($"Error processing Excel file: {ex.Message}");
                _logger.LogError(ex, "Error processing Excel file");
            }

            return (successCount, errorCount, errors);
        }

        private void ArchiveFile(string filePath, bool success)
        {
            try
            {
                var fileName = Path.GetFileName(filePath);
                var archiveBasePath = Path.Combine(Path.GetDirectoryName(filePath), "Archive");
                var archivePath = Path.Combine(archiveBasePath, success ? "Processed" : "Errors");
                
                // Ensure archive directories exist
                Directory.CreateDirectory(archivePath);

                var destinationPath = Path.Combine(archivePath, fileName);
                
                // Handle duplicate filenames
                int counter = 1;
                while (File.Exists(destinationPath))
                {
                    var newFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{counter}{Path.GetExtension(fileName)}";
                    destinationPath = Path.Combine(archivePath, newFileName);
                    counter++;
                }

                File.Move(filePath, destinationPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error archiving file {filePath}");
                throw;
            }
        }
    }
}