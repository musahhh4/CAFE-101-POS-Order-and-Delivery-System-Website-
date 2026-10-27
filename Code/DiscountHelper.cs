using System;
using System.Data.SqlClient;

namespace Cafe101Website.Code
{
    public static class DiscountHelper
    {
        public const decimal BirthdayRate = 0.10m;

        public static bool IsBirthdayToday(DateTime? dob)
        {
            if (!dob.HasValue) return false;

            DateTime today = DateTime.Today;
            DateTime d = dob.Value;

            // Born on 29 Feb: gets the discount on 28 Feb in non-leap years
            if (d.Month == 2 && d.Day == 29 && !DateTime.IsLeapYear(today.Year))
                return today.Month == 2 && today.Day == 28;

            return d.Month == today.Month && d.Day == today.Day;
        }

        public static decimal GetBirthdayDiscount(DateTime? dob, decimal subtotal)
        {
            return IsBirthdayToday(dob) ? Math.Round(subtotal * BirthdayRate, 2) : 0m;
        }

        // Reads the logged-in user's birthday from the Users table
        public static DateTime? GetUserDob(object userId)
        {
            if (userId == null) return null;

            var dt = DatabaseHelper.GetDataTable(
                "SELECT DateOfBirth FROM Users WHERE UserID = @id",
                new SqlParameter("@id", (int)userId));

            if (dt.Rows.Count == 0 || dt.Rows[0]["DateOfBirth"] == DBNull.Value) return null;
            return (DateTime)dt.Rows[0]["DateOfBirth"];
        }
    }
}