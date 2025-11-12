namespace CalculadoraEVTC.Services;

public interface IBusinessDayService
{
    bool IsBusinessDay(DateTime date);
    DateTime GetPreviousBusinessDay(DateTime date);
    List<DateTime> GetBusinessDaysBetween(DateTime startDate, DateTime endDate);
}

