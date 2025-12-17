using App_Idempotency.Behavior;
using App_Idempotency.Context;
using App_Idempotency.Implements;
using App_Idempotency.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
#region steps add swagger
// how can run swagger automatic when run project . 
/*
 1. add package <PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
 2. add this services ==> builder.Services.AddSwaggerGen();
 3. add this middelware
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
 4. add this LaunchSettings . json 
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7130;http://localhost:5062",
 */
#endregion

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<Dbcontext>(op =>
{
    op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped(typeof(IRepo<>), typeof(Repo<>));
builder.Services.AddScoped<IIdempotency, Idempotency>();

builder.Services.AddMediatR(
    typeof(Program).Assembly
);
//builder.Services.AddMediatR(cfg =>
//{
//    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
//});

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(IdempotenetPiplineBehavior<,>)
);



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
