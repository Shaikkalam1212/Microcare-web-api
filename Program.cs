using Microcore.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<TaskAPIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AppointmentApiConnectionString"))
);



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseCors("AllowAngularApp");
app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGet("/", () => "API is running");
app.MapControllers();

app.Run();
