using MessagePack;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using SignalClient.Model;
using System.Diagnostics;
using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8;
string serverUrl = "https://localhost:57016/benchmark";
int messageCount = 1000000;
// 1. CHỌN GIAO THỨC ĐỂ TEST
bool useMessagePack = true; // Đặt thành false để test JSON mặc định trước

var connectionBuilder = new HubConnectionBuilder()
    .WithUrl("https://localhost:57016/benchmark", options => {
        options.Transports = HttpTransportType.WebSockets;
        options.SkipNegotiation = true;

        // QUAN TRỌNG: Bỏ qua kiểm tra chứng chỉ SSL trên localhost
        //options.HttpMessageHandlerFactory = (handler) => {
        //    if (handler is HttpClientHandler clientHandler)
        //        clientHandler.ServerCertificateCustomValidationCallback = (a, b, c, d) => true;
        //    return handler;
        //};
    });

// Chỉ thêm MessagePack nếu biến useMessagePack = true
if (useMessagePack)
{
    connectionBuilder.AddMessagePackProtocol();
}

var connection = connectionBuilder.Build();
await connection.StartAsync();

// 2. CHUẨN BỊ DỮ LIỆU MẪU (Payload phức tạp một chút)
var payload = new Payload
{
    Id = Guid.NewGuid(),
    Name = "Thiết bị cảm biến số 01 - Khu vực sản xuất",
    Value = 99.99,
    Timestamp = DateTime.Now,
    Statistics = Enumerable.Range(0, 100).ToArray() // 100 số nguyên
};

Console.WriteLine($"Đang test với: {(useMessagePack ? "MessagePack" : "JSON")}");
Console.WriteLine("Đang khởi động (Warm-up)...");
for (int i = 0; i < 100; i++) await connection.InvokeAsync("SendData", payload);

// 3. BẮT ĐẦU ĐO
Console.WriteLine($"Đang gửi {messageCount} tin nhắn...");
var sw = Stopwatch.StartNew();

var tasks = new List<Task>();
for (int i = 0; i < messageCount; i++)
{
    tasks.Add(connection.InvokeAsync("SendData", payload));
}

await Task.WhenAll(tasks);
sw.Stop();

// 4. IN KẾT QUẢ
Console.WriteLine("-----------------------------------------");
Console.WriteLine($"Tổng thời gian: {sw.ElapsedMilliseconds} ms");
Console.WriteLine($"Tốc độ trung bình: {messageCount / sw.Elapsed.TotalSeconds:F2} msg/s");
Console.WriteLine("-----------------------------------------");

// Đo kích thước JSON
var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(payload);

// Đo kích thước MessagePack
var msgPackBytes = MessagePackSerializer.Serialize(payload);

Console.WriteLine("\n--- SO SÁNH BĂNG THÔNG ---");
Console.WriteLine($"Kích thước JSON:        {jsonBytes.Length} bytes");
Console.WriteLine($"Kích thước MessagePack: {msgPackBytes.Length} bytes");
Console.WriteLine($"Tiết kiệm được:         {100.0 * (jsonBytes.Length - msgPackBytes.Length) / jsonBytes.Length:F2}% băng thông");


await connection.StopAsync();