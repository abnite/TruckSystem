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
    public class GenerateClass
	{
        public readonly TruckDbContext Db;
        private readonly IHttpContextAccessor accessor;

        public GenerateClass(TruckDbContext Db)
        {
            
            this.Db = Db;

        }



        public async Task<int> GetNumberOfNights(DateTime startDate, DateTime endDate)
        {
            if (endDate < startDate)
            {

            }

            int totalDaydsds = (int)(endDate - startDate).Days;

            // var gettesting = Db.TruckEntries.Count();
            // Create a list of holidays that the truck will be skipping
            /* List<DateTime> holidays = new List<DateTime>();
              holidays.Add(new DateTime(2023, 7, 4)); // Independence Day
              holidays.Add(new DateTime(2023, 9, 4)); // Labor Day
              holidays.Add(new DateTime(2023, 11, 23)); // Thanksgiving Day
              holidays.Add(new DateTime(2023, 12, 25)); // Christmas Da*/

            var holidays = await Db.publicHolidays.Where(i => i.IsDeleted == false).Select(i => Convert.ToDateTime(i.PublicHolidayDate)).ToListAsync();

            // Calculate the number of days between the start and end dates
            //int totalDays = (int)(endDate - startDate).Days;
            int totalDays = (endDate - startDate).Days;
            if (totalDays < 1)
            { 
                totalDays = 0;
            }
            else
            { 
            // Subtract the number of Sundays between the two dates
            int sundays = Enumerable.Range(0, totalDays).Count(x => startDate.AddDays(x).DayOfWeek == DayOfWeek.Sunday);
            totalDays -= sundays;

            // Subtract the number of holidays that fall between the two dates
            int holidaysBetweenDates = holidays.Count(x => x >= startDate && x <= endDate && x.DayOfWeek != DayOfWeek.Sunday);
            totalDays -= holidaysBetweenDates;
            }

            // Subtract one additional night for the truck's rest
           // totalDays--;

            // Return the remaining number of nights
            return totalDays;
        }

    }
}

