using ITService.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ITService.Web.Controllers
{
    public class ServicesController : Controller
    {
        // In-memory list of services (clean and warning-free)
        private readonly List<Service> _services = new()
        {
            new()
            {
                Id = 1,
                Name = "Laptop Repair",
                Description = "Complete hardware and software diagnostics and repair for all laptop brands.",
                Price = 49.99m,
                DurationMinutes = 60
            },
            new()
            {
                Id = 2,
                Name = "Network Setup",
                Description = "Professional installation and configuration of home or office networks.",
                Price = 79.99m,
                DurationMinutes = 90
            },
            new()
            {
                Id = 3,
                Name = "Software Installation",
                Description = "Installation and configuration of essential software and tools.",
                Price = 29.99m,
                DurationMinutes = 30
            }
        };

        // Displays the list of services
        public IActionResult Index()
        {
            return View(_services);
        }

        // Displays details for a specific service
        public IActionResult Details(int id)
        {
            var service = _services.FirstOrDefault(s => s.Id == id);

            if (service == null)
                return NotFound();

            return View(service);
        }
    }
}
