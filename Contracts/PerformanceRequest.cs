namespace Lavrova_LR2.Contracts
{
    public record PerformanceRequest(
    string Title,
    string Description,
    string Genre,
    Guid TheatreId,
    string Contact,      // одно контактное поле
    DateTime StartTime,
    int DurationMinutes
    );
    public class UpdatePerformanceDateRequest
    {
        public DateTime StartTime { get; set; }
    }


}
