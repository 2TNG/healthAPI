using HealthDataAPI2.Data;
using HealthDataAPI2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthDataAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthDataController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<HealthDataController> _logger;

        public HealthDataController(AppDbContext dbContext, ILogger<HealthDataController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        [HttpPost("send")]
        public async Task<IActionResult> ReceiveData([FromBody] HealthDataDto data)
        {
            try
            {
                var healthData = new HealthData
                {
                    Temperature = data.temp,
                    HeartRate = data.hr,
                    SpO2 = data.spo2,
                    Timestamp = string.IsNullOrEmpty(data.time) ? DateTime.Now : DateTime.Parse(data.time),
                };

                _dbContext.HealthReadings.Add(healthData);
                await _dbContext.SaveChangesAsync();

                return Ok(new { message = "Success"});
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving data");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("latest")]
        public async Task<IActionResult> GetLatest()
        {
            var latest = await _dbContext.HealthReadings
                .OrderByDescending(x => x.Timestamp)
                .FirstOrDefaultAsync();

            if (latest == null)
                return NotFound(new { message = "No data" });

            return Ok(new
            {
                temp = latest.Temperature,
                hr = latest.HeartRate,
                spo2 = latest.SpO2,
                time = latest.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")
            });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory([FromQuery] int limit = 100)
        {
            var history = await _dbContext.HealthReadings
                .OrderByDescending(x => x.Timestamp)
                .Take(limit)
                .Select(x => new
                {
                    temp = x.Temperature,
                    hr = x.HeartRate,
                    spo2 = x.SpO2,
                    time = x.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")
                })
                .ToListAsync();

            return Ok(history);
        }
    }
}