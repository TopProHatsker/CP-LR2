using System;

namespace Lavrova_LR2.Contracts
{
    public record PerformanceResponse(
    Guid Id,
    string Title,
    string Description,
    string Genre,
    int RegisteredCount,
    string TheatreName,
    string Contact,      //одно поле
    DateTime StartTime,
    int DurationMinutes
);

}
