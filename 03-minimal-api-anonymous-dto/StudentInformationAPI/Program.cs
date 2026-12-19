using StudentInformationAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/student", () =>{
   Student student = new Student{
       Id = 58,
       Name = "Mehmet",
       Age = 22,
       Department = "Software Engineering"
   };

   return student;
});

app.MapGet("/student/summary", () =>{
    Student student = new Student{
       Id = 58,
       Name = "Mehmet",
       Age = 22,
       Department = "Software Engineering"
   };

   var anonymousObject = new{
        Id = student.Id,
        Name = student.Name
   };

   return anonymousObject;
});

app.MapGet("/student/details", () =>{
    Student studentDetails = new Student{
        Id = 1,
        Name = "Ali Veli",
        Age = 25,
        Department = "Computer Science"
    };

    StudentDto studentDto = new StudentDto{
        Id = studentDetails.Id,
        Name = studentDetails.Name,
        Department = studentDetails.Department
    };

    return studentDto;
});

app.Run();

public class Student{
    public int Id {get; init;}
    public string? Name {get; init;}
    public int Age {get; init;}
    public string? Department {get; init;}
}