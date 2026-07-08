using ZoneArcade.BLL;
using ZoneArcade.DAL;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ZoneArcade.DAL.Models; 
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<SHOPContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SHOPContext")));
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(ZoneArcade.BLL.MappingProfile));
builder.Services.AddScoped<IProductsDAL, ProductDAL>();
builder.Services.AddScoped<IUsersDAL, UsersDAL>();
builder.Services.AddControllers().AddJsonOptions(x =>
    x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
// Registro de la BLL
builder.Services.AddScoped<IProductsbll, ProductBLL>();
builder.Services.AddScoped<IUsersBLL, UsersBLL>();
builder.Services.AddScoped<ICategoryDAL, CategoryDAL>();
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
var app = builder.Build();
;

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
