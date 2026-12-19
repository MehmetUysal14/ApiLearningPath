using ApiWebhookLearning.Models;
using PersonController.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");


// app.MapGet("/person", () =>
// {
//     Person person = new Person{Id = 1, Name="Mehmet", Age = 22, Department = "Software Engineering"};
//     return person;
// });

app.MapGet("/person", () =>
{
    Person person = new Person {Id=1, Name="Mehmet", Age = 22, Department = "Software Engineering"};

    // var anonymousPerson = new {
    //     Id = person.Id,
    //     Name = person.Name
    // };
    
    PersonDto personDto = new PersonDto{
        Id = person.Id,
        Name = person.Name
    };

    return personDto;
});


app.Run();

public class Person
{
    public int Id {get; set;}
    public string? Name {get; set;}
    public int Age {get; set;}
    public string? Department {get; set;}
}

public class PersonDto{
    public int Id {get; set;}
    public string? Name {get; set;}
    public string? Department {get; set;}
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}


