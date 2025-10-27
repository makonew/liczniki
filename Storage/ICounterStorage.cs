using Liczniki_MP22.Models;


namespace Liczniki_MP22.Storage
{

    public interface ICounterStorage
    {
        List<CounterModel> Load();
        void Save(IEnumerable<CounterModel> counters);
    }
}
