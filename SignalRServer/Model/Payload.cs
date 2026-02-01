namespace SignalRServer.Model
{
    using MessagePack;

    [MessagePackObject] // Đánh dấu class này có thể serialize bằng MessagePack
    public class Payload
    {
        [Key(0)] // Gán chỉ số cho từng thuộc tính
        public Guid Id { get; set; }

        [Key(1)]
        public string Name { get; set; } = string.Empty;

        [Key(2)]
        public double Value { get; set; }

        [Key(3)]
        public DateTime Timestamp { get; set; }

        [Key(4)]
        public int[] Statistics { get; set; } = Array.Empty<int>();
    }
}
