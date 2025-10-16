using WeatherForecastAPI.Models;

namespace WeatherForecastAPI.Services
{
    public class WeatherService
    {
        private static List<WeatherRecord> _records = new List<WeatherRecord>();

        public List<WeatherRecord> GetAll() => _records;

        public WeatherRecord? GetById(int id) => _records.FirstOrDefault(r => r.Id == id);

        public void Add(WeatherRecord record)
        {
            record.Id = _records.Count + 1;
            _records.Add(record);
        }

        public bool Update(int id, WeatherRecord updated)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.City = updated.City;
            existing.TemperatureC = updated.TemperatureC;
            existing.Condition = updated.Condition;
            existing.Date = updated.Date;

            return true;
        }

        public bool Delete(int id)
        {
            var record = GetById(id);
            if (record == null) return false;
            _records.Remove(record);
            return true;
        }
    }
}
