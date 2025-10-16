using Microsoft.AspNetCore.Mvc;
using WeatherForecastAPI.Models;
using WeatherForecastAPI.Services;

namespace WeatherForecastAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly WeatherService _service;

        public WeatherController()
        {
            _service = new WeatherService();
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var record = _service.GetById(id);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpPost]
        public IActionResult Create(WeatherRecord record)
        {
            _service.Add(record);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, WeatherRecord record)
        {
            if (!_service.Update(id, record)) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Delete(id)) return NotFound();
            return NoContent();
        }

        [HttpGet("current/{city}")]
        public async Task<IActionResult> GetCurrentWeatjer(string city, [FromServices] ExternalWeatherService external)
        {
            var data = await external.GetCurrentWeatherAsync(city);
            if (data == null) return NotFound();
            return Ok(data);
        }
    }
}
