using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.ApplicationClass
{
    public class DataHelper
    {
        public UserManager<ApplicationUser> userManager;
        public SignInManager<ApplicationUser> SignInManager;
        public readonly RoleManager<ApplicationRoles> RoleManager;
        public readonly TruckDbContext Db;
        private IHttpContextAccessor accessor;

        const string AllChars = "ABCDEFGHJKLMNPQRSTUVWXYZ123456789";
        const string NumberChars = "0123456789";
        const string Alphabets = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        private static readonly Random _random = new Random();

        public DataHelper(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> SignInManager,
            RoleManager<ApplicationRoles> RoleManager, TruckDbContext Db, IHttpContextAccessor accessor)
        {
            this.SignInManager = SignInManager;
            this.RoleManager = RoleManager;
            this.userManager = userManager;
            this.Db = Db;
            this.accessor = accessor;

        }
        public ApplicationUser GetLoggedInuser()
        {
             var User = accessor.HttpContext.User.Identity.Name;
            return userManager.FindByNameAsync(User).Result;
           // return null;

        }

        public int getUserLocation()
        {
            var User = accessor.HttpContext.User.Identity.Name;
            var getLocation = Db.Users.Where(i => i.UserName == User).FirstOrDefault();
            return getLocation.Location;

        }

      

        public static string CapitalizeWords(string value)
        {
            if (value == null)
                throw new ArgumentNullException("value");
            if (value.Length == 0)
                return value;
            StringBuilder result = new StringBuilder(value);
            result[0] = char.ToUpper(result[0]);
            for (int i = 1; i < result.Length; ++i)
            {
                if (char.IsWhiteSpace(result[i - 1]))
                    result[i] = char.ToUpper(result[i]);
            }

            return result.ToString();
        }

        public int GetNumberOfNights(DateTime startDate, DateTime endDate)
        {
            // Create a list of holidays that the truck will be skipping
           /* List<DateTime> holidays = new List<DateTime>();
            holidays.Add(new DateTime(2023, 7, 4)); // Independence Day
            holidays.Add(new DateTime(2023, 9, 4)); // Labor Day
            holidays.Add(new DateTime(2023, 11, 23)); // Thanksgiving Day
            holidays.Add(new DateTime(2023, 12, 25)); // Christmas Day*/

            var holidays = Db.publicHolidays.Where(i => i.IsDeleted == false).Select(i=>Convert.ToDateTime(i.PublicHolidayDate)).ToList();

            // Calculate the number of days between the start and end dates
            int totalDays = (int)(endDate - startDate).TotalDays;

            // Subtract the number of Sundays between the two dates
            int sundays = Enumerable.Range(0, totalDays)
                                     .Count(x => startDate.AddDays(x).DayOfWeek == DayOfWeek.Sunday);
            totalDays -= sundays;

            // Subtract the number of holidays that fall between the two dates
            int holidaysBetweenDates = holidays.Count(x => x >= startDate && x <= endDate && x.DayOfWeek != DayOfWeek.Sunday);
            totalDays -= holidaysBetweenDates;

            // Subtract one additional night for the truck's rest
            totalDays--;

            // Return the remaining number of nights
            return totalDays;
        }
        public async Task<string> GenerateTransferNoteNo(int truckEntryId)
        {
            var getEntry = await Db.TruckEntries.Where(i => i.TruckEntryId == truckEntryId).Include(i=>i.Unit).FirstOrDefaultAsync();

            var location = getEntry.Unit.UnitName.Substring(0, 2).ToUpper();
            var getyear = (DateTime.UtcNow.Year);
            var lastTwoDigits = getyear % 100;
            var currentMonth = DateTime.UtcNow.Month;
            var token = new string(Enumerable.Repeat(AllChars, 2).Select(n => n[_random.Next(n.Length)]).ToArray());
            var interchange = new string(Enumerable.Repeat(NumberChars, 9).Select(n => n[_random.Next(n.Length)]).ToArray());
            var interchangeNo = location+"-"+"TN" +"-" + interchange+"-"+currentMonth + getyear;

            var validate = await Db.TransferNotes.Where(i => i.TransferNoteNo == interchangeNo).CountAsync();
            if (string.IsNullOrEmpty(interchangeNo))
            {
                await GenerateTransferNoteNo(truckEntryId); 
            }
            if(validate>0)
            {
                await GenerateTransferNoteNo(truckEntryId);
            }

            return interchangeNo;
        }
        public async Task<string> GenerateInterchange(int truckEntryId)
        {
            var getEntry = await Db.TruckEntries.Where(i => i.TruckEntryId == truckEntryId).Include(i=>i.Unit).FirstOrDefaultAsync();

            var location = getEntry.Unit.UnitName.Substring(0, 2).ToUpper();
            var getyear = (DateTime.UtcNow.Year);
            var lastTwoDigits = getyear % 100;
            var currentMonth = DateTime.UtcNow.Month;
            var token = new string(Enumerable.Repeat(AllChars, 2).Select(n => n[_random.Next(n.Length)]).ToArray());
            var interchange = new string(Enumerable.Repeat(NumberChars, 9).Select(n => n[_random.Next(n.Length)]).ToArray());
            var interchangeNo = location +"-" + interchange+"-"+currentMonth+"-" + getyear;

            var validate = await Db.Interchanges.Where(i => i.InterchangeNo == interchangeNo).CountAsync();
            if (string.IsNullOrEmpty(interchangeNo))
            {
                await GenerateInterchange(truckEntryId); 
            }
            if(validate>0)
            {
                await GenerateInterchange(truckEntryId);
            }

             return interchangeNo;
        }
        
        public async Task<string> GenerateTmsInterchange(Guid truckEntryId)
        {
            const int maxRetryAttempts = 50;
            int attempt = 0;
            string interchangeNo = null;
    
            while (attempt < maxRetryAttempts)
            {
                attempt++;
        
                // Get truck entry data
                var truckEntry = await Db.TmsTruckEntries
                    .Where(i => i.Id == truckEntryId)
                    .Include(i => i.Unit)
                    .FirstOrDefaultAsync();

                if (truckEntry?.Unit == null)
                    throw new ArgumentException("Truck entry or associated unit not found");
                
                // Determine location prefix based on keywords
                string locationPrefix;
                var unitName = truckEntry.Unit.UnitName.ToLower();

                if (unitName.Contains("reefer"))
                {
                    locationPrefix = "RF";
                }
                else if (unitName.Contains("Unity"))
                {
                    locationPrefix = "UN";
                }
                else if (unitName.Contains("Devanning")||unitName.Contains("Transit"))
                {
                    locationPrefix = "TS";
                }
                else if (unitName.Contains("3") || unitName.Contains("mps"))
                {
                    locationPrefix = "T3";
                }
                else if (unitName.Contains("2"))
                {
                    locationPrefix = "T2";
                }
                else if (unitName.Contains("1"))
                {
                    locationPrefix = "T1";
                }
                else
                {
                    locationPrefix = truckEntry.Unit.UnitName.Length >= 2 
                        ? truckEntry.Unit.UnitName.Substring(0, 2).ToUpper()
                        : truckEntry.Unit.UnitName.ToUpper().PadRight(2, 'X');
                }


               /* // Generate components
                var locationPrefix = truckEntry.Unit.UnitName.Length >= 2 
                    ? truckEntry.Unit.UnitName.Substring(0, 2).ToUpper()
                    : truckEntry.Unit.UnitName.ToUpper().PadRight(2, 'X');*/
            
                var now = DateTime.UtcNow;
                var randomSuffix = new string(Enumerable.Repeat(NumberChars, 6)
                    .Select(s => s[_random.Next(s.Length)]).ToArray());
        
                // Format: LOC-123456-MM-YY
                interchangeNo = $"{locationPrefix}-{randomSuffix}-{now.Month:D2}-{now:yy}";

                // Validate uniqueness
                var exists = await Db.TmsInterchanges
                    .AnyAsync(i => i.InterchangeNo == interchangeNo);
            
                if (!exists)
                {
                    return interchangeNo;
                }
            }

            throw new Exception($"Failed to generate unique interchange number after {maxRetryAttempts} attempts");
        }
        
        public bool IsCurrentUserAdmin()
        {
            var username = accessor.HttpContext?.User?.Identity?.Name;

            if (string.IsNullOrEmpty(username))
                return false;

            var user = userManager.FindByNameAsync(username).Result;

            if (user == null)
                return false;

            return userManager.IsInRoleAsync(user, "Admin").Result;
        }


    }
}
