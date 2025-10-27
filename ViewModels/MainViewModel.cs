using Liczniki_MP22.Models;
using Liczniki_MP22.Storage;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Liczniki_MP22.ViewModels
{
    public class MainViewModel
    {
        private readonly ICounterStorage _storage;

        public ObservableCollection<CounterModel> Counters { get; } =
            new ObservableCollection<CounterModel>();

        public string NewName { get; set; } = string.Empty;
        public string NewInitialValueText { get; set; } = "0";
        public string NewColorHex { get; set; } = "#2196F3";

        public ICommand AddCommand { get; }
        public ICommand SaveAllCommand { get; }

        public MainViewModel(ICounterStorage storage)
        {
            _storage = storage;
            AddCommand = new Command(AddCounter);
            SaveAllCommand = new Command(Save);
        }

        public void Load()
        {
            Counters.Clear();
            var data = _storage.Load();
            foreach (var c in data)
                Counters.Add(c);

            if (Counters.Count == 0)
            {
                Counters.Add(new CounterModel
                {
                    Name = "Counter",
                    InitialValue = 0,
                    Value = 0,
                    ColorHex = "#2196F3"
                });
                Save();
            }
        }

        private void AddCounter()
        {
            var name = string.IsNullOrWhiteSpace(NewName) ? "Counter" : NewName.Trim();
            var color = string.IsNullOrWhiteSpace(NewColorHex) ? "#2196F3" : NewColorHex.Trim();

            int initial = 0;
            _ = int.TryParse(NewInitialValueText, out initial);

            Counters.Add(new CounterModel
            {
                Name = name,
                InitialValue = initial,
                Value = initial,
                ColorHex = color
            });
            Save();

            NewName = string.Empty;
            NewInitialValueText = "0";
            NewColorHex = "#2196F3";
        }

        public void Increment(CounterModel item)
        {
            var idx = Counters.IndexOf(item);
            if (idx < 0) return;
            var copy = item.Clone();
            copy.Value++;
            Counters[idx] = copy;
            Save();
        }

        public void Decrement(CounterModel item)
        {
            var idx = Counters.IndexOf(item);
            if (idx < 0) return;
            var copy = item.Clone();
            copy.Value--;
            Counters[idx] = copy;
            Save();
        }

        public void Reset(CounterModel item)
        {
            var idx = Counters.IndexOf(item);
            if (idx < 0) return;
            var copy = item.Clone();
            copy.Value = copy.InitialValue;
            Counters[idx] = copy;
            Save();
        }

        public void Delete(CounterModel item)
        {
            if (Counters.Remove(item))
                Save();
        }

        public void UpdateName(CounterModel item, string name)
        {
            var idx = Counters.IndexOf(item);
            if (idx < 0) return;
            var copy = item.Clone();
            copy.Name = string.IsNullOrWhiteSpace(name) ? "Counter" : name.Trim();
            Counters[idx] = copy;
            Save();
        }

        public void UpdateColor(CounterModel item, string colorHex)
        {
            var idx = Counters.IndexOf(item);
            if (idx < 0) return;
            var copy = item.Clone();
            copy.ColorHex = string.IsNullOrWhiteSpace(colorHex) ? copy.ColorHex : colorHex.Trim();
            Counters[idx] = copy;
            Save();
        }

        public void Save()
        {
            _storage.Save(Counters.ToList());
        }

    }
}
