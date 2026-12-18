using Microsoft.AspNetCore.Mvc;

namespace PersonController.Controllers;

[ApiController]
[Route("api/person")]
public class PersonController : ControllerBase{
    [HttpGet]
    public IActionResult GetPersons(){
        Person person = new Person
        {
            Id = 1,
            Name = "John Doe",
            Age = 29,
            Department = "Human Resources"
        };
        
        return Ok(person);
    }   

    [HttpGet("{id}")]
    public IActionResult GetPerson(int id){
        return Ok($"Kişi ID: {id}");
    }
}

[ApiController]
[Route("api/personDetails")]
public class PersonDetailsController : ControllerBase{
    
}