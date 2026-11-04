using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EnvironmentService.Domain;

namespace EnvironmentService.Application.Interfaces;

public interface IExcursionRepository
{
    Task<List<ExcursionEntity>> GetByZoneAndDateRangeAsync(
        string zoneId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);
}
