using AutoMapper;
using CRM_OrionTek_API.Data;
using CRM_OrionTek_API.Services.ClientService;
using CRM_OrionTek_API.Services.LocationService;
using CRM_OrionTek_API.Utilities;
using MeditodApi.Services.LocationService;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using NetTopologySuite.Geometries;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
    options.AddPolicy("New Policy", builder =>
    {
        builder.AllowAnyOrigin()
           .AllowAnyHeader()
           .AllowAnyMethod();
    });
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(provider => new MapperConfiguration(cfg =>
{
    var geometryFactory = provider.GetRequiredService<GeometryFactory>();
    cfg.AddProfile(new AutoMapperProfiles(geometryFactory));
}).CreateMapper());


builder.Services.AddScoped<IClient, ClientService>();
builder.Services.AddScoped<ILocation, LocationService>();
builder.Services.AddSingleton<GeometryFactory>(NtsGeometryServices.Instance.CreateGeometryFactory(srid:4326));

builder.Services.AddDbContext<Context>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("connection"), sqlServer => sqlServer.UseNetTopologySuite());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
app.UseCors("New Policy");
app.Run();
