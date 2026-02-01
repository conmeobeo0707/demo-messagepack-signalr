using MessagePack;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using SignalRServer.Model;
Console.OutputEncoding = System.Text.Encoding.UTF8;
var builder = WebApplication.CreateBuilder();

// Gộp cấu hình SignalR vào một nơi duy nhất
builder.Services.AddSignalR(options => {
    options.EnableDetailedErrors = true;
    options.MaximumReceiveMessageSize = null; // Quan trọng để gửi 10,000 tin nhắn dồn dập
    
})
.AddMessagePackProtocol(); // Server luôn sẵn sàng cả 2, Client chọn cái nào Server dùng cái đó

var app = builder.Build();
app.MapHub<BenchmarkHub>("/benchmark");
app.Run();

// Hub đơn giản để nhận dữ liệu
public class BenchmarkHub : Hub
{
    public void SendData(Payload data)
    {
        // Server nhận dữ liệu và không làm gì cả để đo tốc độ truyền thuần túy
    }
}

