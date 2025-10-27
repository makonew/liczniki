using System.Text.Json;
using Liczniki_MP22.Models;
using Microsoft.Maui.Storage;

namespace Liczniki_MP22.Storage
{
    public class JsonCounterStorage : ICounterStorage
    {
        private readonly string _path;
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public JsonCounterStorage()
        {
            var dir = FileSystem.AppDataDirectory;
            _path = Path.Combine(dir, "counters.json");
        }

        public List<CounterModel> Load()
        {
            try
            {
                if (!File.Exists(_path)) return new List<CounterModel>();
                var json = File.ReadAllText(_path);
                var data = JsonSerializer.Deserialize<List<CounterModel>>(json, Options);
                return data ?? new List<CounterModel>();
            }
            catch
            {
                return new List<CounterModel>();
            }
        }

        public void Save(IEnumerable<CounterModel> counters)
        {
            try
            {
                var tmp = _path + ".tmp";
                var json = JsonSerializer.Serialize(counters, Options);
                File.WriteAllText(tmp, json);
                if (File.Exists(_path)) File.Delete(_path);
                File.Move(tmp, _path);
            }
            catch
            {
               
            }
        }
    }
}