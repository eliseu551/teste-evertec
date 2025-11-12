namespace CalculadoraEVTC.Services;

public class BusinessDayService : IBusinessDayService
{
    public bool IsBusinessDay(DateTime date)
    {
        return date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday;
    }

    public DateTime GetPreviousBusinessDay(DateTime date)
    {
        var previousDay = date.AddDays(-1);
        
        while (!IsBusinessDay(previousDay))
        {
            previousDay = previousDay.AddDays(-1);
        }
        
        return previousDay;
    }

    public List<DateTime> GetBusinessDaysBetween(DateTime startDate, DateTime endDate)
    {
        var businessDays = new List<DateTime>();
        var currentDate = startDate;

        while (currentDate < endDate)
        {
            if (IsBusinessDay(currentDate))
            {
                businessDays.Add(currentDate);
            }
            currentDate = currentDate.AddDays(1);
        }

        return businessDays;
    }
}

