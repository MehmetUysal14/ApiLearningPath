using PersonInformationAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
namespace PersonInformationAPI.Controllers;

[ApiController]
[Route("/person")]
public class PersonController : ControllerBase{
    private static readonly List<Person> people = new List<Person>
    {
        new Person {
            Id = 1,
            Name = "Mehmet",
            Age = 22,
            Department = "Software Engineering",
            Email = "mehmetuysal@example.com"   
        },

        new Person{
            Id = 2,
            Name = "Star",
            Age = 21,
            Department = "Starlight",
            Email = "starlight@example.com"    
        }
        
    };

    [HttpGet]
    public IActionResult GetPersons(){

        List<PersonDto> personDtos = new List<PersonDto>();
        personDtos.Add(new PersonDto{
            Id = people[0].Id,
            Name = people[0].Name,
            Department = people[0].Department
        });
        personDtos.Add(new PersonDto{
            Id = people[1].Id,
            Name = people[1].Name,
            Department = people[1].Department
        });

        return Ok(personDtos);
    }

    [HttpGet("{Id}/{name}")]
    public IActionResult GetPersonDetails(int Id, string name){
        Person findPerson = null; 

        foreach(Person p in people){
            if(p.Id == Id && p.Name.ToLower() == name.ToLower()){
                findPerson = p; 
                break;
            }
        }

        if(findPerson == null)
            return BadRequest("User not found!");

        PersonDto detailDto = new PersonDto{
            Id = findPerson.Id,
            Name = findPerson.Name,
            Department = findPerson.Department
        };
        return Ok(detailDto);    
    }

    [HttpGet("{Id:int}")]
    public IActionResult GetPerson(int Id){
        Person findPerson = null;

        foreach(Person p in people){
            if(p.Id == Id){
                findPerson = p;
                break;
            }
        }

        if(findPerson == null)
            return NotFound("User Not Found!");

        return Ok($"Kişi mail: {findPerson.Email}");
    }

    [HttpGet("/name/{name}")]
    public IActionResult GetPersonDetails(string name){
        Person? findPerson = null; 

        foreach(Person p in people){
            if(p.Name.ToLower() == name.ToLower()){
                findPerson = p; 
                break;
            }
        }

        if(findPerson == null)
            return NotFound("User not found!");

        return Ok(findPerson);    
    }

}