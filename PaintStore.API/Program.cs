using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PaintStore.API.DataAccess;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();


// Migrations ----- 数据迁移 ----- 合理的记录变化 ---- 自动apply到不同的环境中去
//当数据库结构发生变化时，比如User Table加一个column （IsVIP）
builder.Services.AddControllers().AddJsonOptions(x=>x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddDbContext<PaintStoreDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("PaintStoreDb")));

var app = builder.Build();

// // Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

app.UseHttpsRedirection();

app.MapControllers();

app.Run();


