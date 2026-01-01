using ExpenseWise.Application.DTOs;

namespace ExpenseWise.Application.Interfaces;

public interface IReportService
{
    Task<IEnumerable<ReportEntryDto>> GetCategoryBreakdownAsync(string userId, DateTime start, DateTime end, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReportEntryDto>> GetDailySpendingAsync(string userId, DateTime start, DateTime end, CancellationToken cancellationToken = default);
}
