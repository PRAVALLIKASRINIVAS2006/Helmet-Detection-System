using Microsoft.AspNetCore.Mvc;
using TrafficAI.API.Data;
using TrafficAI.API.Models;

namespace TrafficAI.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class TrafficController : ControllerBase
    {

        private readonly TrafficDbContext _context;

        public TrafficController(TrafficDbContext context)
        {
            _context = context;
        }

        [HttpPost]

        public IActionResult AddTrafficData(TrafficData data)
        {

            data.SignalTime = CalculateSignal(data.VehicleCount);

            _context.TrafficDatas.Add(data);

            _context.SaveChanges();

            return Ok(data);
        }

        private int CalculateSignal(int vehicles)
        {

            if (vehicles <= 5)
                return 10;

            if (vehicles <= 15)
                return 20;

            return 30;

        }
    }
}