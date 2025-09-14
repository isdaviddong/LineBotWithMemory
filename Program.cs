var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache(); // 註冊記憶體快取服務，用於暫存歷史訊息
// Add services to the container.
// 登記你的 ChatHistory 儲存服務
builder.Services.AddSingleton<IChatHistoryStore, ChatHistoryMemoryStore>(); // 註冊自訂的 ChatHistory 儲存服務

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
   
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
