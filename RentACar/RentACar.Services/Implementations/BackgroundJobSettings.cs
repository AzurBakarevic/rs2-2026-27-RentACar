namespace RentACar.Services.Implementations;

public class BackgroundJobSettings
{
    public const string SectionName = "BackgroundJobs";

    public int ReservationJobsIntervalSeconds { get; set; }
    public int ReservationJobsBatchSize { get; set; }
    public int RecommendationTrainingIntervalSeconds { get; set; }

    public void Validate()
    {
        if (ReservationJobsIntervalSeconds <= 0 || ReservationJobsBatchSize <= 0)
        {
            throw new InvalidOperationException(
                "Reservation job settings are missing. Set BackgroundJobs__ReservationJobsIntervalSeconds and BackgroundJobs__ReservationJobsBatchSize in the .env file.");
        }

        if (RecommendationTrainingIntervalSeconds <= 0)
        {
            throw new InvalidOperationException(
                "Recommendation training interval is missing. Set BackgroundJobs__RecommendationTrainingIntervalSeconds in the .env file.");
        }
    }
}
