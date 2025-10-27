namespace Liczniki_MP22.Models
{
    public sealed class CounterModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public int InitialValue { get; set; }
        public int Value { get; set; }
        public string ColorHex { get; set; } = "#2196F3";

        public CounterModel Clone() => new()
        {
            Id = this.Id,
            Name = this.Name,
            InitialValue = this.InitialValue,
            Value = this.Value,
            ColorHex = this.ColorHex
        };
    }
}
