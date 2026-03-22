namespace UrbanStep.Application.UseCaseDTO.StatisticsDTO
{
    public sealed class RevenueStatisticsPointDTO
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }
}

