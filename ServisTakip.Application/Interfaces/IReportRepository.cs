using ServisTakip.Domain.Dtos;

namespace ServisTakip.Application.Interfaces;

public interface IReportRepository
{
    Task<DashboardStatsDto> GetDashboardStatsAsync();
}