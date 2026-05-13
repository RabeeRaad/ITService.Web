namespace ITService.Web.Models
{
    // Represents a single IT service that can be booked
    public class Service
    {
        // Unique ID for each service
        public int Id { get; set; }

        // Name of the service (nullable to avoid CS8618 warnings)
        public string? Name { get; set; }

        // Detailed description of the service (nullable to avoid CS8618 warnings)
        public string? Description { get; set; }

        // Price of the service
        public decimal Price { get; set; }

        // Estimated duration in minutes
        public int DurationMinutes { get; set; }
    }
}
