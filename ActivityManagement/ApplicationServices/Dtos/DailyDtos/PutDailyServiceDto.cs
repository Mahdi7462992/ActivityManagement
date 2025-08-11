namespace ActivityManagement.ApplicationServices.Dtos.DailyDtos
{
    public class PutDailyServiceDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
    }
}
